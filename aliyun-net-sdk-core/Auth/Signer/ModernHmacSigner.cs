using System;
using System.Security.Cryptography;
using System.Text;

namespace Aliyun.Acs.Core.Auth
{
    public sealed class ModernHmacSigner : Signer
    {
        private readonly SignatureVersion version;
        public ModernHmacSigner(SignatureVersion version)
        {
            if (version != SignatureVersion.V3 && version != SignatureVersion.V4)
                throw new ArgumentException("Expected V3 or V4", "version");
            this.version = version;
        }
        public override string SignString(string value, AlibabaCloudCredentials credentials)
        { return SignString(value, credentials.GetAccessKeySecret()); }
        public override string SignString(string value, string secret)
        { return Hex(Hmac(Encoding.UTF8.GetBytes(secret), value)); }
        internal static byte[] Hmac(byte[] key, string value)
        { using (var mac = new HMACSHA256(key)) { return mac.ComputeHash(Encoding.UTF8.GetBytes(value)); } }
        internal static string Hash(byte[] value)
        { using (var digest = SHA256.Create()) { return Hex(digest.ComputeHash(value)); } }
        internal static string Hex(byte[] value)
        { return BitConverter.ToString(value).Replace("-", "").ToLowerInvariant(); }
        public override string GetSignerName() { return version == SignatureVersion.V4 ? "ACS4-HMAC-SHA256" : "ACS3-HMAC-SHA256"; }
        public override string GetSignerVersion() { return version == SignatureVersion.V4 ? "4.0" : "3.0"; }
        public override string GetSignerType() { return null; }
    }
}
