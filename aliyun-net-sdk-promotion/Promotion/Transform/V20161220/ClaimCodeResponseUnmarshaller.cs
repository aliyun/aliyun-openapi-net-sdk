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
using Aliyun.Acs.Promotion.Model.V20161220;

namespace Aliyun.Acs.Promotion.Transform.V20161220
{
    public class ClaimCodeResponseUnmarshaller
    {
        public static ClaimCodeResponse Unmarshall(UnmarshallerContext _ctx)
        {
			ClaimCodeResponse claimCodeResponse = new ClaimCodeResponse();

			claimCodeResponse.HttpResponse = _ctx.HttpResponse;
			claimCodeResponse.Msg = _ctx.StringValue("ClaimCode.msg");
			claimCodeResponse.Code = _ctx.StringValue("ClaimCode.code");
			claimCodeResponse.RestrictSingleUser = _ctx.IntegerValue("ClaimCode.restrictSingleUser");
			claimCodeResponse.EffectiveTime = _ctx.StringValue("ClaimCode.effectiveTime");
			claimCodeResponse.PromotionCode = _ctx.StringValue("ClaimCode.promotionCode");
			claimCodeResponse.OwnerId = _ctx.LongValue("ClaimCode.ownerId");
			claimCodeResponse.RestrictAllUser = _ctx.IntegerValue("ClaimCode.restrictAllUser");
			claimCodeResponse.ActivityCode = _ctx.StringValue("ClaimCode.activityCode");
			claimCodeResponse.OwnerHid = _ctx.LongValue("ClaimCode.ownerHid");
			claimCodeResponse.ExpireTime = _ctx.StringValue("ClaimCode.expireTime");
			claimCodeResponse.SuitableCrow = _ctx.IntegerValue("ClaimCode.suitableCrow");
			claimCodeResponse.Niche = _ctx.IntegerValue("ClaimCode.niche");
			claimCodeResponse.Id = _ctx.IntegerValue("ClaimCode.id");
        
			return claimCodeResponse;
        }
    }
}
