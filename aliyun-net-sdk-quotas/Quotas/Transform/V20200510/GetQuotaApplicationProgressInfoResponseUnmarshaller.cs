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
using Aliyun.Acs.quotas.Model.V20200510;

namespace Aliyun.Acs.quotas.Transform.V20200510
{
    public class GetQuotaApplicationProgressInfoResponseUnmarshaller
    {
        public static GetQuotaApplicationProgressInfoResponse Unmarshall(UnmarshallerContext _ctx)
        {
			GetQuotaApplicationProgressInfoResponse getQuotaApplicationProgressInfoResponse = new GetQuotaApplicationProgressInfoResponse();

			getQuotaApplicationProgressInfoResponse.HttpResponse = _ctx.HttpResponse;
			getQuotaApplicationProgressInfoResponse.RequestId = _ctx.StringValue("GetQuotaApplicationProgressInfo.RequestId");
			getQuotaApplicationProgressInfoResponse.HttpStatusCode = _ctx.IntegerValue("GetQuotaApplicationProgressInfo.HttpStatusCode");
			getQuotaApplicationProgressInfoResponse.ErrorMsg = _ctx.StringValue("GetQuotaApplicationProgressInfo.ErrorMsg");
			getQuotaApplicationProgressInfoResponse.DynamicCode = _ctx.StringValue("GetQuotaApplicationProgressInfo.DynamicCode");
			getQuotaApplicationProgressInfoResponse.DynamicMessage = _ctx.StringValue("GetQuotaApplicationProgressInfo.DynamicMessage");
			getQuotaApplicationProgressInfoResponse.ErrorCode = _ctx.StringValue("GetQuotaApplicationProgressInfo.ErrorCode");
			getQuotaApplicationProgressInfoResponse.Success = _ctx.BooleanValue("GetQuotaApplicationProgressInfo.Success");

			GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module module = new GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module();
			module.Status = _ctx.StringValue("GetQuotaApplicationProgressInfo.Module.Status");
			module.Percent = _ctx.IntegerValue("GetQuotaApplicationProgressInfo.Module.Percent");
			module.ApplicationId = _ctx.StringValue("GetQuotaApplicationProgressInfo.Module.ApplicationId");

			GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module.GetQuotaApplicationProgressInfo_EstimatedApprovalDuration estimatedApprovalDuration = new GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module.GetQuotaApplicationProgressInfo_EstimatedApprovalDuration();
			estimatedApprovalDuration.Duration = _ctx.IntegerValue("GetQuotaApplicationProgressInfo.Module.EstimatedApprovalDuration.Duration");
			estimatedApprovalDuration.Unit = _ctx.StringValue("GetQuotaApplicationProgressInfo.Module.EstimatedApprovalDuration.Unit");
			module.EstimatedApprovalDuration = estimatedApprovalDuration;

			GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module.GetQuotaApplicationProgressInfo_ReminderInfo reminderInfo = new GetQuotaApplicationProgressInfoResponse.GetQuotaApplicationProgressInfo_Module.GetQuotaApplicationProgressInfo_ReminderInfo();
			reminderInfo.NextRemindTime = _ctx.StringValue("GetQuotaApplicationProgressInfo.Module.ReminderInfo.NextRemindTime");
			reminderInfo.CanRemind = _ctx.BooleanValue("GetQuotaApplicationProgressInfo.Module.ReminderInfo.CanRemind");
			reminderInfo.Reason = _ctx.StringValue("GetQuotaApplicationProgressInfo.Module.ReminderInfo.Reason");
			module.ReminderInfo = reminderInfo;
			getQuotaApplicationProgressInfoResponse.Module = module;
        
			return getQuotaApplicationProgressInfoResponse;
        }
    }
}
