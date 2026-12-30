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

namespace Aliyun.Acs.quotas.Model.V20200510
{
	public class GetQuotaApplicationProgressInfoResponse : AcsResponse
	{

		private string requestId;

		private int? httpStatusCode;

		private string errorMsg;

		private string dynamicCode;

		private string dynamicMessage;

		private string errorCode;

		private bool? success;

		private GetQuotaApplicationProgressInfo_Module module;

		public string RequestId
		{
			get
			{
				return requestId;
			}
			set	
			{
				requestId = value;
			}
		}

		public int? HttpStatusCode
		{
			get
			{
				return httpStatusCode;
			}
			set	
			{
				httpStatusCode = value;
			}
		}

		public string ErrorMsg
		{
			get
			{
				return errorMsg;
			}
			set	
			{
				errorMsg = value;
			}
		}

		public string DynamicCode
		{
			get
			{
				return dynamicCode;
			}
			set	
			{
				dynamicCode = value;
			}
		}

		public string DynamicMessage
		{
			get
			{
				return dynamicMessage;
			}
			set	
			{
				dynamicMessage = value;
			}
		}

		public string ErrorCode
		{
			get
			{
				return errorCode;
			}
			set	
			{
				errorCode = value;
			}
		}

		public bool? Success
		{
			get
			{
				return success;
			}
			set	
			{
				success = value;
			}
		}

		public GetQuotaApplicationProgressInfo_Module Module
		{
			get
			{
				return module;
			}
			set	
			{
				module = value;
			}
		}

		public class GetQuotaApplicationProgressInfo_Module
		{

			private string status;

			private int? percent;

			private string applicationId;

			private GetQuotaApplicationProgressInfo_EstimatedApprovalDuration estimatedApprovalDuration;

			private GetQuotaApplicationProgressInfo_ReminderInfo reminderInfo;

			public string Status
			{
				get
				{
					return status;
				}
				set	
				{
					status = value;
				}
			}

			public int? Percent
			{
				get
				{
					return percent;
				}
				set	
				{
					percent = value;
				}
			}

			public string ApplicationId
			{
				get
				{
					return applicationId;
				}
				set	
				{
					applicationId = value;
				}
			}

			public GetQuotaApplicationProgressInfo_EstimatedApprovalDuration EstimatedApprovalDuration
			{
				get
				{
					return estimatedApprovalDuration;
				}
				set	
				{
					estimatedApprovalDuration = value;
				}
			}

			public GetQuotaApplicationProgressInfo_ReminderInfo ReminderInfo
			{
				get
				{
					return reminderInfo;
				}
				set	
				{
					reminderInfo = value;
				}
			}

			public class GetQuotaApplicationProgressInfo_EstimatedApprovalDuration
			{

				private int? duration;

				private string unit;

				public int? Duration
				{
					get
					{
						return duration;
					}
					set	
					{
						duration = value;
					}
				}

				public string Unit
				{
					get
					{
						return unit;
					}
					set	
					{
						unit = value;
					}
				}
			}

			public class GetQuotaApplicationProgressInfo_ReminderInfo
			{

				private string nextRemindTime;

				private bool? canRemind;

				private string reason;

				public string NextRemindTime
				{
					get
					{
						return nextRemindTime;
					}
					set	
					{
						nextRemindTime = value;
					}
				}

				public bool? CanRemind
				{
					get
					{
						return canRemind;
					}
					set	
					{
						canRemind = value;
					}
				}

				public string Reason
				{
					get
					{
						return reason;
					}
					set	
					{
						reason = value;
					}
				}
			}
		}
	}
}
