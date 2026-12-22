/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Exceptions;
using Xunit;

namespace Aliyun.Acs.Core.Tests.Units.Auth
{
    public class OIDCCredentialsProviderTest
    {
        [Fact]
        public void TestConstructor()
        {
            var filePath = TestHelper.GetOIDCTokenFilePath();
            var provider = new OIDCCredentialsProvider("roleArn", "providerArn", filePath, "sessionname", null);
            Assert.NotNull(provider);
            Assert.Equal("roleArn", provider.RoleArn);
            provider.RoleArn = "new-roleArn";
            Assert.Equal("new-roleArn", provider.RoleArn);

            Assert.Equal("providerArn", provider.OIDCProviderArn);
            provider.OIDCProviderArn = "new-providerArn";
            Assert.Equal("new-providerArn", provider.OIDCProviderArn);

            Assert.EndsWith("OIDCToken.txt", provider.OIDCTokenFilePath);
            provider.OIDCTokenFilePath = "/tmp/oidctoken";
            Assert.Equal("/tmp/oidctoken", provider.OIDCTokenFilePath);

            Assert.Equal("sessionname", provider.RoleSessionName);
            provider.RoleSessionName = "new-sessionname";
            Assert.Equal("new-sessionname", provider.RoleSessionName);

            Assert.Null(provider.Policy);
            provider.Policy = "{}";
            Assert.Equal("{}", provider.Policy);
        }

        [Fact]
        public void TestEmptyRoleArn()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => { new OIDCCredentialsProvider(null, null, null, null, null); });
            Assert.StartsWith("roleArn does not exist and env ALIBABA_CLOUD_ROLE_ARN is null.", ex.Message);

            ex = Assert.Throws<ArgumentNullException>(() => { new OIDCCredentialsProvider("roleArn", null, null, null, null); });
            Assert.StartsWith("OIDCProviderArn does not exist and env ALIBABA_CLOUD_OIDC_PROVIDER_ARN is null.", ex.Message);

            ex = Assert.Throws<ArgumentNullException>(() => { new OIDCCredentialsProvider("roleArn", "providerArn", null, null, null); });
            Assert.StartsWith("OIDCTokenFilePath does not exist and env ALIBABA_CLOUD_OIDC_TOKEN_FILE is null.", ex.Message);

            var provider = new OIDCCredentialsProvider("roleArn", "providerArn", "", "sessionname", null);
            var notExistEx = Assert.Throws<ClientException>(() => { provider.GetCredentials(); });
            Assert.Equal("OIDCTokenFilePath  does not exist.", notExistEx.Message);
        }

        [Theory]
        [InlineData(200)]
        [InlineData(400)]
        public void TestGetCredentialsProcessesStsResponse(int status)
        {
            var filePath = TestHelper.GetOIDCTokenFilePath();
            var provider = new OIDCCredentialsProvider("roleArn", "providerArn", filePath, null, "fixture-region");
            var portProbe = new TcpListener(IPAddress.Loopback, 0);
            portProbe.Start();
            var port = ((IPEndPoint)portProbe.LocalEndpoint).Port;
            portProbe.Stop();
            using (var server = new HttpListener())
            {
                var endpoint = "http://127.0.0.1:" + port + "/";
                server.Prefixes.Add(endpoint);
                server.Start();
                // Keep the full HTTP error-handling path without depending on a remote STS service.
                typeof(OIDCCredentialsProvider).GetField("stsEndpoint", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(provider, endpoint);
                var response = Task.Run(() =>
                {
                    var context = server.GetContext();
                    Assert.Equal("POST", context.Request.HttpMethod);
                    using (var input = new StreamReader(context.Request.InputStream))
                        Assert.Contains("OIDCProviderArn=providerArn", input.ReadToEnd());
                    var bytes = Encoding.UTF8.GetBytes(status == 200
                        ? "{\"Credentials\":{\"AccessKeyId\":\"fixture-session-key\",\"AccessKeySecret\":\"fixture-secret\",\"SecurityToken\":\"fixture-token\"}}"
                        : "{\"Code\":\"InvalidParameter.OIDCProviderArn\",\"Message\":\"Parameter OIDCProviderArn is not valid\",\"RequestId\":\"fixture-request-id\"}");
                    context.Response.StatusCode = status;
                    context.Response.ContentType = "application/json";
                    context.Response.ContentLength64 = bytes.Length;
                    context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                    context.Response.Close();
                });
                try
                {
                    if (status == 200)
                    {
                        var credentials = Assert.IsType<BasicSessionCredentials>(provider.GetCredentials());
                        Assert.Equal("fixture-session-key", credentials.GetAccessKeyId());
                        Assert.Equal("fixture-token", credentials.GetSessionToken());
                        Assert.True(response.Wait(5000));
                        server.Stop();
                        Assert.Same(credentials, provider.GetCredentials());
                    }
                    else
                    {
                        var ex = Assert.Throws<ClientException>(() => provider.GetCredentials());
                        Assert.Contains("Parameter OIDCProviderArn is not valid", ex.Message);
                        Assert.Contains("fixture-request-id", ex.Message);
                        Assert.True(response.Wait(5000));
                    }
                }
                finally
                {
                    server.Stop();
                }
            }
        }

        [Fact]
        public void TestParseCredentials()
        {
            var ex = Assert.Throws<ClientException>(() => { OIDCCredentialsProvider.ParseCredentials("{}", 3600L); });
            Assert.Equal("AssumeRoleWithOIDC failed: {}", ex.Message);
            ex = Assert.Throws<ClientException>(() => { OIDCCredentialsProvider.ParseCredentials("", 3600L); });
            Assert.Equal("Invalid JSON", ex.Message);
            var credentials =OIDCCredentialsProvider.ParseCredentials("{\"Credentials\": {\"AccessKeyId\": \"sts_ak_id\",\"AccessKeySecret\": \"sts_ak_secret\", \"SecurityToken\": \"securitytoken\",\"Expiration\": \"2021-10-20T04:27:09Z\"}}", 3600L);
            Assert.Equal("sts_ak_id", credentials.GetAccessKeyId());
            Assert.Equal("sts_ak_secret", credentials.GetAccessKeySecret());
            Assert.Equal("securitytoken", credentials.GetSessionToken());
            Assert.False(credentials.WillSoonExpire());
        }
    }
}
