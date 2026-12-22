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

using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Exceptions;
using Aliyun.Acs.Core.Regions;
using Aliyun.Acs.Core.Regions.Endpoints;
using Aliyun.Acs.Core.Regions.Location;

using Xunit;

namespace Aliyun.Acs.Core.Tests.Units.Regions
{
    public class EndpointTest
    {
        [Fact]
        public void ResolverKeepsProductsAndRegionalEntriesDistinctWhenUpdatingAnEndpoint()
        {
            var resolver = new EndpointResolve();
            resolver.AddEndpoint("fixture", "test-region-1", "FixtureProduct", "one.example.test", true);
            resolver.AddEndpoint("fixture", "test-region-1", "OtherProduct", "other.example.test", true);
            resolver.AddEndpoint("fixture", "test-region-2", "FixtureProduct", "two.example.test", true);
            resolver.AddEndpoint("fixture", "test-region-1", "FixtureProduct", "updated.example.test", true);

            var first = resolver.Resolve("FixtureProduct", "test-region-1", null, null, null, null);
            Assert.Equal("updated.example.test", Endpoint.FindProductDomain("test-region-1", "FixtureProduct", first).DomainName);
            Assert.Equal("other.example.test", Endpoint.FindProductDomain("test-region-1", "OtherProduct", first).DomainName);
            Assert.Equal("two.example.test", Endpoint.FindProductDomain("test-region-2", "FixtureProduct", first).DomainName);
            Assert.Null(Endpoint.FindProductDomain("test-region-2", "OtherProduct", first));
        }

        [Fact]
        public void ResolvingAKnownProductAgainLoadsTheNewRegionalEndpoint()
        {
            var resolver = new EndpointResolve();
            var first = resolver.Resolve("Ecs", "cn-hangzhou", null, null, null, null);
            Assert.Equal("ecs-cn-hangzhou.aliyuncs.com", Endpoint.FindProductDomain("cn-hangzhou", "Ecs", first).DomainName);
            var second = resolver.Resolve("Ecs", "cn-zhangjiakou", null, null, null, null);
            Assert.Equal("ecs.cn-zhangjiakou.aliyuncs.com", Endpoint.FindProductDomain("cn-zhangjiakou", "Ecs", second).DomainName);

            resolver.AddEndpoint("FixtureProduct", "test-region-1", "FixtureProduct", "one.example.test");
            var invalid = Assert.Throws<ClientException>(
                () => resolver.Resolve("FixtureProduct", "fixture-unknown-region", null, null, null, null));
            Assert.Equal("SDK.InvalidRegionId", invalid.ErrorCode);
            Assert.Null(Endpoint.FindProductDomain("fixture-unknown-region", "FixtureProduct", second));
        }

        [Fact]
        public async Task ResolverCachesTheMatchingEndpointFromTheLocationService()
        {
            var portProbe = new TcpListener(IPAddress.Loopback, 0);
            portProbe.Start();
            var port = ((IPEndPoint)portProbe.LocalEndpoint).Port;
            portProbe.Stop();
            using (var server = new HttpListener())
            {
                server.Prefixes.Add("http://127.0.0.1:" + port + "/");
                server.Start();
                var remote = Task.Run(() =>
                {
                    var context = server.GetContext();
                    var query = context.Request.QueryString;
                    var bytes = Encoding.UTF8.GetBytes(
                        "{\"Endpoints\":{\"Endpoint\":[{\"Id\":\"test-region-1\",\"Type\":\"internal\",\"Endpoint\":\"internal.example.test\"}," +
                        "{\"Id\":\"test-region-1\",\"Type\":\"openAPI\",\"Endpoint\":\"public.example.test\"}]}}");
                    context.Response.ContentType = "application/json; charset=utf-8";
                    context.Response.StatusCode = 200;
                    context.Response.ContentLength64 = bytes.Length;
                    context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                    context.Response.Close();
                    return query;
                });

                var resolver = new EndpointResolve();
                var profile = new LocationConfig("cn-hangzhou", "Location", "127.0.0.1:" + port);
                var credentials = new Credential("fixture-key", "fixture-secret");
                var endpoints = await Task.Run(
                    () => resolver.Resolve("FixtureProduct", "test-region-1", "fixture-service", null, credentials, profile)
                ).WaitAsync(System.TimeSpan.FromSeconds(5));
                Assert.Equal("public.example.test", Endpoint.FindProductDomain("test-region-1", "FixtureProduct", endpoints).DomainName);
                var query = await remote.WaitAsync(System.TimeSpan.FromSeconds(5));
                Assert.Equal("DescribeEndpoints", query["Action"]);
                Assert.Equal("fixture-service", query["ServiceCode"]);
                Assert.Equal("test-region-1", query["Id"]);
                Assert.Equal("openAPI", query["Type"]);

                server.Stop();
                var cached = resolver.Resolve("FixtureProduct", "test-region-1", "fixture-service", null, credentials, profile);
                Assert.Equal("public.example.test", Endpoint.FindProductDomain("test-region-1", "FixtureProduct", cached).DomainName);
            }
        }

