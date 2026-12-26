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
    public class CheckCodeResponseUnmarshaller
    {
        public static CheckCodeResponse Unmarshall(UnmarshallerContext _ctx)
        {
			CheckCodeResponse checkCodeResponse = new CheckCodeResponse();

			checkCodeResponse.HttpResponse = _ctx.HttpResponse;
			checkCodeResponse.Msg = _ctx.StringValue("CheckCode.msg");
			checkCodeResponse.Code = _ctx.StringValue("CheckCode.code");
			checkCodeResponse.RestrictSingleUser = _ctx.IntegerValue("CheckCode.restrictSingleUser");
			checkCodeResponse.EffectiveTime = _ctx.StringValue("CheckCode.effectiveTime");
			checkCodeResponse.PromotionCode = _ctx.StringValue("CheckCode.promotionCode");
			checkCodeResponse.OwnerId = _ctx.LongValue("CheckCode.ownerId");
			checkCodeResponse.RestrictAllUser = _ctx.IntegerValue("CheckCode.restrictAllUser");
			checkCodeResponse.ActivityCode = _ctx.StringValue("CheckCode.activityCode");
			checkCodeResponse.OwnerHid = _ctx.LongValue("CheckCode.ownerHid");
			checkCodeResponse.ExpireTime = _ctx.StringValue("CheckCode.expireTime");
			checkCodeResponse.SuitableCrow = _ctx.IntegerValue("CheckCode.suitableCrow");
			checkCodeResponse.Niche = _ctx.IntegerValue("CheckCode.niche");
			checkCodeResponse.Id = _ctx.IntegerValue("CheckCode.id");
        
			return checkCodeResponse;
        }
    }
}
