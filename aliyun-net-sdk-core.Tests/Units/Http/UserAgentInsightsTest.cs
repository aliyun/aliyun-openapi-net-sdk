using Aliyun.Acs.Core.Auth.Provider;
using System;
using System.IO;
using System.Text;
using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Http;
using Xunit;
using System.Reflection;
using Moq;

internal class GlobalRequestFixture { }

namespace Aliyun.Acs.Test.Model.V20200101
{
    internal class LegacyProductRequest { }
}

namespace Aliyun.Acs.Test
{
    public class UserAgentInsightsTest
    {
        [Fact]
        public void AgentsAreSortedAndDeduplicated()
        {
            Assert.Equal("b,c", UserAgent.Agents(key =>
                key == "CLAUDECODE" || key == "CLAUDE_CODE" || key == "CURSOR_AGENT" ? "1" : ""));
            Assert.Equal("g", UserAgent.Agents(key => key == "AGENT" ? "1" : "\u3000"));
            Assert.Equal("u", UserAgent.Agents(key => null));
            Assert.Equal("u", UserAgent.Agents(key => { throw new System.Security.SecurityException(); }));
        }

        [Fact]
        public void PreservesValidEntriesAndEscapesCallerText()
        {
            var client = new UserAgent();
            var request = new UserAgent();
            client.AppendUserAgent("ok", "kept");
            client.AppendUserAgent("team", "old");
            request.AppendUserAgent("ok", "bad\t");
            request.AppendUserAgent("bad", "\ud800");
            request.AppendUserAgent("team", "汉(%)\\");
            var ua = UserAgent.Format(typeof(CommonRpcRequest), new BasicCredentials("ak", "sk"), "p",
                client, request, "app\U0001F600");
            Assert.Contains(" acua/1.0.0 (l=CSharp/", ua);
            Assert.Contains(";d=openapi-core@", ua);
            Assert.Contains(";sg=1;a=", ua);
            Assert.EndsWith(";ac=n;cp=p,a;ep=p;pv=n) acuc/0.1 (ok/kept team/%E6%B1%89%28%25%29%5C app%F0%9F%98%80)", ua);
            Assert.EndsWith(";cp=u;ep=u)", UserAgent.Format(GetType(), null, "u", null, null, "\n"));
            Assert.EndsWith(";pv=n)", UserAgent.Format(typeof(CommonRoaRequest), null, "s", null, null, null));
        }

        [Fact]
        public void EncodesOnlyAValidSingleVersion()
        {
            Assert.Equal("u", UserAgent.ReadVersion(null));
            foreach (var text in new[] { "", "n", "v\t", "x\ny", new string('x', 129) })
            {
                Assert.Equal("u", UserAgent.ReadVersion(new MemoryStream(Encoding.UTF8.GetBytes(text))));
            }
            Assert.Equal("7.11.9+foo%3D%C3%A9", UserAgent.ReadVersion(
                new MemoryStream(Encoding.UTF8.GetBytes("7.11.9+foo=é\r\n"))));
        }

        [Fact]
        public void MissingOrUnreadableResourcesNeverBlockRequests()
        {
            Assert.EndsWith(";pv=u)", UserAgent.Format(typeof(Model.V20200101.LegacyProductRequest),
                null, "p", null, null, null));
            Assert.EndsWith(";ep=u)", UserAgent.Format(typeof(GlobalRequestFixture), null, "u", null, null, null));

            var assembly = new Mock<Assembly>();
            assembly.Setup(a => a.GetManifestResourceStream("Aliyun.Sdk.ProductVersion")).Throws(new IOException());
            Assert.Equal("u", UserAgent.LoadVersion(assembly.Object));
            assembly.Setup(a => a.GetManifestResourceStream("Aliyun.Sdk.ProductVersion"))
                .Returns(new MemoryStream(new byte[] { 0xff, 0x80 }));
            Assert.Equal("u", UserAgent.LoadVersion(assembly.Object));
            var client = new UserAgent();
            client.AppendUserAgent("bad\nkey", "secret");
            Assert.EndsWith("acuc/0.1 (only)", UserAgent.Format(GetType(), null, "p", client, null, "only"));
        }

        [Fact]
        public void DefaultChainRequiresAllOidcInputsAndDoesNotSignWithMissingToken()
        {
            var provider = new DefaultCredentialProvider();
            SetInput(provider, "oidcProviderArn", "test-provider");
            SetInput(provider, "roleArn", "");
            Assert.Null(provider.GetOIDCAlibabaCloudCredential());
            SetInput(provider, "roleArn", "test-role");
            SetInput(provider, "oidcTokenFile", "");
            Assert.Null(provider.GetOIDCAlibabaCloudCredential());
            SetInput(provider, "oidcTokenFile", Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
            var error = Assert.Throws<Aliyun.Acs.Core.Exceptions.ClientException>(
                () => provider.GetOIDCAlibabaCloudCredential());
            Assert.Contains("does not exist", error.Message);
            SetInput(provider, "accessKeyId", "");
            SetInput(provider, "accessKeySecret", "secret");
            Assert.Throws<Aliyun.Acs.Core.Exceptions.ClientException>(() => provider.GetEnvironmentAlibabaCloudCredential());
            SetInput(provider, "accessKeyId", "test");
            Assert.Equal("e,a", CredentialPath.From(provider.GetEnvironmentAlibabaCloudCredential()));
        }

        private static void SetInput(DefaultCredentialProvider provider, string name, string value)
        {
            typeof(DefaultCredentialProvider).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(provider, value);
        }

        [Fact]
        public void LocalEndpointSourceSurvivesCaching()
        {
            var resolver = new Aliyun.Acs.Core.Regions.Endpoints.EndpointResolve();
            for (var i = 0; i < 2; i++)
            {
                var endpoints = resolver.Resolve("ecs", "cn-hangzhou", null, null, null, null);
                var domain = Aliyun.Acs.Core.Regions.Endpoint.FindProductDomain("cn-hangzhou", "ecs", endpoints);
                Assert.Equal("l", domain.Source);
            }
        }

        [Fact]
        public void CredentialPathsFollowTheSession()
        {
            Assert.Equal("p,a", CredentialPath.From(new LegacyCredentials(new Credential("id", "sk"))));
            Assert.Equal("p,a", CredentialPath.From(new Credential("id", "sk")));
            Assert.Equal("p,t", CredentialPath.From(new Credential("id", "sk", "token")));
            Assert.Equal("p,t", CredentialPath.From(new BasicSessionCredentials("id", "sk", "token")));
            Assert.Equal("p,a", CredentialPath.From(new BasicSessionCredentials("id", "sk", null)));
            Assert.Equal("p,b", CredentialPath.From(new BearerTokenCredential("token")));
            Assert.Equal("k", CredentialPath.From(new KeyPairCredentials("key", "secret")));
            var instance = new InstanceProfileCredentials("ak", "sk", "token", "2030-01-01T00:00:00Z", 3600);
            Assert.Equal("i,f,t,r,t", CredentialPath.AssumeRole(CredentialPath.From(instance)));
            var source = new BasicCredentials("id", "sk") { Path = "s,a" };
            var session = new BasicSessionCredentials("a", "b", "t")
            {
                Path = CredentialPath.AssumeRole(CredentialPath.From(source))
            };
            Assert.Equal("s,a,r,t", CredentialPath.From(session));
            Assert.Equal("s,a,r,t,r,t", CredentialPath.AssumeRole(CredentialPath.From(session)));
            Assert.Equal("u,r,t", CredentialPath.AssumeRole(null));
        }
    }
}
