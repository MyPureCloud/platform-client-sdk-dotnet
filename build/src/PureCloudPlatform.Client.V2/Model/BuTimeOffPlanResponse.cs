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
    /// BuTimeOffPlanResponse
    /// </summary>
    [DataContract]
    public partial class BuTimeOffPlanResponse :  IEquatable<BuTimeOffPlanResponse>
    {
        /// <summary>
        /// Auto approval rule for this time-off plan
        /// </summary>
        /// <value>Auto approval rule for this time-off plan</value>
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
        /// Auto approval rule for this time-off plan
        /// </summary>
        /// <value>Auto approval rule for this time-off plan</value>
        [DataMember(Name="autoApprovalRule", EmitDefaultValue=false)]
        public AutoApprovalRuleEnum? AutoApprovalRule { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuTimeOffPlanResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BuTimeOffPlanResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BuTimeOffPlanResponse" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object. (required).</param>
        /// <param name="Name">The name of this time-off plan (required).</param>
        /// <param name="ActivityCodeIds">The IDs of activity codes associated with this time-off plan (required).</param>
        /// <param name="TimeOffLimits">The IDs of time-off limits associated with this time-off plan.</param>
        /// <param name="AutoApprovalRule">Auto approval rule for this time-off plan (required).</param>
        /// <param name="DaysBeforeStartToExpireFromWaitlist">The number of days before the time-off request start date for when the request will be expired from the waitlist (required).</param>
        /// <param name="AutoPublishApprovedTimeOffRequests">Whether newly approved time-off requests with activity codes associated with this time-off plan should be automatically published to the schedule.</param>
        /// <param name="RestrictedActivityCodes">The IDs of non time-off activity codes to check for conflicts in case the auto approval rule specifies checking activity codes. If these activity codes are present in schedule and overlap with the time-off request duration, the request will not be auto approved.</param>
        /// <param name="OverrideDates">A list of override dates to check for conflicts with time-off request dates. If a conflict is found, the request will not be auto-approved.</param>
        /// <param name="HrisTimeOffType">Time-off type, if this time-off plan is associated with the integration.</param>
        /// <param name="Enabled">Whether this time-off plan is currently being used by agents (required).</param>
        /// <param name="CountAgainstTimeOffLimits">Whether this time-off plan counts against time-off limits (required).</param>
        /// <param name="BusinessUnitAssociation">Business unit association, if the time-off plan belongs to a business unit. managementUnitAssociation must not be set if this is populated.</param>
        /// <param name="ManagementUnitAssociation">Management Unit association, if the time-off plan belongs to a management unit. businessUnitAssociation must not be set if this is populated.</param>
        /// <param name="Metadata">Version metadata for the time-off plan (required).</param>
        public BuTimeOffPlanResponse(string Id = null, string Name = null, List<string> ActivityCodeIds = null, List<BuTimeOffLimitReference> TimeOffLimits = null, AutoApprovalRuleEnum? AutoApprovalRule = null, int? DaysBeforeStartToExpireFromWaitlist = null, bool? AutoPublishApprovedTimeOffRequests = null, ActivityCodesReference RestrictedActivityCodes = null, List<OverrideDate> OverrideDates = null, HrisTimeOffType HrisTimeOffType = null, bool? Enabled = null, bool? CountAgainstTimeOffLimits = null, TimeOffPlanBusinessUnitAssociation BusinessUnitAssociation = null, TimeOffPlanManagementUnitAssociation ManagementUnitAssociation = null, WfmVersionedEntityMetadata Metadata = null)
        {
            this.Id = Id;
            this.Name = Name;
            this.ActivityCodeIds = ActivityCodeIds;
            this.TimeOffLimits = TimeOffLimits;
            this.AutoApprovalRule = AutoApprovalRule;
            this.DaysBeforeStartToExpireFromWaitlist = DaysBeforeStartToExpireFromWaitlist;
            this.AutoPublishApprovedTimeOffRequests = AutoPublishApprovedTimeOffRequests;
            this.RestrictedActivityCodes = RestrictedActivityCodes;
            this.OverrideDates = OverrideDates;
            this.HrisTimeOffType = HrisTimeOffType;
            this.Enabled = Enabled;
            this.CountAgainstTimeOffLimits = CountAgainstTimeOffLimits;
            this.BusinessUnitAssociation = BusinessUnitAssociation;
            this.ManagementUnitAssociation = ManagementUnitAssociation;
            this.Metadata = Metadata;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The name of this time-off plan
        /// </summary>
        /// <value>The name of this time-off plan</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The IDs of activity codes associated with this time-off plan
        /// </summary>
        /// <value>The IDs of activity codes associated with this time-off plan</value>
        [DataMember(Name="activityCodeIds", EmitDefaultValue=false)]
        public List<string> ActivityCodeIds { get; set; }



        /// <summary>
        /// The IDs of time-off limits associated with this time-off plan
        /// </summary>
        /// <value>The IDs of time-off limits associated with this time-off plan</value>
        [DataMember(Name="timeOffLimits", EmitDefaultValue=false)]
        public List<BuTimeOffLimitReference> TimeOffLimits { get; set; }





        /// <summary>
        /// The number of days before the time-off request start date for when the request will be expired from the waitlist
        /// </summary>
        /// <value>The number of days before the time-off request start date for when the request will be expired from the waitlist</value>
        [DataMember(Name="daysBeforeStartToExpireFromWaitlist", EmitDefaultValue=false)]
        public int? DaysBeforeStartToExpireFromWaitlist { get; set; }



        /// <summary>
        /// Whether newly approved time-off requests with activity codes associated with this time-off plan should be automatically published to the schedule
        /// </summary>
        /// <value>Whether newly approved time-off requests with activity codes associated with this time-off plan should be automatically published to the schedule</value>
        [DataMember(Name="autoPublishApprovedTimeOffRequests", EmitDefaultValue=false)]
        public bool? AutoPublishApprovedTimeOffRequests { get; set; }



        /// <summary>
        /// The IDs of non time-off activity codes to check for conflicts in case the auto approval rule specifies checking activity codes. If these activity codes are present in schedule and overlap with the time-off request duration, the request will not be auto approved
        /// </summary>
        /// <value>The IDs of non time-off activity codes to check for conflicts in case the auto approval rule specifies checking activity codes. If these activity codes are present in schedule and overlap with the time-off request duration, the request will not be auto approved</value>
        [DataMember(Name="restrictedActivityCodes", EmitDefaultValue=false)]
        public ActivityCodesReference RestrictedActivityCodes { get; set; }



        /// <summary>
        /// A list of override dates to check for conflicts with time-off request dates. If a conflict is found, the request will not be auto-approved
        /// </summary>
        /// <value>A list of override dates to check for conflicts with time-off request dates. If a conflict is found, the request will not be auto-approved</value>
        [DataMember(Name="overrideDates", EmitDefaultValue=false)]
        public List<OverrideDate> OverrideDates { get; set; }



        /// <summary>
        /// Time-off type, if this time-off plan is associated with the integration
        /// </summary>
        /// <value>Time-off type, if this time-off plan is associated with the integration</value>
        [DataMember(Name="hrisTimeOffType", EmitDefaultValue=false)]
        public HrisTimeOffType HrisTimeOffType { get; set; }



        /// <summary>
        /// Whether this time-off plan is currently being used by agents
        /// </summary>
        /// <value>Whether this time-off plan is currently being used by agents</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// Whether this time-off plan counts against time-off limits
        /// </summary>
        /// <value>Whether this time-off plan counts against time-off limits</value>
        [DataMember(Name="countAgainstTimeOffLimits", EmitDefaultValue=false)]
        public bool? CountAgainstTimeOffLimits { get; set; }



        /// <summary>
        /// Business unit association, if the time-off plan belongs to a business unit. managementUnitAssociation must not be set if this is populated
        /// </summary>
        /// <value>Business unit association, if the time-off plan belongs to a business unit. managementUnitAssociation must not be set if this is populated</value>
        [DataMember(Name="businessUnitAssociation", EmitDefaultValue=false)]
        public TimeOffPlanBusinessUnitAssociation BusinessUnitAssociation { get; set; }



        /// <summary>
        /// Management Unit association, if the time-off plan belongs to a management unit. businessUnitAssociation must not be set if this is populated
        /// </summary>
        /// <value>Management Unit association, if the time-off plan belongs to a management unit. businessUnitAssociation must not be set if this is populated</value>
        [DataMember(Name="managementUnitAssociation", EmitDefaultValue=false)]
        public TimeOffPlanManagementUnitAssociation ManagementUnitAssociation { get; set; }



        /// <summary>
        /// Version metadata for the time-off plan
        /// </summary>
        /// <value>Version metadata for the time-off plan</value>
        [DataMember(Name="metadata", EmitDefaultValue=false)]
        public WfmVersionedEntityMetadata Metadata { get; set; }



        /// <summary>
        /// The URI for this object
        /// </summary>
        /// <value>The URI for this object</value>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BuTimeOffPlanResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ActivityCodeIds: ").Append(ActivityCodeIds).Append("\n");
            sb.Append("  TimeOffLimits: ").Append(TimeOffLimits).Append("\n");
            sb.Append("  AutoApprovalRule: ").Append(AutoApprovalRule).Append("\n");
            sb.Append("  DaysBeforeStartToExpireFromWaitlist: ").Append(DaysBeforeStartToExpireFromWaitlist).Append("\n");
            sb.Append("  AutoPublishApprovedTimeOffRequests: ").Append(AutoPublishApprovedTimeOffRequests).Append("\n");
            sb.Append("  RestrictedActivityCodes: ").Append(RestrictedActivityCodes).Append("\n");
            sb.Append("  OverrideDates: ").Append(OverrideDates).Append("\n");
            sb.Append("  HrisTimeOffType: ").Append(HrisTimeOffType).Append("\n");
            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  CountAgainstTimeOffLimits: ").Append(CountAgainstTimeOffLimits).Append("\n");
            sb.Append("  BusinessUnitAssociation: ").Append(BusinessUnitAssociation).Append("\n");
            sb.Append("  ManagementUnitAssociation: ").Append(ManagementUnitAssociation).Append("\n");
            sb.Append("  Metadata: ").Append(Metadata).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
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
            return this.Equals(obj as BuTimeOffPlanResponse);
        }

        /// <summary>
        /// Returns true if BuTimeOffPlanResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of BuTimeOffPlanResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BuTimeOffPlanResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.ActivityCodeIds == other.ActivityCodeIds ||
                    this.ActivityCodeIds != null &&
                    this.ActivityCodeIds.SequenceEqual(other.ActivityCodeIds)
                ) &&
                (
                    this.TimeOffLimits == other.TimeOffLimits ||
                    this.TimeOffLimits != null &&
                    this.TimeOffLimits.SequenceEqual(other.TimeOffLimits)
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
                    this.AutoPublishApprovedTimeOffRequests == other.AutoPublishApprovedTimeOffRequests ||
                    this.AutoPublishApprovedTimeOffRequests != null &&
                    this.AutoPublishApprovedTimeOffRequests.Equals(other.AutoPublishApprovedTimeOffRequests)
                ) &&
                (
                    this.RestrictedActivityCodes == other.RestrictedActivityCodes ||
                    this.RestrictedActivityCodes != null &&
                    this.RestrictedActivityCodes.Equals(other.RestrictedActivityCodes)
                ) &&
                (
                    this.OverrideDates == other.OverrideDates ||
                    this.OverrideDates != null &&
                    this.OverrideDates.SequenceEqual(other.OverrideDates)
                ) &&
                (
                    this.HrisTimeOffType == other.HrisTimeOffType ||
                    this.HrisTimeOffType != null &&
                    this.HrisTimeOffType.Equals(other.HrisTimeOffType)
                ) &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
                ) &&
                (
                    this.CountAgainstTimeOffLimits == other.CountAgainstTimeOffLimits ||
                    this.CountAgainstTimeOffLimits != null &&
                    this.CountAgainstTimeOffLimits.Equals(other.CountAgainstTimeOffLimits)
                ) &&
                (
                    this.BusinessUnitAssociation == other.BusinessUnitAssociation ||
                    this.BusinessUnitAssociation != null &&
                    this.BusinessUnitAssociation.Equals(other.BusinessUnitAssociation)
                ) &&
                (
                    this.ManagementUnitAssociation == other.ManagementUnitAssociation ||
                    this.ManagementUnitAssociation != null &&
                    this.ManagementUnitAssociation.Equals(other.ManagementUnitAssociation)
                ) &&
                (
                    this.Metadata == other.Metadata ||
                    this.Metadata != null &&
                    this.Metadata.Equals(other.Metadata)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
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
                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.ActivityCodeIds != null)
                    hash = hash * 59 + this.ActivityCodeIds.GetHashCode();

                if (this.TimeOffLimits != null)
                    hash = hash * 59 + this.TimeOffLimits.GetHashCode();

                if (this.AutoApprovalRule != null)
                    hash = hash * 59 + this.AutoApprovalRule.GetHashCode();

                if (this.DaysBeforeStartToExpireFromWaitlist != null)
                    hash = hash * 59 + this.DaysBeforeStartToExpireFromWaitlist.GetHashCode();

                if (this.AutoPublishApprovedTimeOffRequests != null)
                    hash = hash * 59 + this.AutoPublishApprovedTimeOffRequests.GetHashCode();

                if (this.RestrictedActivityCodes != null)
                    hash = hash * 59 + this.RestrictedActivityCodes.GetHashCode();

                if (this.OverrideDates != null)
                    hash = hash * 59 + this.OverrideDates.GetHashCode();

                if (this.HrisTimeOffType != null)
                    hash = hash * 59 + this.HrisTimeOffType.GetHashCode();

                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                if (this.CountAgainstTimeOffLimits != null)
                    hash = hash * 59 + this.CountAgainstTimeOffLimits.GetHashCode();

                if (this.BusinessUnitAssociation != null)
                    hash = hash * 59 + this.BusinessUnitAssociation.GetHashCode();

                if (this.ManagementUnitAssociation != null)
                    hash = hash * 59 + this.ManagementUnitAssociation.GetHashCode();

                if (this.Metadata != null)
                    hash = hash * 59 + this.Metadata.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
