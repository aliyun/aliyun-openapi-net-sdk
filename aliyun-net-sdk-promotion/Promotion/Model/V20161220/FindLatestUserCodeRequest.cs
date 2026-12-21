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
using System.Collections.Generic;

using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Http;
using Aliyun.Acs.Core.Transform;
using Aliyun.Acs.Core.Utils;
using Aliyun.Acs.Promotion.Transform;
using Aliyun.Acs.Promotion.Transform.V20161220;

namespace Aliyun.Acs.Promotion.Model.V20161220
{
    public class FindLatestUserCodeRequest : RpcAcsRequest<FindLatestUserCodeResponse>
    {
        public FindLatestUserCodeRequest()
            : base("Promotion", "2016-12-20", "FindLatestUserCode", "hsf下线", "openAPI")
        {
			Method = MethodType.POST;
        }

		private string definitionCode;

		private long? aliuid;

		public string DefinitionCode
		{
			get
			{
				return definitionCode;
			}
			set	
			{
				definitionCode = value;
				DictionaryUtil.Add(QueryParameters, "definitionCode", value);
			}
		}

		public long? Aliuid
		{
			get
			{
				return aliuid;
			}
			set	
			{
				aliuid = value;
				DictionaryUtil.Add(QueryParameters, "aliuid", value.ToString());
			}
		}

        public override FindLatestUserCodeResponse GetResponse(UnmarshallerContext unmarshallerContext)
        {
            return FindLatestUserCodeResponseUnmarshaller.Unmarshall(unmarshallerContext);
        }
    }
}
