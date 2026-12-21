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

using Aliyun.Acs.Core.Transform;
using Aliyun.Acs.quickbi_public.Model.V20220101;

namespace Aliyun.Acs.quickbi_public.Transform.V20220101
{
    public class QueryUserCreditUsageResponseUnmarshaller
    {
        public static QueryUserCreditUsageResponse Unmarshall(UnmarshallerContext _ctx)
        {
			QueryUserCreditUsageResponse queryUserCreditUsageResponse = new QueryUserCreditUsageResponse();

			queryUserCreditUsageResponse.HttpResponse = _ctx.HttpResponse;
			queryUserCreditUsageResponse.RequestId = _ctx.StringValue("QueryUserCreditUsage.RequestId");
			queryUserCreditUsageResponse.Success = _ctx.BooleanValue("QueryUserCreditUsage.Success");

			QueryUserCreditUsageResponse.QueryUserCreditUsage_Result result = new QueryUserCreditUsageResponse.QueryUserCreditUsage_Result();
			result.HasMore = _ctx.BooleanValue("QueryUserCreditUsage.Result.HasMore");
			result.PageNum = _ctx.IntegerValue("QueryUserCreditUsage.Result.PageNum");
			result.PageSize = _ctx.IntegerValue("QueryUserCreditUsage.Result.PageSize");
			result.Total = _ctx.LongValue("QueryUserCreditUsage.Result.Total");

			List<QueryUserCreditUsageResponse.QueryUserCreditUsage_Result.QueryUserCreditUsage_RecordsItem> result_records = new List<QueryUserCreditUsageResponse.QueryUserCreditUsage_Result.QueryUserCreditUsage_RecordsItem>();
			for (int i = 0; i < _ctx.Length("QueryUserCreditUsage.Result.Records.Length"); i++) {
				QueryUserCreditUsageResponse.QueryUserCreditUsage_Result.QueryUserCreditUsage_RecordsItem recordsItem = new QueryUserCreditUsageResponse.QueryUserCreditUsage_Result.QueryUserCreditUsage_RecordsItem();
				recordsItem.RemainingCredit = _ctx.DoubleValue("QueryUserCreditUsage.Result.Records["+ i +"].RemainingCredit");
				recordsItem.ConsumeProgress = _ctx.DoubleValue("QueryUserCreditUsage.Result.Records["+ i +"].ConsumeProgress");
				recordsItem.UserId = _ctx.StringValue("QueryUserCreditUsage.Result.Records["+ i +"].UserId");
				recordsItem.Nick = _ctx.StringValue("QueryUserCreditUsage.Result.Records["+ i +"].Nick");
				recordsItem.UsedCredit = _ctx.DoubleValue("QueryUserCreditUsage.Result.Records["+ i +"].UsedCredit");
				recordsItem.YunAccount = _ctx.StringValue("QueryUserCreditUsage.Result.Records["+ i +"].YunAccount");
				recordsItem.CreditLimit = _ctx.DoubleValue("QueryUserCreditUsage.Result.Records["+ i +"].CreditLimit");

				result_records.Add(recordsItem);
			}
			result.Records = result_records;
			queryUserCreditUsageResponse.Result = result;
        
			return queryUserCreditUsageResponse;
        }
    }
}
