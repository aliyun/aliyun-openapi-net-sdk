using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aliyun.Acs.Core.Http;

namespace Aliyun.Acs.Core.Auth
{
    /// <summary>Canonicalization shared by opt-in V3 and V4 RPC/ROA requests.</summary>
    public static class ModernSignatureComposer
    {
        public static string Encode(string value)
        { return Uri.EscapeDataString(value ?? "").Replace("!", "%21").Replace("'", "%27").Replace("(", "%28").Replace(")", "%29").Replace("*", "%2A"); }
        public static string GetRegion(string endpoint, string region, string suffix)
        {
            if (!string.IsNullOrEmpty(region)) return region;
            var host = endpoint.Split(':')[0];
            suffix = string.IsNullOrWhiteSpace(suffix) ? Environment.GetEnvironmentVariable("ALIBABA_CLOUD_ENDPOINT_SUFFIX") : suffix;
            suffix = string.IsNullOrWhiteSpace(suffix) ? "aliyuncs.com" : suffix.Trim().ToLowerInvariant();
            foreach (var domain in new[] { suffix, "aliyuncs.com", "aliyuncs.alibaba" })
            {
                if (host.EndsWith("." + domain, StringComparison.Ordinal))
                { host = host.Substring(0, host.Length - domain.Length - 1); break; }
            }
            var nodes = host.Split('.');
            return nodes.Length == 2 ? nodes[1] : "center";
        }
        public static bool IsSignedHeader(string name)
        { return name.StartsWith("x-acs-", StringComparison.Ordinal) || name == "host" || name == "content-type"; }
        public static string Query(Dictionary<string, string> query, SignatureVersion version)
        {
            // Sort keys before appending '=' so a prefix precedes its longer keys.
            var pairs = query.Select(entry => new { entry.Key, EncodedKey = Encode(entry.Key), entry.Value });
            return string.Join("&", pairs
                .OrderBy(pair => version == SignatureVersion.V4 ? pair.EncodedKey : pair.Key, StringComparer.Ordinal)
                .Select(pair => pair.EncodedKey + "=" + Encode(pair.Value)));
        }
        public static string CanonicalRequest(MethodType? method, string path, string query,
            Dictionary<string, string> headers, byte[] payload)
        {
            var names = new List<string>();
            foreach (var name in headers.Keys) if (IsSignedHeader(name)) names.Add(name);
            names.Sort(StringComparer.Ordinal);
            var result = new StringBuilder().Append(method).Append('\n').Append(string.IsNullOrEmpty(path) ? "/" : path)
                .Append('\n').Append(query).Append('\n');
            foreach (var name in names) result.Append(name).Append(':').Append(headers[name]).Append('\n');
            return result.Append('\n').Append(string.Join(";", names.ToArray())).Append('\n').Append(ModernHmacSigner.Hash(payload)).ToString();
        }
        public static string Authorization(SignatureVersion version, AlibabaCloudCredentials credentials,
            string date, string region, string product, Dictionary<string, string> headers, string canonical)
        {
            var algorithm = version == SignatureVersion.V4 ? "ACS4-HMAC-SHA256" : "ACS3-HMAC-SHA256";
            var names = new List<string>();
            foreach (var name in headers.Keys) if (IsSignedHeader(name)) names.Add(name);
            names.Sort(StringComparer.Ordinal);
            var key = Encoding.UTF8.GetBytes(credentials.GetAccessKeySecret());
            var scope = "";
            if (version == SignatureVersion.V4)
            {
                key = Encoding.UTF8.GetBytes("aliyun_v4" + credentials.GetAccessKeySecret());
                foreach (var part in new[] { date, region, product, "aliyun_v4_request" }) key = ModernHmacSigner.Hmac(key, part);
                scope = "/" + string.Join("/", new[] { date, region, product, "aliyun_v4_request" });
            }
            var signature = ModernHmacSigner.Hex(ModernHmacSigner.Hmac(key,
                algorithm + "\n" + ModernHmacSigner.Hash(Encoding.UTF8.GetBytes(canonical))));
            var auth = algorithm + " Credential=" + credentials.GetAccessKeyId() + scope;
            var signed = string.Join(";", names.ToArray());
            return version == SignatureVersion.V4 ? auth + ",SignedHeaders=" + signed + ",Signature=" + signature
                : auth + ",Signature=" + signature + ",SignedHeaders=" + signed;
        }
    }
}
