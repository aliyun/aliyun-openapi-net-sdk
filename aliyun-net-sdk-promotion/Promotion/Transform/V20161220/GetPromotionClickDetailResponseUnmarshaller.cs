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
    public class GetPromotionClickDetailResponseUnmarshaller
    {
        public static GetPromotionClickDetailResponse Unmarshall(UnmarshallerContext _ctx)
        {
			GetPromotionClickDetailResponse getPromotionClickDetailResponse = new GetPromotionClickDetailResponse();

			getPromotionClickDetailResponse.HttpResponse = _ctx.HttpResponse;
			getPromotionClickDetailResponse.Msg = _ctx.StringValue("GetPromotionClickDetail.msg");
			getPromotionClickDetailResponse.ClickUrl = _ctx.StringValue("GetPromotionClickDetail.clickUrl");
			getPromotionClickDetailResponse.ClickKey = _ctx.IntegerValue("GetPromotionClickDetail.clickKey");
			getPromotionClickDetailResponse.Code = _ctx.StringValue("GetPromotionClickDetail.code");
			getPromotionClickDetailResponse.EventName = _ctx.StringValue("GetPromotionClickDetail.eventName");
			getPromotionClickDetailResponse.Niche = _ctx.StringValue("GetPromotionClickDetail.niche");
			getPromotionClickDetailResponse.MediaType = _ctx.StringValue("GetPromotionClickDetail.mediaType");
			getPromotionClickDetailResponse.Media = _ctx.StringValue("GetPromotionClickDetail.media");
			getPromotionClickDetailResponse.Id = _ctx.IntegerValue("GetPromotionClickDetail.id");
			getPromotionClickDetailResponse.ClickType = _ctx.IntegerValue("GetPromotionClickDetail.clickType");
        
			return getPromotionClickDetailResponse;
        }
    }
}
