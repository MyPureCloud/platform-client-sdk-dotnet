using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using PureCloudPlatform.Client.V2.Client;

namespace PureCloudPlatform.Client.V2.Model
{
    /// <summary>
    /// UpdateTimeOffPlanRequest
    /// </summary>
    [DataContract]
    public partial class UpdateTimeOffPlanRequest :  IEquatable<UpdateTimeOffPlanRequest>
    {
        /// <summary>
        /// Deprecated. Auto approval rule for the time off plan.
        /// </summary>
        /// <value>Deprecated. Auto approval rule for the time off plan.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum AutoApprovalRuleEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Never for "Never"
            /// </summary>
            [EnumMember(Value = "Never")]
            Never,
            
            /// <summary>
            /// Enum Always for "Always"
            /// </summary>
            [EnumMember(Value = "Always")]
            Always,
            
            /// <summary>
            /// Enum Checklimits for "CheckLimits"
            /// </summary>
            [EnumMember(Value = "CheckLimits")]
            Checklimits,
            
            /// <summary>
            /// Enum Checkactivitycodes for "CheckActivityCodes"
            /// </summary>
            [EnumMember(Value = "CheckActivityCodes")]
            Checkactivitycodes,
            
            /// <summary>
            /// Enum Checklimitsandactivitycodes for "CheckLimitsAndActivityCodes"
            /// </summary>
            [EnumMember(Value = "CheckLimitsAndActivityCodes")]
            Checklimitsandactivitycodes
        }
        /// <summary>
        /// Deprecated. Auto approval rule for the time off plan.
        /// </summary>
        /// <value>Deprecated. Auto approval rule for the time off plan.</value>
        [DataMember(Name="autoApprovalRule", EmitDefaultValue=false)]
        public AutoApprovalRuleEnum? AutoApprovalRule { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTimeOffPlanRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UpdateTimeOffPlanRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTimeOffPlanRequest" /> class.
        /// </summary>
        /// <param name="Name">Deprecated. The name of this time off plan..</param>
        /// <param name="ActivityCodeIds">Deprecated. The set of activity code IDs to associate with this time off plan..</param>
        /// <param name="TimeOffLimitIds">Deprecated. The set of time off limit IDs to associate with this time off plan..</param>
        /// <param name="AutoApprovalRule">Deprecated. Auto approval rule for the time off plan..</param>
        /// <param name="DaysBeforeStartToExpireFromWaitlist">Deprecated. The number of days before the time off request start date for when the request will be expired from the waitlist..</param>
        /// <param name="HrisTimeOffType">Deprecated Time off type, if this time off plan is associated with the integration..</param>
        /// <param name="Active">Deprecated. Whether this time off plan should be used by agents..</param>
        /// <param name="Metadata">Deprecated. Version metadata for the time off plan (required).</param>
        public UpdateTimeOffPlanRequest(string Name = null, SetWrapperString ActivityCodeIds = null, SetWrapperString TimeOffLimitIds = null, AutoApprovalRuleEnum? AutoApprovalRule = null, int? DaysBeforeStartToExpireFromWaitlist = null, ValueWrapperHrisTimeOffType HrisTimeOffType = null, bool? Active = null, WfmVersionedEntityMetadata Metadata = null)
        {
            this.Name = Name;
            this.ActivityCodeIds = ActivityCodeIds;
            this.TimeOffLimitIds = TimeOffLimitIds;
            this.AutoApprovalRule = AutoApprovalRule;
            this.DaysBeforeStartToExpireFromWaitlist = DaysBeforeStartToExpireFromWaitlist;
            this.HrisTimeOffType = HrisTimeOffType;
            this.Active = Active;
            this.Metadata = Metadata;
            
        }
        


        /// <summary>
        /// Deprecated. The name of this time off plan.
        /// </summary>
        /// <value>Deprecated. The name of this time off plan.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// Deprecated. The set of activity code IDs to associate with this time off plan.
        /// </summary>
        /// <value>Deprecated. The set of activity code IDs to associate with this time off plan.</value>
        [DataMember(Name="activityCodeIds", EmitDefaultValue=false)]
        public SetWrapperString ActivityCodeIds { get; set; }



        /// <summary>
        /// Deprecated. The set of time off limit IDs to associate with this time off plan.
        /// </summary>
        /// <value>Deprecated. The set of time off limit IDs to associate with this time off plan.</value>
        [DataMember(Name="timeOffLimitIds", EmitDefaultValue=false)]
        public SetWrapperString TimeOffLimitIds { get; set; }





        /// <summary>
        /// Deprecated. The number of days before the time off request start date for when the request will be expired from the waitlist.
        /// </summary>
        /// <value>Deprecated. The number of days before the time off request start date for when the request will be expired from the waitlist.</value>
        [DataMember(Name="daysBeforeStartToExpireFromWaitlist", EmitDefaultValue=false)]
        public int? DaysBeforeStartToExpireFromWaitlist { get; set; }



        /// <summary>
        /// Deprecated Time off type, if this time off plan is associated with the integration.
        /// </summary>
        /// <value>Deprecated Time off type, if this time off plan is associated with the integration.</value>
        [DataMember(Name="hrisTimeOffType", EmitDefaultValue=false)]
        public ValueWrapperHrisTimeOffType HrisTimeOffType { get; set; }



        /// <summary>
        /// Deprecated. Whether this time off plan should be used by agents.
        /// </summary>
        /// <value>Deprecated. Whether this time off plan should be used by agents.</value>
        [DataMember(Name="active", EmitDefaultValue=false)]
        public bool? Active { get; set; }



        /// <summary>
        /// Deprecated. Version metadata for the time off plan
        /// </summary>
        /// <value>Deprecated. Version metadata for the time off plan</value>
        [DataMember(Name="metadata", EmitDefaultValue=false)]
        public WfmVersionedEntityMetadata Metadata { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateTimeOffPlanRequest {\n");

            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ActivityCodeIds: ").Append(ActivityCodeIds).Append("\n");
            sb.Append("  TimeOffLimitIds: ").Append(TimeOffLimitIds).Append("\n");
            sb.Append("  AutoApprovalRule: ").Append(AutoApprovalRule).Append("\n");
            sb.Append("  DaysBeforeStartToExpireFromWaitlist: ").Append(DaysBeforeStartToExpireFromWaitlist).Append("\n");
            sb.Append("  HrisTimeOffType: ").Append(HrisTimeOffType).Append("\n");
            sb.Append("  Active: ").Append(Active).Append("\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }
  
        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings
            {
                MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
                Formatting = Formatting.Indented
            });
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="obj">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object obj)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            return this.Equals(obj as UpdateTimeOffPlanRequest);
        }

        /// <summary>
        /// Returns true if UpdateTimeOffPlanRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of UpdateTimeOffPlanRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UpdateTimeOffPlanRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.ActivityCodeIds == other.ActivityCodeIds ||
                    this.ActivityCodeIds != null &&
                    this.ActivityCodeIds.Equals(other.ActivityCodeIds)
                ) &&
                (
                    this.TimeOffLimitIds == other.TimeOffLimitIds ||
                    this.TimeOffLimitIds != null &&
                    this.TimeOffLimitIds.Equals(other.TimeOffLimitIds)
                ) &&
                (
                    this.AutoApprovalRule == other.AutoApprovalRule ||
                    this.AutoApprovalRule != null &&
                    this.AutoApprovalRule.Equals(other.AutoApprovalRule)
                ) &&
                (
                    this.DaysBeforeStartToExpireFromWaitlist == other.DaysBeforeStartToExpireFromWaitlist ||
                    this.DaysBeforeStartToExpireFromWaitlist != null &&
                    this.DaysBeforeStartToExpireFromWaitlist.Equals(other.DaysBeforeStartToExpireFromWaitlist)
                ) &&
                (
                    this.HrisTimeOffType == other.HrisTimeOffType ||
                    this.HrisTimeOffType != null &&
                    this.HrisTimeOffType.Equals(other.HrisTimeOffType)
                ) &&
                (
                    this.Active == other.Active ||
                    this.Active != null &&
                    this.Active.Equals(other.Active)
                ) &&
                (
                    this.Metadata == other.Metadata ||
                    this.Metadata != null &&
                    this.Metadata.Equals(other.Metadata)
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            // credit: http://stackoverflow.com/a/263416/677735
            unchecked // Overflow is fine, just wrap
            {
                int hash = 41;
                // Suitable nullity checks etc, of course :)
                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.ActivityCodeIds != null)
                    hash = hash * 59 + this.ActivityCodeIds.GetHashCode();

                if (this.TimeOffLimitIds != null)
                    hash = hash * 59 + this.TimeOffLimitIds.GetHashCode();

                if (this.AutoApprovalRule != null)
                    hash = hash * 59 + this.AutoApprovalRule.GetHashCode();

                if (this.DaysBeforeStartToExpireFromWaitlist != null)
                    hash = hash * 59 + this.DaysBeforeStartToExpireFromWaitlist.GetHashCode();

                if (this.HrisTimeOffType != null)
                    hash = hash * 59 + this.HrisTimeOffType.GetHashCode();

                if (this.Active != null)
                    hash = hash * 59 + this.Active.GetHashCode();

                if (this.Metadata != null)
                    hash = hash * 59 + this.Metadata.GetHashCode();

                return hash;
            }
        }
    }

}
