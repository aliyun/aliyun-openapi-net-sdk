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
    public class SaveCodeCommonUseLogRequest : RpcAcsRequest<SaveCodeCommonUseLogResponse>
    {
        public SaveCodeCommonUseLogRequest()
            : base("Promotion", "2016-12-20", "SaveCodeCommonUseLog", "hsf下线", "openAPI")
        {
			Method = MethodType.POST;
        }

		private long? codeId;

		private string usedScene;

		private string memo;

		private long? usedAliyunId;

		private string usedTime;

		public long? CodeId
		{
			get
			{
				return codeId;
			}
			set	
			{
				codeId = value;
				DictionaryUtil.Add(QueryParameters, "codeId", value.ToString());
			}
		}

		public string UsedScene
		{
			get
			{
				return usedScene;
			}
			set	
			{
				usedScene = value;
				DictionaryUtil.Add(QueryParameters, "usedScene", value);
			}
		}

		public string Memo
		{
			get
			{
				return memo;
			}
			set	
			{
				memo = value;
				DictionaryUtil.Add(QueryParameters, "memo", value);
			}
		}

		public long? UsedAliyunId
		{
			get
			{
				return usedAliyunId;
			}
			set	
			{
				usedAliyunId = value;
				DictionaryUtil.Add(QueryParameters, "usedAliyunId", value.ToString());
			}
		}

		public string UsedTime
		{
			get
			{
				return usedTime;
			}
			set	
			{
				usedTime = value;
				DictionaryUtil.Add(QueryParameters, "usedTime", value);
			}
		}

        public override SaveCodeCommonUseLogResponse GetResponse(UnmarshallerContext unmarshallerContext)
        {
            return SaveCodeCommonUseLogResponseUnmarshaller.Unmarshall(unmarshallerContext);
        }
    }
}
