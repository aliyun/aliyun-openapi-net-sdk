using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Auth.Sts;
using Aliyun.Acs.Core.Exceptions;
using Aliyun.Acs.Core.Http;
using ProtocolType = Aliyun.Acs.Core.Http.ProtocolType;
using Aliyun.Acs.Core.Profile;
using Aliyun.Acs.Core.Regions;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Moq;
using Xunit;

namespace Aliyun.Acs.Core.Tests.Units
{
    public class ModernSignaturesTest
    {
        private static string FixturePath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var path = Path.Combine(directory.FullName, "Fixtures", "modern-signatures.json");
                if (File.Exists(path)) return path;
                directory = directory.Parent;
            }
            throw new FileNotFoundException("Signature fixtures not found");
        }

        [Theory]
        [InlineData(SignatureVersion.V3, "Tag=value&Tag.1.Key=key&Tag.1.Value=value&a=1&a-b=3&a%2Fb=2")]
        [InlineData(SignatureVersion.V4, "Tag=value&Tag.1.Key=key&Tag.1.Value=value&a=1&a%2Fb=2&a-b=3")]
        public void QuerySortsPrefixKeysBeforeAddingSeparators(SignatureVersion version, string expected)
        {
            var query = new Dictionary<string, string>
            {
                { "Tag.1.Value", "value" }, { "a/b", "2" }, { "Tag", "value" },
                { "a-b", "3" }, { "Tag.1.Key", "key" }, { "a", "1" }
            };
            Assert.Equal(expected, ModernSignatureComposer.Query(query, version));
        }

        [Fact]
        public void IndependentVectorsMatchJavaV3AndV4()
        {
            JArray vectors;
            using (var reader = new JsonTextReader(File.OpenText(FixturePath())) { DateParseHandling = DateParseHandling.None })
                vectors = JArray.Load(reader);
            foreach (var v in vectors)
            {
                foreach (var version in new[] { SignatureVersion.V3, SignatureVersion.V4 })
                {
                    var query = v["query"].ToObject<Dictionary<string, string>>();
                    var headers = v["headers"].ToObject<Dictionary<string, string>>();
                    var body = Convert.FromBase64String((string)v["payload_base64"]);
                    var queryString = ModernSignatureComposer.Query(query, version);
                    var canonical = ModernSignatureComposer.CanonicalRequest((MethodType)Enum.Parse(typeof(MethodType), (string)v["method"]), (string)v["path"], queryString, headers, body);
                    var expected = v["expected"][version == SignatureVersion.V4 ? "v4" : "v3"];
                    Assert.Equal((string)expected["canonical"], canonical);
                    Assert.Equal((string)expected["query"], queryString);
                    Assert.Equal((string)expected["authorization"], ModernSignatureComposer.Authorization(version,
                        new BasicCredentials((string)v["key_id"], (string)v["secret"]), (string)v["date"], (string)v["region"], (string)v["product"], headers, canonical));
                }
            }
        }

        [Theory]
        [InlineData(SignatureVersion.V3)]
        [InlineData(SignatureVersion.V4)]
        public void CommonAndGeneratedRequestsSignTheExactBody(SignatureVersion version)
        {
            var common = new CommonRequest { Product = "FixtureProduct", Version = "2023-01-01", Action = "FixtureAction", Method = MethodType.POST, SignatureVersion = version, EndpointSuffix = "example.test", RegionId = "test-region-1" };
            common.SetContent(Encoding.UTF8.GetBytes("{\"text\":\"测试\"}"), "UTF-8", FormatType.JSON);
            common.AddQueryParameters("a-b", "1");
            common.AddQueryParameters("a/b", "2");
            foreach (var roa in new[] { false, true })
            {
                common.UriPattern = roa ? "/api/fixtures" : null;
                var request = common.BuildRequest();
                var credentials = new BasicSessionCredentials("fixture-key", "fixture-secret", "fixture-token");
                request.SignRequest(Signer.GetSigner(credentials, version), credentials, FormatType.JSON,
                    new ProductDomain("FixtureProduct", "fixture.test-region-1.example.test"));
                Assert.Equal(version, request.SysSignatureVersion);
                Assert.Equal("example.test", request.SysEndpointSuffix);
                Assert.Equal("fixture-token", request.Headers["x-acs-security-token"]);
                Assert.Equal("{\"text\":\"测试\"}", Encoding.UTF8.GetString(request.Content));
                Assert.Contains("application/json", request.Headers["content-type"]);
                Assert.Contains("Credential=fixture-key", request.Headers["authorization"]);
                if (version == SignatureVersion.V4) Assert.Contains("/test-region-1/FixtureProduct/aliyun_v4_request", request.Headers["authorization"]);
                Assert.DoesNotContain("Signature=", request.Url);
                Assert.Contains("a%2Fb=2", request.Url);
                // Credential rotation clears SDK-owned headers on a reused request.
                var next = new BasicCredentials("next-key", "next-secret");
                request.SignRequest(Signer.GetSigner(next, version), next, FormatType.JSON, new ProductDomain("FixtureProduct", "fixture.example.test"));
                Assert.False(request.Headers.ContainsKey("x-acs-security-token"));
                Assert.Contains("Credential=next-key", request.Headers["authorization"]);
            }
        }

        [Fact]
        public void FormAndRawPayloadsAndRegionParametersAreIndependent()
        {
            var request = new CommonRpcRequest("FixtureProduct") { SysSignatureVersion = SignatureVersion.V4, RegionId = "signing-region", Version = "2023-01-01", ActionName = "FixtureAction", Method = MethodType.POST };
            request.BodyParameters["RegionId"] = "business-region";
            request.BodyParameters["text"] = "测试+ /";
            request.Headers["X-Acs-Fixture"] = " first ";
            request.Headers["x-acs-fixture"] = "second";
            var credentials = new BasicCredentials("fixture-key", "fixture-secret");
            request.SignRequest(Signer.GetSigner(credentials, SignatureVersion.V4), credentials, FormatType.JSON, new ProductDomain("FixtureProduct", "fixture.example.test"));
            Assert.Equal("first,second", request.Headers["x-acs-fixture"]);
            Assert.Contains("RegionId=business-region", Encoding.UTF8.GetString(request.Content));
            Assert.DoesNotContain("RegionId=", request.Url);
            Assert.Contains("/signing-region/FixtureProduct/", request.Headers["authorization"]);
        }

        private class CapturingClient : DefaultAcsClient
        {
            public HttpRequest Sent;
            public Func<HttpRequest, HttpResponse> Respond;
            public CapturingClient(string regionId = "test-region-1")
                : base(DefaultProfile.GetProfile(regionId), new BasicCredentials("fixture-key", "fixture-secret")) { }
            public CapturingClient(AlibabaCloudCredentialsProvider provider)
                : base(DefaultProfile.GetProfile("test-region-1"), provider) { }
            public override HttpResponse GetResponse(HttpRequest request)
            {
                Sent = request;
                return Respond?.Invoke(request) ??
                    new HttpResponse { Status = 200, Content = Encoding.UTF8.GetBytes("{}"), ContentType = FormatType.JSON };
            }
        }

        [Fact]
        public void ClientSettingsReachCommonRequestsAndRequestOverridesWin()
        {
            var client = new CapturingClient { SignatureVersion = SignatureVersion.V4, EndpointSuffix = "example.test" };
            var common = new CommonRequest { Product = "FixtureProduct", Domain = "fixture.example.test", Version = "2023-01-01", Action = "FixtureAction", Method = MethodType.GET };
            client.GetCommonResponse(common);
            Assert.Contains("ACS4-HMAC-SHA256", client.Sent.Headers["authorization"]);
            common.SignatureVersion = SignatureVersion.V3;
            client.GetCommonResponse(common);
            Assert.Contains("ACS3-HMAC-SHA256", client.Sent.Headers["authorization"]);
            common.SignatureVersion = SignatureVersion.V1;
            client.GetCommonResponse(common);
            Assert.Contains("Signature=", client.Sent.Url);
            Assert.False(client.Sent.Headers.ContainsKey("authorization"));
        }

        [Fact]
        public void ReusedTypedRequestUsesCurrentClientDefaultsAndKeepsExplicitOverrides()
        {
            var request = new AssumeRoleRequest
            {
                Method = MethodType.GET,
                RoleSessionName = "fixture-session"
            };
            request.SetEndpoint("sts.test-region-2.custom.example.test");
            var legacy = new CapturingClient { EndpointSuffix = "example.test" };
            var modern = new CapturingClient(regionId: null)
            {
                SignatureVersion = SignatureVersion.V4,
                EndpointSuffix = "custom.example.test"
            };

            legacy.GetAcsResponse(request);
            Assert.Contains("Signature=", legacy.Sent.Url);
            Assert.False(legacy.Sent.Headers.ContainsKey("authorization"));

            modern.GetAcsResponse(request);
            Assert.StartsWith("ACS4-HMAC-SHA256", modern.Sent.Headers["authorization"]);
            Assert.Contains("/test-region-2/Sts/aliyun_v4_request", modern.Sent.Headers["authorization"]);
            Assert.Contains("RoleSessionName=fixture-session", modern.Sent.Url);
            Assert.DoesNotContain("Signature=", modern.Sent.Url);

            legacy.GetAcsResponse(request);
            Assert.Contains("Signature=", legacy.Sent.Url);
            Assert.False(legacy.Sent.Headers.ContainsKey("authorization"));
            Assert.Null(request.SysSignatureVersion);
            Assert.Null(request.SysEndpointSuffix);
            Assert.Null(request.RegionId);

            request.SysEndpointSuffix = "example.test";
            modern.GetAcsResponse(request);
            Assert.Contains("/center/Sts/aliyun_v4_request", modern.Sent.Headers["authorization"]);

            request.SysSignatureVersion = SignatureVersion.V1;
            modern.GetAcsResponse(request);
            Assert.Contains("Signature=", modern.Sent.Url);
            Assert.False(modern.Sent.Headers.ContainsKey("authorization"));
            Assert.Equal(SignatureVersion.V1, request.SysSignatureVersion);
            Assert.Equal("example.test", request.SysEndpointSuffix);
        }

        [Fact]
        public void ExplicitCredentialsAndRegionSelectTheEndpointAndV4ScopeForEachSend()
        {
            var client = new CapturingClient("cn-shanghai") { SignatureVersion = SignatureVersion.V4 };
            var request = new CommonRpcRequest("Ecs") { Version = "2014-05-26", ActionName = "DescribeRegions", Method = MethodType.GET };
            foreach (var region in new[] { "cn-hangzhou", "cn-zhangjiakou" })
            {
                var key = "fixture-" + region;
                var response = client.DoAction(request, region, new Credential(key, "fixture-secret"));
                Assert.Equal(200, response.Status);
                Assert.Equal(region == "cn-hangzhou" ? "ecs-cn-hangzhou.aliyuncs.com" : "ecs.cn-zhangjiakou.aliyuncs.com",
                    client.Sent.Headers["host"]);
                Assert.Contains("Credential=" + key + "/", client.Sent.Headers["authorization"]);
                Assert.Contains("/" + region + "/Ecs/aliyun_v4_request", client.Sent.Headers["authorization"]);
                Assert.Null(request.RegionId);
                Assert.Null(request.ProductDomain);
            }
        }

        [Theory]
        [InlineData(true, "SDK.InvalidAccessKeySecret")]
        [InlineData(false, "SignatureDoesNotMatch")]
        public void SignatureErrorsUseTheCanonicalRequestFromTheCurrentSend(bool matchingCanonical, string errorCode)
        {
            var client = new CapturingClient { SignatureVersion = SignatureVersion.V4 };
            var request = new AssumeRoleRequest { RoleSessionName = "fixture-session" };
            request.SetEndpoint("sts.example.test");
            client.Respond = sent =>
            {
                var signed = (AssumeRoleRequest)sent;
                var serverCanonical = matchingCanonical ? signed.StringToSign : "different canonical request";
                return new HttpResponse
                {
                    Status = 400,
                    ContentType = FormatType.JSON,
                    Content = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new
                    {
                        Code = "SignatureDoesNotMatch",
                        Message = "string to sign is:" + serverCanonical,
                        RequestId = "fixture-request-id"
                    }))
                };
            };
            var error = Assert.Throws<ClientException>(() => client.GetAcsResponse(request));
            Assert.Equal(errorCode, error.ErrorCode);
            Assert.Equal("fixture-request-id", error.RequestId);
            Assert.Equal(((AssumeRoleRequest)client.Sent).StringToSign, request.StringToSign);
            Assert.Equal(client.Sent.Url, request.Url);
        }

        [Fact]
        public void MissingProfileFailsBeforeSigningOrSending()
        {
            var client = new CapturingClient { SignatureVersion = SignatureVersion.V4 };
            var request = new AssumeRoleRequest();
            var error = Assert.Throws<ClientException>(() => client.DoAction(request, (IClientProfile)null));
            Assert.Equal("SDK.InvalidProfile", error.ErrorCode);
            Assert.Null(client.Sent);
            Assert.Null(request.SysSignatureVersion);
        }

        [Fact]
        public void V4ResponseWithoutAnErrorCodeStillExposesItsHttpStatus()
        {
            var client = new CapturingClient { SignatureVersion = SignatureVersion.V4 };
            var response = new HttpResponse
            {
                Status = 400,
                ContentType = FormatType.JSON,
                Content = Encoding.UTF8.GetBytes("{\"Message\":\"fixture request rejected\"}")
            };
            client.Respond = sent => response;
            var request = new AssumeRoleRequest();
            request.SetEndpoint("sts.example.test");
            var result = client.GetAcsResponse(request);
            Assert.Same(response, result.HttpResponse);
            Assert.StartsWith("ACS4-HMAC-SHA256", client.Sent.Headers["authorization"]);
        }

        [Fact]
        public void MissingProviderCredentialsFallBackToTheDefaultChainForV4()
        {
            const string accessKey = "ALIBABA_CLOUD_ACCESS_KEY_ID";
            const string secret = "ALIBABA_CLOUD_ACCESS_KEY_SECRET";
            var previousKey = Environment.GetEnvironmentVariable(accessKey);
            var previousSecret = Environment.GetEnvironmentVariable(secret);
            try
            {
                Environment.SetEnvironmentVariable(accessKey, "fixture-default-key");
                Environment.SetEnvironmentVariable(secret, "fixture-default-secret");
                var provider = new Mock<AlibabaCloudCredentialsProvider>();
                var client = new CapturingClient(provider.Object) { SignatureVersion = SignatureVersion.V4 };
                var request = new AssumeRoleRequest();
                request.SetEndpoint("sts.example.test");
                client.DoAction(request);
                Assert.Contains("ACS4-HMAC-SHA256 Credential=fixture-default-key/", client.Sent.Headers["authorization"]);
                provider.Verify(x => x.GetCredentials(), Times.Once);
            }
            finally
            {
                Environment.SetEnvironmentVariable(accessKey, previousKey);
                Environment.SetEnvironmentVariable(secret, previousSecret);
            }
        }

        [Theory]
        [InlineData(MethodType.POST)]
        [InlineData(MethodType.PUT)]
        [InlineData(MethodType.DELETE)]
        [InlineData(MethodType.PATCH)]
        [InlineData(MethodType.GET)]
        public void SignedHeadersAndPayloadSurviveTheRealHttpTransport(MethodType method)
        {
            foreach (var version in new[] { SignatureVersion.V3, SignatureVersion.V4 })
            {
                var portProbe = new TcpListener(IPAddress.Loopback, 0);
                portProbe.Start(); var port = ((IPEndPoint)portProbe.LocalEndpoint).Port; portProbe.Stop();
                using (var server = new HttpListener())
                {
                    server.Prefixes.Add("http://127.0.0.1:" + port + "/"); server.Start();
                    var body = method == MethodType.GET ? new byte[0] : Encoding.UTF8.GetBytes("{\"text\":\"测试\"}");
                    var responseTask = Task.Run(() =>
                    {
                        var context = server.GetContext();
                        using (var bytes = new MemoryStream())
                        {
                            context.Request.InputStream.CopyTo(bytes);
                            var captured = new {
                                Method = context.Request.HttpMethod,
                                Body = bytes.ToArray(),
                                context.Request.ContentType,
                                Headers = context.Request.Headers
                            };
                            var payload = Encoding.UTF8.GetBytes("{\"RequestId\":\"fixture-request-id\"}");
                            context.Response.StatusCode = 200;
                            context.Response.ContentLength64 = payload.Length;
                            context.Response.OutputStream.Write(payload, 0, payload.Length);
                            context.Response.Close();
                            return captured;
                        }
                    });
                    try
                    {
                        var client = new DefaultAcsClient(DefaultProfile.GetProfile("test-region-1", "fixture-key", "fixture-secret")) { SignatureVersion = version, AutoRetry = false };
                        var request = new CommonRequest { Product = "FixtureProduct", Version = "2023-01-01", Action = "FixtureAction", Domain = "127.0.0.1:" + port, Protocol = ProtocolType.HTTP, Method = method, UriPattern = "/fixtures", TimeoutInMilliSeconds = 5000 };
                        request.AddHeadParameters("accept", "application/json");
                        request.AddHeadParameters("date", "Sat, 30 Dec 2023 01:02:03 GMT");
                        if (body.Length != 0) request.SetContent(body, "UTF-8", FormatType.JSON);
                        Assert.Equal(200, client.GetCommonResponse(request).HttpStatus);
                        Assert.True(responseTask.Wait(5000));
                        var received = responseTask.Result;
                        Assert.Equal(method.ToString(), received.Method);
                        Assert.Equal(body, received.Body);
                        if (body.Length != 0) Assert.Equal("application/json", received.ContentType);
                        Assert.Equal("127.0.0.1:" + port, received.Headers["Host"]);
                        Assert.Equal("application/json", received.Headers["Accept"]);
                        Assert.NotNull(received.Headers["Date"]);
                        using (var digest = SHA256.Create())
                            Assert.Equal(BitConverter.ToString(digest.ComputeHash(received.Body)).Replace("-", "").ToLowerInvariant(), received.Headers["x-acs-content-sha256"]);
                        if (body.Length == 0)
                            Assert.Null(received.Headers["Content-MD5"]);
                        else
                            using (var digest = MD5.Create())
                                Assert.Equal(Convert.ToBase64String(digest.ComputeHash(received.Body)), received.Headers["Content-MD5"]);
                    }
                    finally { server.Stop(); }
                }
            }
        }

        [Fact]
        public void SignerMismatchUnsignedAndBearerContractsArePreserved()
        {
            var credentials = new BasicCredentials("fixture-key", "fixture-secret");
            var request = new CommonRpcRequest("FixtureProduct") { SysSignatureVersion = SignatureVersion.V4, Method = MethodType.POST, ContentType = FormatType.JSON };
            request.BodyParameters["text"] = "测试";
            var domain = new ProductDomain("FixtureProduct", "fixture.example.test");
            Assert.Throws<ArgumentException>(() => request.SignRequest(new ModernHmacSigner(SignatureVersion.V3), credentials, null, domain));
            Assert.Throws<ArgumentException>(() => Signer.GetSigner(new KeyPairCredentials("fixture-public", "fixture-private"), SignatureVersion.V4));
            request.SignRequest(null, credentials, null, domain);
            Assert.False(request.Headers.ContainsKey("authorization"));
            Assert.Equal("测试", JObject.Parse(Encoding.UTF8.GetString(request.Content))["text"]);
            var bearer = new BearerTokenCredential("fixture-bearer");
            request.SignRequest(Signer.GetSigner(bearer, SignatureVersion.V4), bearer, null, domain);
            Assert.Equal("Bearer fixture-bearer", request.Headers["authorization"]);
        }

        private class BusinessSignatureRequest : CommonRpcRequest
        {
            public BusinessSignatureRequest() : base("FixtureProduct") { Version = "2023-01-01"; ActionName = "FixtureAction"; }
            public string SignatureVersion
            {
                get { return QueryParameters["SignatureVersion"]; }
                set { QueryParameters["SignatureVersion"] = value; }
            }
        }

        [Fact]
        public void SystemVersionDoesNotHideAProductsBusinessParameter()
        {
            var request = new BusinessSignatureRequest { SignatureVersion = "callback-choice", SysSignatureVersion = SignatureVersion.V4 };
            var credentials = new BasicCredentials("fixture-key", "fixture-secret");
            request.SignRequest(Signer.GetSigner(credentials, SignatureVersion.V4), credentials, null, new ProductDomain("FixtureProduct", "fixture.example.test"));
            Assert.Equal("callback-choice", request.SignatureVersion);
            Assert.Contains("SignatureVersion=callback-choice", request.Url);
            Assert.StartsWith("ACS4-HMAC-SHA256", request.Headers["authorization"]);
        }

        [Fact]
        public void XmlResponseFormatRemainsAvailableWithHeaderSigning()
        {
            foreach (var version in new[] { SignatureVersion.V3, SignatureVersion.V4 })
            {
                var request = new CommonRoaRequest("FixtureProduct") { SysSignatureVersion = version, AcceptFormat = FormatType.XML };
                var credentials = new BasicCredentials("fixture-key", "fixture-secret");
                request.SignRequest(Signer.GetSigner(credentials, version), credentials, FormatType.XML, new ProductDomain("FixtureProduct", "fixture.example.test"));
                Assert.Equal("application/xml", request.Headers["accept"]);
            }
        }

        [Fact]
        public void PublicSignerEntryPointsUseTheStandardHmacVector()
        {
            foreach (var version in new[] { SignatureVersion.V3, SignatureVersion.V4 })
            {
                var signer = new ModernHmacSigner(version);
                var expected = "5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843";
                Assert.Equal(expected, signer.SignString("what do ya want for nothing?", "Jefe"));
                Assert.Equal(expected, signer.SignString("what do ya want for nothing?", new BasicCredentials("fixture-key", "Jefe")));
                Assert.Equal(version == SignatureVersion.V4 ? "ACS4-HMAC-SHA256" : "ACS3-HMAC-SHA256", signer.GetSignerName());
            }
        }

        [Fact]
        public void LegacyDefaultsAndSignerContractsAreUnchanged()
        {
            var client = new DefaultAcsClient(DefaultProfile.GetProfile("test-region-1", "fixture-key", "fixture-secret"));
            Assert.Equal(SignatureVersion.V1, client.SignatureVersion);
            var credentials = new BasicCredentials("fixture-key", "fixture-secret");
            Assert.Same(Signer.GetSigner(credentials), Signer.GetSigner(credentials, SignatureVersion.V1));
            var request = new CommonRequest { Product = "FixtureProduct", Version = "2023-01-01", Action = "FixtureAction" }.BuildRequest();
            Assert.Null(request.SysSignatureVersion);
            request.SignRequest(Signer.GetSigner(credentials), credentials, FormatType.JSON, new ProductDomain("FixtureProduct", "fixture.example.test"));
            Assert.Contains("Signature=", request.Url);
            Assert.False(request.Headers.ContainsKey("authorization"));
        }

        [Fact]
        public void ScopeInferenceAndInvalidSignerAreChecked()
        {
            Assert.Equal("test-region-1", ModernSignatureComposer.GetRegion("fixture.test-region-1.example.test", null, " EXAMPLE.TEST "));
            Assert.Equal("override", ModernSignatureComposer.GetRegion("fixture.example.test", "override", null));
            Assert.Equal("center", ModernSignatureComposer.GetRegion("unknown.example.invalid", null, "example.test"));
            var credentials = new BasicCredentials("fixture-key", "fixture-secret");
            var request = new CommonRpcRequest("") { SysSignatureVersion = SignatureVersion.V4 };
            Assert.Throws<ArgumentException>(() => request.SignRequest(Signer.GetSigner(credentials, SignatureVersion.V4), credentials, null, new ProductDomain("", "fixture.example.test")));
            request.Product = "FixtureProduct";
            Assert.Throws<ArgumentException>(() => request.SignRequest(Signer.GetSigner(credentials), credentials, null, new ProductDomain("FixtureProduct", "fixture.example.test")));
            Assert.Throws<ArgumentException>(() => new ModernHmacSigner(SignatureVersion.V1));
            Assert.Equal("3.0", new ModernHmacSigner(SignatureVersion.V3).GetSignerVersion());
            Assert.Null(new ModernHmacSigner(SignatureVersion.V4).GetSignerType());
        }
    }
}
