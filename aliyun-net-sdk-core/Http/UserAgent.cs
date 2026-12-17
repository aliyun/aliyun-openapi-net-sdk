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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

using Aliyun.Acs.Core.Utils;

namespace Aliyun.Acs.Core.Http
{
    public class UserAgent
    {
        private static string DEFAULT_MESSAGE;
        private const string ProductVersionResource = "Aliyun.Sdk.ProductVersion";
        private static readonly ConcurrentDictionary<Type, string> ProductVersions =
            new ConcurrentDictionary<Type, string>();
        private static readonly string SdkIdentity = " acua/1.0.0 (l=CSharp/" +
            Environment.Version + ";d=openapi-core@" + Assembly.GetExecutingAssembly().GetName().Version.ToString(3) +
            ";sg=1;ac=n;pv=";

        private readonly List<string> excludedList = new List<string>();
        private readonly Dictionary<string, string> userAgent = new Dictionary<string, string>();

        static UserAgent()
        {
            DEFAULT_MESSAGE = "Alibaba Cloud (" + GetOsVersion() + ") " + GetClientVersion(RuntimeEnvironment.GetRuntimeDirectory()) + " Core/" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public UserAgent()
        {
            SetTheValue();
        }

        public void SetTheValue()
        {
            excludedList.Add("core");
            excludedList.Add("microsoft.netcore.app");
        }

        private static string GetOsVersion()
        {
#if NETSTANDARD2_0
            return RuntimeInformation.OSDescription;
#else
            return Environment.OSVersion.ToString();
#endif
        }

        [Obsolete]
        public string GetRuntimeRegexValue(string value)
        {
            return GetClientVersion(value);
        }

        private static string GetClientVersion(string value)
        {
            var rx = new Regex(@"(\.NET).*(\\|\/).*(\d)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var matches = rx.Match(value);
            char[] separator = { '\\', '/' };

            if (matches.Success)
            {
                var clientValueArray = matches.Value.Split(separator);
                return BuildClientVersion(clientValueArray);
            }

            return "RuntimeNotFound";
        }

        private static string BuildClientVersion(string[] value)
        {
            var finalValue = "";
            for (var i = 0; i < value.Length - 1; ++i)
            {
                finalValue += value[i].Replace(".", "").ToLower();
            }

            finalValue += "/" + value[value.Length - 1];

            return finalValue;
        }

        public static string GetDefaultMessage()
        {
            return DEFAULT_MESSAGE;
        }

        public void AppendUserAgent(string key, string value)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
            {
                return;
            }

            if (excludedList.Contains(key.ToLowerInvariant()))
            {
                return;
            }

            DictionaryUtil.Add(userAgent, key, value);
        }

        public ReadOnlyDictionary<string, string> GetSysUserAgentDict()
        {
            return new ReadOnlyDictionary<string, string>(userAgent);
        }

        internal static string AddProductVersion(string legacy, Type requestType)
        {
            var version = ProductVersions.GetOrAdd(requestType, ResolveProductVersion);
            if (version.Length == 0)
            {
                return legacy;
            }

            return legacy.Replace("acua/", "acua%2F").Replace("acuc/", "acuc%2F") + SdkIdentity + version + ")";
        }

        private static string ResolveProductVersion(Type requestType)
        {
            if (requestType == typeof(CommonRpcRequest) || requestType == typeof(CommonRoaRequest))
            {
                return "n";
            }

            for (var type = requestType; type != null; type = type.GetTypeInfo().BaseType)
            {
                var assembly = type.GetTypeInfo().Assembly;
                if (!assembly.GetName().Name.StartsWith("aliyun-net-sdk-", StringComparison.Ordinal) ||
                    assembly == typeof(UserAgent).GetTypeInfo().Assembly ||
                    type.Namespace == null || type.Namespace.IndexOf(".Model.", StringComparison.Ordinal) < 0)
                {
                    continue;
                }

                try
                {
                    using (var stream = assembly.GetManifestResourceStream(ProductVersionResource))
                    {
                        if (stream == null)
                        {
                            return "u";
                        }

                        using (var reader = new StreamReader(stream, Encoding.UTF8))
                        {
                            var version = reader.ReadLine();
                            if (string.IsNullOrEmpty(version) || version == "n" || version.Length > 128)
                            {
                                return "u";
                            }

                            foreach (var character in version)
                            {
                                if (char.IsControl(character))
                                {
                                    return "u";
                                }
                            }

                            return Uri.EscapeDataString(version).Replace("%2B", "+");
                        }
                    }
                }
                catch (IOException)
                {
                    return "u";
                }
                catch (UriFormatException)
                {
                    return "u";
                }
            }

            return "";
        }

        public static string Resolve(UserAgent requestConfig, UserAgent clientConfig)
        {
            var finalDict = new Dictionary<string, string>();
            if (clientConfig != null && clientConfig.GetSysUserAgentDict().Count > 0)
            {
                finalDict = new Dictionary<string, string>(clientConfig.GetSysUserAgentDict());
            }

            if (requestConfig != null && requestConfig.GetSysUserAgentDict().Count > 0)
            {
                finalDict = new Dictionary<string, string>(requestConfig.GetSysUserAgentDict());
            }

            var agent = new StringBuilder(DEFAULT_MESSAGE);

            foreach (var item in finalDict)
            {
                agent.Append(" " + item.Key + "/" + item.Value);
            }

            return agent.ToString();
        }
    }
}
