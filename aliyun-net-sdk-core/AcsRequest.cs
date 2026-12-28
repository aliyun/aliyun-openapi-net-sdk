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

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using Aliyun.Acs.Core.Auth;
using Aliyun.Acs.Core.Http;
using Aliyun.Acs.Core.Regions;
using Aliyun.Acs.Core.Transform;
using Aliyun.Acs.Core.Utils;

namespace Aliyun.Acs.Core
{
    public abstract class AcsRequest<T> : HttpRequest
    {
        private FormatType acceptFormat;

        private Dictionary<string, string> bodyParameters = new Dictionary<string, string>();

        private Dictionary<string, string> domainParameters = new Dictionary<string, string>();

        private string productNetwork = "public";

        private string productSuffix;

        private ProtocolType protocol = ProtocolType.HTTP;

        private Dictionary<string, string> queryParameters = new Dictionary<string, string>();

        private string regionId;

        public SignatureVersion? SysSignatureVersion { get; set; }
        internal string SigningPath { get; set; }

        public string SysEndpointSuffix { get; set; }
        private Dictionary<string, string> signingCredentialHeaders = new Dictionary<string, string>();
        public string StringToSign;
        private UserAgent userAgentConfig;

        public AcsRequest(string product) : base(null)
        {
            DictionaryUtil.Add(Headers, "x-sdk-client", "Net/2.0.0");
            DictionaryUtil.Add(Headers, "x-sdk-invoke-type", "normal");
            Product = product;
        }

        internal AcsRequest<T> CopyForSigning()
        {
            // Keep the concrete product request type and its business properties.
            // Signers mutate headers and query parameters, so detach those collections.
            var copy = (AcsRequest<T>)MemberwiseClone();
            copy.Headers = Headers == null ? null : new Dictionary<string, string>(Headers, Headers.Comparer);
            copy.QueryParameters = QueryParameters == null
                ? null
                : new Dictionary<string, string>(QueryParameters, QueryParameters.Comparer);
            copy.signingCredentialHeaders = new Dictionary<string, string>(signingCredentialHeaders);
            return copy;
        }

