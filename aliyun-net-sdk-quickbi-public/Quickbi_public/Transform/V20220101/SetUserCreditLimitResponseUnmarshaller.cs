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
    public class SetUserCreditLimitResponseUnmarshaller
    {
        public static SetUserCreditLimitResponse Unmarshall(UnmarshallerContext _ctx)
        {
			SetUserCreditLimitResponse setUserCreditLimitResponse = new SetUserCreditLimitResponse();

			setUserCreditLimitResponse.HttpResponse = _ctx.HttpResponse;
			setUserCreditLimitResponse.RequestId = _ctx.StringValue("SetUserCreditLimit.RequestId");
			setUserCreditLimitResponse.Success = _ctx.BooleanValue("SetUserCreditLimit.Success");

			SetUserCreditLimitResponse.SetUserCreditLimit_Result result = new SetUserCreditLimitResponse.SetUserCreditLimit_Result();
			result.SuccessCount = _ctx.IntegerValue("SetUserCreditLimit.Result.SuccessCount");

			List<SetUserCreditLimitResponse.SetUserCreditLimit_Result.SetUserCreditLimit_FailedListItem> result_failedList = new List<SetUserCreditLimitResponse.SetUserCreditLimit_Result.SetUserCreditLimit_FailedListItem>();
			for (int i = 0; i < _ctx.Length("SetUserCreditLimit.Result.FailedList.Length"); i++) {
				SetUserCreditLimitResponse.SetUserCreditLimit_Result.SetUserCreditLimit_FailedListItem failedListItem = new SetUserCreditLimitResponse.SetUserCreditLimit_Result.SetUserCreditLimit_FailedListItem();
				failedListItem.UserId = _ctx.StringValue("SetUserCreditLimit.Result.FailedList["+ i +"].UserId");
				failedListItem.Nick = _ctx.StringValue("SetUserCreditLimit.Result.FailedList["+ i +"].Nick");
				failedListItem.FailReason = _ctx.StringValue("SetUserCreditLimit.Result.FailedList["+ i +"].FailReason");

				result_failedList.Add(failedListItem);
			}
			result.FailedList = result_failedList;
			setUserCreditLimitResponse.Result = result;
        
			return setUserCreditLimitResponse;
        }
    }
}
