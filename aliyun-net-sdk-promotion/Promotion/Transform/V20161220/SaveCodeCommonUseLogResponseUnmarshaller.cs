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
    public class SaveCodeCommonUseLogResponseUnmarshaller
    {
        public static SaveCodeCommonUseLogResponse Unmarshall(UnmarshallerContext _ctx)
        {
			SaveCodeCommonUseLogResponse saveCodeCommonUseLogResponse = new SaveCodeCommonUseLogResponse();

			saveCodeCommonUseLogResponse.HttpResponse = _ctx.HttpResponse;
			saveCodeCommonUseLogResponse.Msg = _ctx.StringValue("SaveCodeCommonUseLog.msg");
			saveCodeCommonUseLogResponse.Code = _ctx.StringValue("SaveCodeCommonUseLog.code");
			saveCodeCommonUseLogResponse.Data = _ctx.BooleanValue("SaveCodeCommonUseLog.data");
        
			return saveCodeCommonUseLogResponse;
        }
    }
}