        protected HttpRequest SignModernRequest(Signer signer, AlibabaCloudCredentials credentials,
            FormatType? format, ProductDomain domain, string path, bool rpc)
        {
            var version = SysSignatureVersion.Value;
            if (version == Auth.SignatureVersion.V4 && string.IsNullOrEmpty(Product))
                throw new ArgumentException("Signature V4 requires the request product code");
            if (signer != null && !(signer is ModernHmacSigner) && !(credentials is BearerTokenCredential))
                throw new ArgumentException("V3/V4 requires a matching HMAC signer");
            if (signer is ModernHmacSigner && signer.GetSignerVersion() != (version == Auth.SignatureVersion.V4 ? "4.0" : "3.0"))
                throw new ArgumentException("Signer does not match the selected signature version");
            if (Method.AllowsBody() && BodyParameters != null && BodyParameters.Count > 0)
            {
                if (ContentType == FormatType.JSON)
                    SetContent(System.Text.Encoding.UTF8.GetBytes(Newtonsoft.Json.JsonConvert.SerializeObject(BodyParameters)), "UTF-8", FormatType.JSON);
                else
                    SetContent(ParameterHelper.GetFormData(BodyParameters), "UTF-8", FormatType.FORM);
            }
            var payload = Method.AllowsBody() ? (Content ?? new byte[0]) : new byte[0];
            var headers = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var entry in Headers)
            {
                var key = entry.Key.ToLowerInvariant();
                string previous;
                if (entry.Value == null || (signingCredentialHeaders.TryGetValue(key, out previous) && previous == entry.Value)) continue;
                if (key == "accept" && entry.Value == AcceptFormat.ToString()) continue;
                headers[key] = headers.ContainsKey(key) ? headers[key] + "," + entry.Value.Trim() : entry.Value.Trim();
            }
            string accept;
            if (!headers.TryGetValue("accept", out accept))
                headers["accept"] = ParameterHelper.FormatTypeToString(format ?? AcceptFormat);
            signingCredentialHeaders.Clear();
            headers.Remove("authorization");
            headers.Remove("x-acs-content-sm3");
            headers["host"] = domain.DomainName;
            headers["x-acs-date"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
            headers["x-acs-signature-nonce"] = Guid.NewGuid().ToString();
            if (Version != null) headers["x-acs-version"] = Version;
            if (ActionName != null) headers["x-acs-action"] = ActionName;
            headers["x-acs-content-sha256"] = ModernHmacSigner.Hash(payload);
            var session = credentials as BasicSessionCredentials;
            if (signer != null && session != null && session.GetSessionToken() != null)
            {
                signingCredentialHeaders["x-acs-security-token"] = session.GetSessionToken();
                signingCredentialHeaders["x-acs-accesskey-id"] = credentials.GetAccessKeyId();
                foreach (var entry in signingCredentialHeaders) headers[entry.Key] = entry.Value;
            }
            var query = new Dictionary<string, string>(QueryParameters);
            if (rpc && !string.IsNullOrEmpty(RegionId) && !query.ContainsKey("RegionId") && !BodyParameters.ContainsKey("RegionId"))
                query["RegionId"] = RegionId;
            var queryString = ModernSignatureComposer.Query(query, version);
            path = string.IsNullOrEmpty(path) ? "/" : path;
            // Uri normalizes the path exactly as the HTTP transport will send it.
            var target = new Uri(Protocol.ToString().ToLowerInvariant() + "://" + domain.DomainName + path);
            path = target.AbsolutePath;
            if (signer != null && credentials != null)
            {
                var bearer = credentials as BearerTokenCredential;
                if (bearer != null) headers["authorization"] = "Bearer " + bearer.GetBearerToken();
                else
                {
                    StringToSign = ModernSignatureComposer.CanonicalRequest(Method, path, queryString, headers, payload);
                    headers["authorization"] = ModernSignatureComposer.Authorization(version, credentials,
                        headers["x-acs-date"].Substring(0, 10).Replace("-", ""),
                        ModernSignatureComposer.GetRegion(domain.DomainName, RegionId, SysEndpointSuffix), Product, headers, StringToSign);
                }
            }
            Headers = headers;
            Url = target.GetLeftPart(UriPartial.Authority) + path + (queryString.Length == 0 ? "" : "?" + queryString);
            return this;
        }

        public virtual string Product { get; set; }
        public virtual string Version { get; set; }
        public virtual string ActionName { get; set; }
        public virtual string RegionId
        {
            get
            {
                return regionId;
            }
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    var match = Regex.Match(value, "^[a-zA-Z0-9_-]+$");
                    if (!match.Success)
                    {
                        throw new ArgumentException("regionId is invalid", "regionId");
                    }
                }
                
