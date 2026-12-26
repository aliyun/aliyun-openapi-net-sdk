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
using System.Runtime.CompilerServices;
using Aliyun.Acs.Core.Auth;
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
        private static readonly ConditionalWeakTable<Type, string> ProductVersions =
            new ConditionalWeakTable<Type, string>();
        private static readonly Dictionary<string, string> AgentRules = new Dictionary<string, string>
        {
            { "CURSOR_AGENT", "c" },
            { "CLAUDECODE", "b" },
            { "CLAUDE_CODE", "b" },
            { "GEMINI_CLI", "j" },
            { "AUGMENT_AGENT", "a" },
            { "OPENCODE", "o" },
            { "OPENCODE_CLIENT", "o" },
            { "CLINE_ACTIVE", "l" },
            { "CODEX_SHELL", "d" },
            { "CODEX_SANDBOX", "d" },
            { "PI_CODING_AGENT", "p" },
            { "KIRO_SESSION_ID", "v" },
            { "ANTIGRAVITY_AGENT", "e" },
            { "AMP_CURRENT_THREAD_ID", "f" },
            { "COPILOT_CLI", "x" },
            { "QWENWORK_BASE_URL", "y" },
            { "QODERWORK_EXECUTION_ENV", "y" },
            { "QODERCN_CLI", "r" },
            { "QODER_AGENT", "q" },
            { "QODER_CLI", "r" },
            { "QWENPAW_LOG_LEVEL", "s" },
            { "WORKBUDDY_APP_NAME", "w" },
            { "TRAE_BRAND_NAME", "t" },
            { "HERMES_AGENT", "k" },
            { "DSH_SHELL", "h" },
            { "MAVIS_SESSION_TRANSFER_CLIENT", "i" },
            { "KIMI_AGENT_CLIENT_ID", "m" },
            { "ZCODE_APP_VERSION", "z" },
            { "ALIBABA_CLOUD_OPEN_AGENT", "n" },
        };

        private static readonly string SdkIdentity = " acua/1.0.0 (l=CSharp/" +
            Environment.Version + ";d=openapi-core@" + Assembly.GetExecutingAssembly().GetName().Version.ToString(3) +
            ";sg=1;a=" + Agents(Environment.GetEnvironmentVariable) + ";ac=n;cp=";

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

        internal static string Agents(Func<string, string> read)
        {
            var codes = new SortedSet<string>(StringComparer.Ordinal);
            try
            {
                foreach (var rule in AgentRules)
                {
                    if (!string.IsNullOrWhiteSpace(read(rule.Key))) codes.Add(rule.Value);
                }
                if (codes.Count == 0) return string.IsNullOrWhiteSpace(read("AGENT")) ? "u" : "g";
                return string.Join(",", codes);
            }
            catch (System.Security.SecurityException)
            {
                return "u";
            }
        }

        private static bool Valid(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsControl(value[i])) return false;
                if (char.IsSurrogate(value[i]))
                {
                    if (!char.IsSurrogatePair(value, i)) return false;
                    i++;
                }
            }
            return true;
        }

        private static string Encode(string value, bool custom)
        {
            var result = new StringBuilder();
            foreach (var b in Encoding.UTF8.GetBytes(value))
            {
                char c = (char)b;
                bool safe = custom ? b >= 32 && b <= 126 && "%()\\".IndexOf(c) < 0
                    : b < 128 && (char.IsLetterOrDigit(c) || "._~:/+@-".IndexOf(c) >= 0);
                if (safe) result.Append(c);
                else result.Append('%').Append(b.ToString("X2"));
            }
            return result.ToString();
        }

        private static void AddValid(Dictionary<string, string> entries, UserAgent config)
        {
            if (config == null) return;
            foreach (var entry in config.userAgent)
            {
                if (Valid(entry.Key) && Valid(entry.Value)) entries[entry.Key] = entry.Value;
            }
        }

        internal static string Format(Type requestType, AlibabaCloudCredentials credentials, string source,
            UserAgent client, UserAgent request, string raw)
        {
            var version = ProductVersions.GetValue(requestType, ResolveProductVersion);
            var result = DEFAULT_MESSAGE + SdkIdentity + CredentialPath.From(credentials) +
                ";ep=" + source + (version.Length == 0 ? "" : ";pv=" + version) + ")";
            var entries = new Dictionary<string, string>();
            AddValid(entries, client);
            AddValid(entries, request);
            var custom = new StringBuilder();
            foreach (var entry in entries)
            {
                if (custom.Length > 0) custom.Append(' ');
                custom.Append(entry.Key).Append('/').Append(entry.Value);
            }
            if (!string.IsNullOrEmpty(raw) && Valid(raw))
            {
                if (custom.Length > 0) custom.Append(' ');
                custom.Append(raw);
            }
            return custom.Length == 0 ? result : result + " acuc/0.1 (" + Encode(custom.ToString(), true) + ")";
        }

        internal static string ReadVersion(Stream stream)
        {
            if (stream == null) return "u";
            using (var reader = new StreamReader(stream, new UTF8Encoding(false, true)))
            {
                var version = reader.ReadLine();
                if (string.IsNullOrEmpty(version) || version == "n" || version.Length > 128 ||
                    reader.ReadLine() != null || !Valid(version)) return "u";
                return Encode(version, false);
            }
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

                return LoadVersion(assembly);
            }

            return "";
        }

        internal static string LoadVersion(Assembly assembly)
        {
            try
            {
                return ReadVersion(assembly.GetManifestResourceStream(ProductVersionResource));
            }
            catch (IOException)
            {
                return "u";
            }
            catch (DecoderFallbackException)
            {
                return "u";
            }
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
