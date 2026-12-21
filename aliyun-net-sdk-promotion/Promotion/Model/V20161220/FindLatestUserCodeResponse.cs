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
using Newtonsoft.Json;
using Aliyun.Acs.Core;

namespace Aliyun.Acs.Promotion.Model.V20161220
{
	public class FindLatestUserCodeResponse : AcsResponse
	{

		private string msg;

		private string code;

		private List<FindLatestUserCode_PromotionCode> data;

		public string Msg
		{
			get
			{
				return msg;
			}
			set	
			{
				msg = value;
			}
		}

		public string Code
		{
			get
			{
				return code;
			}
			set	
			{
				code = value;
			}
		}

		public List<FindLatestUserCode_PromotionCode> Data
		{
			get
			{
				return data;
			}
			set	
			{
				data = value;
			}
		}

		public class FindLatestUserCode_PromotionCode
		{

			private string activityCode;

			private int? restrictAllUser;

			private long? ownerHid;

			private string expireTime;

			private int? restrictSingleUser;

			private string effectiveTime;

			private string promotionCode;

			private int? niche;

			private int? suitableCrow;

			private int? id;

			private long? ownerId;

			public string ActivityCode
			{
				get
				{
					return activityCode;
				}
				set	
				{
					activityCode = value;
				}
			}

			public int? RestrictAllUser
			{
				get
				{
					return restrictAllUser;
				}
				set	
				{
					restrictAllUser = value;
				}
			}

			public long? OwnerHid
			{
				get
				{
					return ownerHid;
				}
				set	
				{
					ownerHid = value;
				}
			}

			public string ExpireTime
			{
				get
				{
					return expireTime;
				}
				set	
				{
					expireTime = value;
				}
			}

			public int? RestrictSingleUser
			{
				get
				{
					return restrictSingleUser;
				}
				set	
				{
					restrictSingleUser = value;
				}
			}

			public string EffectiveTime
			{
				get
				{
					return effectiveTime;
				}
				set	
				{
					effectiveTime = value;
				}
			}

			public string PromotionCode
			{
				get
				{
					return promotionCode;
				}
				set	
				{
					promotionCode = value;
				}
			}

			public int? Niche
			{
				get
				{
					return niche;
				}
				set	
				{
					niche = value;
				}
			}

			public int? SuitableCrow
			{
				get
				{
					return suitableCrow;
				}
				set	
				{
					suitableCrow = value;
				}
			}

			public int? Id
			{
				get
				{
					return id;
				}
				set	
				{
					id = value;
				}
			}

			public long? OwnerId
			{
				get
				{
					return ownerId;
				}
				set	
				{
					ownerId = value;
				}
			}
		}
	}
}
