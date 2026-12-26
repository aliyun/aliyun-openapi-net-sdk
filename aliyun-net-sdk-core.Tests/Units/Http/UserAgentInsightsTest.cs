using System;
using System.IO;
using System.Text;
using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Http;
using Xunit;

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
