using System;
using Aliyun.Acs.Core.Auth;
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

        [LiveOidcFact]
        public void ExchangeGitHubIdentityForSessionCredentials()
        {
            var provider = new OIDCCredentialsProvider(
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_ROLE_ARN"),
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_OIDC_PROVIDER_ARN"),
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_OIDC_TOKEN_FILE"),
                Environment.GetEnvironmentVariable("ALIBABA_CLOUD_ROLE_SESSION_NAME"), null);

            var credentials = Assert.IsType<BasicSessionCredentials>(provider.GetCredentials());
            Assert.False(string.IsNullOrEmpty(credentials.GetSessionToken()));
            Assert.False(string.IsNullOrEmpty(credentials.GetAccessKeyId()));
            Assert.False(string.IsNullOrEmpty(credentials.GetAccessKeySecret()));
        }
    }
}
