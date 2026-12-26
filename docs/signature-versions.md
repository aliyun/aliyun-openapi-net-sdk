# Optional signature V3 and V4

The default `SignatureVersion.V1` preserves the existing RPC/ROA signing protocol.

```csharp
using Aliyun.Acs.Core.Auth;

// On an existing DefaultAcsClient and credential provider:
client.SignatureVersion = SignatureVersion.V4; // or SignatureVersion.V3

// Generated requests retain the product code supplied by their constructors.
// For Common calls, provide that code with its original case:
var request = new CommonRequest {
    Product = "Ecs", Version = "2014-05-26", Action = "DescribeRegions",
    Domain = "ecs.cn-hangzhou.aliyuncs.com", Protocol = ProtocolType.HTTPS,
    Method = MethodType.GET
};
request.SignatureVersion = SignatureVersion.V3; // Common facade override
// Generated request: productRequest.SysSignatureVersion = SignatureVersion.V3;

client.EndpointSuffix = "example.test";
// Common request.EndpointSuffix overrides the client suffix.
// Generated request: productRequest.SysEndpointSuffix = "example.test";
```

System settings on generated requests use the `Sys` prefix so existing business fields named `SignatureVersion` keep their meaning.

For a JSON body, call `request.SetContent(Encoding.UTF8.GetBytes(json), "UTF-8", FormatType.JSON)` before sending. `BodyParameters` are serialized as form data, or JSON when JSON content type was selected. HMAC V3/V4 require access-key or STS credentials; direct RSA key-pair signing is rejected instead of interpreting a private key as an HMAC secret. Existing legacy RSA/custom signer selection is unchanged. Core still targets .NET Standard 2.0 and .NET Framework 4.5.

Both versions use HMAC-SHA256. V4 derives a signing key for the UTC date, signing region and **case-sensitive product code**. Explicitly selecting a version does not enable automatic fallback. The existing default RPC/ROA protocol and existing legacy signer configuration remain unchanged.

The request setting takes precedence over the client setting. V4 uses the configured region when present; otherwise it infers the region from the endpoint and uses `center` when the endpoint has no regional component. `EndpointSuffix` only supplies the suffix for signing-region inference; it does not change endpoint resolution. Unset or blank suffix settings fall back to `ALIBABA_CLOUD_ENDPOINT_SUFFIX`, then `aliyuncs.com` (the public `aliyuncs.alibaba` suffix is also recognized). Use only the suffix appropriate for your environment.

RPC and ROA requests sign the exact serialized payload. Query parameters stay in the query and body parameters stay in the body. For raw JSON or binary content, set the content type and body before sending. STS credentials continue to use the existing credential provider; temporary credentials are carried in signed headers for V3/V4.

The tests include independent canonical-request and Authorization vectors verified against the Java V1 implementation, special-character query ordering, UTF-8 and binary payloads, legacy defaults and credential handling. Test domains and credentials are fictional.