        [Fact]
        public void FindProductDomain1()
        {
            // endpoints is null
            List<Endpoint> endpoints = null;
            var result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.Null(result);
        }

        [Fact]
        public void FindProductDomain2()
        {
            // endpoints is not null , but empty
            var endpoints = new List<Endpoint>();
            var result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.Null(result);
        }

        [Fact]
        public void FindProductDomain3()
        {
            // endpoints is not null and not empty
            // regionIds is empty
            // productDomains is null
            var endpoints = new List<Endpoint>();
            ISet<string> regionIds = new HashSet<string>();
            var endpoint = new Endpoint("endpointName", regionIds, null);
            endpoints.Add(endpoint);
            var result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.Null(result);
        }

        [Fact]
        public void FindProductDomain4()
        {
            // endpoints is not null and not empty
            // regionIds is not empty
            // productDomains is null
            var endpoints = new List<Endpoint>();
            ISet<string> regionIds = new HashSet<string>();
            regionIds.Add("regionId");

            List<ProductDomain> productDomains = null;

            var endpoint = new Endpoint("endpointName", regionIds, productDomains);
            endpoints.Add(endpoint);

            var result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.Null(result);
        }

        [Fact]
        public void FindProductDomain5()
        {
            // endpoints is not null and not empty
            // regionIds is not empty
            // productDomains is not null but empty
            var endpoints = new List<Endpoint>();
            ISet<string> regionIds = new HashSet<string>();
            regionIds.Add("regionId");

            var productDomains = new List<ProductDomain>();

            var endpoint = new Endpoint("endpointName", regionIds, productDomains);
            endpoints.Add(endpoint);

            var result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.Null(result);
        }

        [Fact]
        public void FindProductDomain6()
        {
            // endpoints is not null and not empty
            // regionIds is not empty
            // productDomains is not empty
            var endpoints = new List<Endpoint>();
            ISet<string> regionIds = new HashSet<string>();
            regionIds.Add("regionId");

            var productDomains = new List<ProductDomain>();
            var productDomain = new ProductDomain("productName", "productDomain");
            productDomains.Add(productDomain);

            var endpoint = new Endpoint("endpointName", regionIds, productDomains);
            endpoints.Add(endpoint);

            // productName id not exist
            var result = Endpoint.FindProductDomain("regionId", "notExistProductName", endpoints);
            Assert.Null(result);

            // productName id exist
            result = Endpoint.FindProductDomain("regionId", "productName", endpoints);
            Assert.NotNull(result);
            Assert.Equal("productDomain", result.DomainName);
        }

        [Fact]
        public void Instance()
        {
            var endpoint = new Endpoint("endpointName", null, null);
            Assert.Equal("endpointName", endpoint.Name);
            Assert.Null(endpoint.RegionIds);
            Assert.Null(endpoint.ProductDomains);
        }
    }
}
