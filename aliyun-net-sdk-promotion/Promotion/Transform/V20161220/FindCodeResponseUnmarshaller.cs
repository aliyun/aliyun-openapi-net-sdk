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
    public class FindCodeResponseUnmarshaller
    {
        public static FindCodeResponse Unmarshall(UnmarshallerContext _ctx)
        {
			FindCodeResponse findCodeResponse = new FindCodeResponse();

			findCodeResponse.HttpResponse = _ctx.HttpResponse;
			findCodeResponse.Msg = _ctx.StringValue("FindCode.msg");
			findCodeResponse.Code = _ctx.StringValue("FindCode.code");
			findCodeResponse.RestrictSingleUser = _ctx.IntegerValue("FindCode.restrictSingleUser");
			findCodeResponse.EffectiveTime = _ctx.StringValue("FindCode.effectiveTime");
			findCodeResponse.PromotionCode = _ctx.StringValue("FindCode.promotionCode");
			findCodeResponse.OwnerId = _ctx.LongValue("FindCode.ownerId");
			findCodeResponse.RestrictAllUser = _ctx.IntegerValue("FindCode.restrictAllUser");
			findCodeResponse.ActivityCode = _ctx.StringValue("FindCode.activityCode");
			findCodeResponse.OwnerHid = _ctx.LongValue("FindCode.ownerHid");
			findCodeResponse.ExpireTime = _ctx.StringValue("FindCode.expireTime");
			findCodeResponse.SuitableCrow = _ctx.IntegerValue("FindCode.suitableCrow");
			findCodeResponse.Niche = _ctx.IntegerValue("FindCode.niche");
			findCodeResponse.Id = _ctx.IntegerValue("FindCode.id");
        
			return findCodeResponse;
        }
    }
}
