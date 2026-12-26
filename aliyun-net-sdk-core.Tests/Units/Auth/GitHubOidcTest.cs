using System;
using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Http;
using Aliyun.Acs.Core.Profile;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Aliyun.Acs.Core.Tests.Units.Auth
{
    public class GitHubOidcTest
    {
        private sealed class LiveOidcFactAttribute : FactAttribute
        {
            public LiveOidcFactAttribute()
            {
                if (Environment.GetEnvironmentVariable("SDK_OIDC_INTEGRATION") != "1")
                {
                    Skip = "Live OIDC integration is disabled";
                }
            }
        }

        private const string Region = "cn-hangzhou";

        private static JObject Call(DefaultAcsClient client, CommonRequest request)
        {
            request.Protocol = ProtocolType.HTTPS;
            request.RegionId = Region;
            request.TimeoutInMilliSeconds = 15000;
            try
            {
                var response = client.GetCommonResponse(request);
                if (response.HttpStatus != 200)
                    throw new InvalidOperationException();
                return JObject.Parse(response.Data);
            }
            catch (Exception)
            {
                // SDK exceptions may include signed URLs or response data.
                throw new InvalidOperationException("Live request failed for " + request.Action);
            }
        }

        private static CommonRequest Sts(string action)
        {
            return new CommonRequest
            {
                Product = "Sts", Version = "2015-04-01", Method = MethodType.POST,
                Domain = "sts.us-east-1.aliyuncs.com", Action = action
            };
        }

        private static void VerifySession(DefaultAcsClient client, string role, string session)
        {
            var identity = Call(client, Sts("GetCallerIdentity"));
            var expected = role.Replace(":role/", ":assumed-role/") + "/" + session;
            var arn = ((string)identity["Arn"] ?? "").Replace("acs:sts::", "acs:ram::");
            Assert.True((string)identity["IdentityType"] == "AssumedRoleUser" &&
                string.Equals(expected, arn, StringComparison.OrdinalIgnoreCase), "Unexpected role session");
        }

        [LiveOidcFact]
        public void VerifyOidcAndChainedSessionsWithProductRequests()
        {
            var session = Environment.GetEnvironmentVariable("ALIBABA_CLOUD_ROLE_SESSION_NAME");
            var role = Environment.GetEnvironmentVariable("ALIBABA_CLOUD_ROLE_ARN");
            var target = Environment.GetEnvironmentVariable("SDK_CI_TARGET_ROLE_ARN");
            var provider = new OIDCCredentialsProvider(role,
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_OIDC_PROVIDER_ARN"),
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_OIDC_TOKEN_FILE"), session, "us-east-1");
            BasicSessionCredentials credentials;
            try
            {
                credentials = Assert.IsType<BasicSessionCredentials>(provider.GetCredentials());
            }
            catch (Exception)
            {
                throw new InvalidOperationException("GitHub OIDC exchange failed");
            }
            Assert.False(string.IsNullOrEmpty(credentials.GetSessionToken()));
            Assert.False(string.IsNullOrEmpty(credentials.GetAccessKeyId()));
            Assert.False(string.IsNullOrEmpty(credentials.GetAccessKeySecret()));

            var source = new DefaultAcsClient(DefaultProfile.GetProfile(Region), credentials);
            VerifySession(source, role, session);
            var assume = Sts("AssumeRole");
            assume.AddQueryParameters("RoleArn", target);
            assume.AddQueryParameters("RoleSessionName", session + "-chain");
            assume.AddQueryParameters("ExternalId", "for-test");
            assume.AddQueryParameters("DurationSeconds", "900");
            var next = Call(source, assume)["Credentials"];
            Assert.NotNull(next);
            var chained = new BasicSessionCredentials((string)next["AccessKeyId"],
                (string)next["AccessKeySecret"], (string)next["SecurityToken"]);
            var second = new DefaultAcsClient(DefaultProfile.GetProfile(Region), chained);
            VerifySession(second, target, session + "-chain");

            var ecs = new CommonRequest
            {
                Product = "Ecs", Domain = "ecs-cn-hangzhou.aliyuncs.com", Version = "2014-05-26",
                Method = MethodType.GET, Action = "DescribeInstances"
            };
            ecs.AddQueryParameters("InstanceName", session);
            var instances = Call(source, ecs);
            Assert.True(instances["Instances"] is JObject && (int?)instances["TotalCount"] >= 0);

            var apis = new CommonRequest
            {
                Product = "CloudAPI", Domain = "apigateway.cn-hangzhou.aliyuncs.com",
                Version = "2016-07-14", Method = MethodType.GET, Action = "DescribeApis"
            };
            apis.AddQueryParameters("ApiName", session);
            Assert.False(string.IsNullOrEmpty((string)Call(source, apis)["RequestId"]));

            var ros = Call(second, new CommonRequest
            {
                Product = "ROS", Domain = "ros.aliyuncs.com", Version = "2015-09-01",
                Method = MethodType.GET, Action = "DescribeResourceTypes", UriPattern = "/resource_types"
            });
            Assert.True(ros["ResourceTypes"] is JArray && ros["ResourceTypes"].HasValues);
        }
    }
}
