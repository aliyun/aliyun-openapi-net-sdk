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

namespace Aliyun.Acs.Promotion.Model.V20161220
{
	public class GetPromotionClickDetailResponse : AcsResponse
	{

		private string msg;

		private string clickUrl;

		private int? clickKey;

		private string code;

		private string eventName;

		private string niche;

		private string mediaType;

		private string media;

		private int? id;

		private int? clickType;

		public string Msg
		{
			get
			{
				return msg;
			}
			set	
			{
				msg = value;
			}
		}

		public string ClickUrl
		{
			get
			{
				return clickUrl;
			}
			set	
			{
				clickUrl = value;
			}
		}

		public int? ClickKey
		{
			get
			{
				return clickKey;
			}
			set	
			{
				clickKey = value;
			}
		}

		public string Code
		{
			get
			{
				return code;
			}
			set	
			{
				code = value;
			}
		}

		public string EventName
		{
			get
			{
				return eventName;
			}
			set	
			{
				eventName = value;
			}
		}

		public string Niche
		{
			get
			{
				return niche;
			}
			set	
			{
				niche = value;
			}
		}

		public string MediaType
		{
			get
			{
				return mediaType;
			}
			set	
			{
				mediaType = value;
			}
		}

		public string Media
		{
			get
			{
				return media;
			}
			set	
			{
				media = value;
			}
		}

		public int? Id
		{
			get
			{
				return id;
			}
			set	
			{
				id = value;
			}
		}

		public int? ClickType
		{
			get
			{
				return clickType;
			}
			set	
			{
				clickType = value;
			}
		}
	}
}