                regionId = value;
            }
        }
        public virtual string SecurityToken { get; set; }
        public ISignatureComposer Composer { get; set; }
        public string LocationProduct { get; set; }
        public string LocationEndpointType { get; set; }
        public ProductDomain ProductDomain { get; set; }

        public string ProductNetwork
        {
            get
            {
                return productNetwork;
            }
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    var match = Regex.Match(value, "^[a-zA-Z0-9_-]+$");
                    if (!match.Success)
                    {
                        throw new ArgumentException("productNetwork is invalid", "productNetwork");
                    }
                }
                
                productNetwork = value;
            }
        }

        public string ProductSuffix
        {
            get
            {
                return productSuffix;
            }
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    var match = Regex.Match(value, "^[a-zA-Z0-9_-]+$");
                    if (!match.Success)
                    {
                        throw new ArgumentException("productSuffix is invalid", "productSuffix");
                    }
                }
                
                productSuffix = value;
            }
        }

        public virtual FormatType AcceptFormat
        {
            get { return acceptFormat; }
            set
            {
                acceptFormat = value;
                DictionaryUtil.Add(Headers, "Accept", value.ToString());
            }
        }

        public ProtocolType Protocol
        {
            get { return protocol; }
            set { protocol = value; }
        }

        public Dictionary<string, string> QueryParameters
        {
            get { return queryParameters; }
            set { queryParameters = value; }
        }

        public Dictionary<string, string> DomainParameters
        {
            get { return domainParameters; }
            set { domainParameters = value; }
        }

        public Dictionary<string, string> BodyParameters
        {
            get { return bodyParameters; }
            set { bodyParameters = value; }
        }

        public Dictionary<string, string> ProductEndpointMap { get; set; }

        public string ProductEndpointType { get; set; }

        public void SetProductDomain(string endpoint = "")
        {
            bool local = endpoint == "";
            if (endpoint == "")
            {
                endpoint = GetProductEndpoint();
            }

            if (endpoint != "" && ProductDomain == null)
            {
                ProductDomain = new ProductDomain { ProductName = Product, DomainName = endpoint, Source = local ? "l" : "p" };
            }
        }

        public void SetEndpoint(string endpoint)
        {
            ProductDomain = new ProductDomain { ProductName = Product, DomainName = endpoint };
        }

        public string GetProductEndpoint()
        {
            if (ProductEndpointMap == null && ProductEndpointType == null)
            {
                return "";
            }

            foreach (var endpointItem in ProductEndpointMap)
            {
                if (endpointItem.Key == RegionId)
                {
                    return endpointItem.Value;
                }
            }

            var endpoint = "";
            if (ProductEndpointType == "central")
            {
                endpoint = "<product_id><suffix><network>.aliyuncs.com";
            }
            else if (ProductEndpointType == "regional")
            {
                endpoint = "<product_id><suffix><network>.<region_id>.aliyuncs.com";
                endpoint = endpoint.Replace("<region_id>", RegionId);
            }

            if (string.IsNullOrWhiteSpace(ProductSuffix))
            {
                endpoint = endpoint.Replace("<suffix>", string.Empty);
            }
            else
            {
                endpoint = endpoint.Replace("<suffix>", ProductSuffix);
            }

            bool local = endpoint == "";
            if (endpoint == "")
            {
                return "";
            }

            endpoint = endpoint.Replace("<product_id>", Product.ToLower());

            endpoint = ProductNetwork == "public" ?
                endpoint.Replace("<network>", "") :
                endpoint.Replace("<network>", "-" + ProductNetwork);

            return endpoint;
        }

        public static string ConcatQueryString(Dictionary<string, string> parameters)
        {
            if (null == parameters)
            {
                return null;
            }

            var sb = new StringBuilder();

            foreach (var entry in parameters)
            {
                var key = entry.Key;
                var val = entry.Value;

                sb.Append(AcsURLEncoder.Encode(key));
                if (val != null)
                {
                    sb.Append("=").Append(AcsURLEncoder.Encode(val));
                }

                sb.Append("&");
            }

            var strIndex = sb.Length;
            if (parameters.Count > 0)
            {
                sb.Remove(strIndex - 1, 1);
            }

            return sb.ToString();
        }

        public HttpRequest SignRequest(Signer signer, Credential credential,
            FormatType? format, ProductDomain domain)
        {
            return SignRequest(signer, new LegacyCredentials(credential), format, domain);
        }

        public abstract HttpRequest SignRequest(Signer signer, AlibabaCloudCredentials credentials,
            FormatType? format, ProductDomain domain);

        public abstract string ComposeUrl(string endpoint, Dictionary<string, string> queries);

        public abstract T GetResponse(UnmarshallerContext unmarshallerContext);

        public virtual bool CheckShowJsonItemName()
        {
            return true;
        }

        public UserAgent GetSysUserAgentConfig()
        {
            return userAgentConfig;
        }

        public void AppendUserAgent(string key, string value)
        {
            if (userAgentConfig == null)
            {
                userAgentConfig = new UserAgent();
            }

            userAgentConfig.AppendUserAgent(key, value);
        }
    }
}
