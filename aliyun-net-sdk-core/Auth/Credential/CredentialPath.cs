using System;

namespace Aliyun.Acs.Core.Auth
{
    // The path belongs to the credentials used by this attempt, including cached sessions.
    internal static class CredentialPath
    {
        internal static string From(AlibabaCloudCredentials credential)
        {
            if (credential == null) return "u";
            if (credential is InstanceProfileCredentials) return "i,f,t";
            if (credential is BearerTokenCredential) return "p,b";
            if (credential is KeyPairCredentials) return "k";
            var session = credential as BasicSessionCredentials;
            if (session != null)
            {
                return session.Path ?? (string.IsNullOrEmpty(session.GetSessionToken()) ? "p,a" : "p,t");
            }
            var basic = credential as BasicCredentials;
            if (basic != null) return basic.Path ?? "p,a";
            var legacy = credential as LegacyCredentials;
            if (legacy != null) return "p,a";
            var value = credential as Credential;
            if (value != null) return string.IsNullOrEmpty(value.SecurityToken) ? "p,a" : "p,t";
            return "u,g,a";
        }

        internal static string AssumeRole(string source)
        {
            return (string.IsNullOrEmpty(source) ? "u" : source) + ",r,t";
        }
    }
}
