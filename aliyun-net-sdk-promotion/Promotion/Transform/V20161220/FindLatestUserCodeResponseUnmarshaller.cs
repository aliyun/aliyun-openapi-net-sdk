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
    public class FindLatestUserCodeResponseUnmarshaller
    {
        public static FindLatestUserCodeResponse Unmarshall(UnmarshallerContext _ctx)
        {
			FindLatestUserCodeResponse findLatestUserCodeResponse = new FindLatestUserCodeResponse();

			findLatestUserCodeResponse.HttpResponse = _ctx.HttpResponse;
			findLatestUserCodeResponse.Msg = _ctx.StringValue("FindLatestUserCode.msg");
			findLatestUserCodeResponse.Code = _ctx.StringValue("FindLatestUserCode.code");

			List<FindLatestUserCodeResponse.FindLatestUserCode_PromotionCode> findLatestUserCodeResponse_data = new List<FindLatestUserCodeResponse.FindLatestUserCode_PromotionCode>();
			for (int i = 0; i < _ctx.Length("FindLatestUserCode.Data.Length"); i++) {
				FindLatestUserCodeResponse.FindLatestUserCode_PromotionCode promotionCode = new FindLatestUserCodeResponse.FindLatestUserCode_PromotionCode();
				promotionCode.ActivityCode = _ctx.StringValue("FindLatestUserCode.Data["+ i +"].activityCode");
				promotionCode.RestrictAllUser = _ctx.IntegerValue("FindLatestUserCode.Data["+ i +"].restrictAllUser");
				promotionCode.OwnerHid = _ctx.LongValue("FindLatestUserCode.Data["+ i +"].ownerHid");
				promotionCode.ExpireTime = _ctx.StringValue("FindLatestUserCode.Data["+ i +"].expireTime");
				promotionCode.RestrictSingleUser = _ctx.IntegerValue("FindLatestUserCode.Data["+ i +"].restrictSingleUser");
				promotionCode.EffectiveTime = _ctx.StringValue("FindLatestUserCode.Data["+ i +"].effectiveTime");
				promotionCode.PromotionCode = _ctx.StringValue("FindLatestUserCode.Data["+ i +"].promotionCode");
				promotionCode.Niche = _ctx.IntegerValue("FindLatestUserCode.Data["+ i +"].niche");
				promotionCode.SuitableCrow = _ctx.IntegerValue("FindLatestUserCode.Data["+ i +"].suitableCrow");
				promotionCode.Id = _ctx.IntegerValue("FindLatestUserCode.Data["+ i +"].id");
				promotionCode.OwnerId = _ctx.LongValue("FindLatestUserCode.Data["+ i +"].ownerId");

				findLatestUserCodeResponse_data.Add(promotionCode);
			}
			findLatestUserCodeResponse.Data = findLatestUserCodeResponse_data;
        
			return findLatestUserCodeResponse;
        }
    }
}
