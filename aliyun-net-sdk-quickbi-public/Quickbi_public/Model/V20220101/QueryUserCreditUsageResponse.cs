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

namespace Aliyun.Acs.quickbi_public.Model.V20220101
{
	public class QueryUserCreditUsageResponse : AcsResponse
	{

		private string requestId;

		private bool? success;

		private QueryUserCreditUsage_Result result;

		public string RequestId
		{
			get
			{
				return requestId;
			}
			set	
			{
				requestId = value;
			}
		}

		public bool? Success
		{
			get
			{
				return success;
			}
			set	
			{
				success = value;
			}
		}

		public QueryUserCreditUsage_Result Result
		{
			get
			{
				return result;
			}
			set	
			{
				result = value;
			}
		}

		public class QueryUserCreditUsage_Result
		{

			private bool? hasMore;

			private int? pageNum;

			private int? pageSize;

			private long? total;

			private List<QueryUserCreditUsage_RecordsItem> records;

			public bool? HasMore
			{
				get
				{
					return hasMore;
				}
				set	
				{
					hasMore = value;
				}
			}

			public int? PageNum
			{
				get
				{
					return pageNum;
				}
				set	
				{
					pageNum = value;
				}
			}

			public int? PageSize
			{
				get
				{
					return pageSize;
				}
				set	
				{
					pageSize = value;
				}
			}

			public long? Total
			{
				get
				{
					return total;
				}
				set	
				{
					total = value;
				}
			}

			public List<QueryUserCreditUsage_RecordsItem> Records
			{
				get
				{
					return records;
				}
				set	
				{
					records = value;
				}
			}

			public class QueryUserCreditUsage_RecordsItem
			{

				private double? remainingCredit;

				private double? consumeProgress;

				private string userId;

				private string nick;

				private double? usedCredit;

				private string yunAccount;

				private double? creditLimit;

				public double? RemainingCredit
				{
					get
					{
						return remainingCredit;
					}
					set	
					{
						remainingCredit = value;
					}
				}

				public double? ConsumeProgress
				{
					get
					{
						return consumeProgress;
					}
					set	
					{
						consumeProgress = value;
					}
				}

				public string UserId
				{
					get
					{
						return userId;
					}
					set	
					{
						userId = value;
					}
				}

				public string Nick
				{
					get
					{
						return nick;
					}
					set	
					{
						nick = value;
					}
				}

				public double? UsedCredit
				{
					get
					{
						return usedCredit;
					}
					set	
					{
						usedCredit = value;
					}
				}

				public string YunAccount
				{
					get
					{
						return yunAccount;
					}
					set	
					{
						yunAccount = value;
					}
				}

				public double? CreditLimit
				{
					get
					{
						return creditLimit;
					}
					set	
					{
						creditLimit = value;
					}
				}
			}
		}
	}
}
