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
    /// TimeOffRequestBulkEvaluateTemplateItem
    /// </summary>
    [DataContract]
    public partial class TimeOffRequestBulkEvaluateTemplateItem :  IEquatable<TimeOffRequestBulkEvaluateTemplateItem>
    {
        /// <summary>
        /// The status of the time-off request
        /// </summary>
        /// <value>The status of the time-off request</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum StatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Pending for "PENDING"
            /// </summary>
            [EnumMember(Value = "PENDING")]
            Pending,
            
            /// <summary>
            /// Enum Approved for "APPROVED"
            /// </summary>
            [EnumMember(Value = "APPROVED")]
            Approved,
            
            /// <summary>
            /// Enum Denied for "DENIED"
            /// </summary>
            [EnumMember(Value = "DENIED")]
            Denied,
            
            /// <summary>
            /// Enum Canceled for "CANCELED"
            /// </summary>
            [EnumMember(Value = "CANCELED")]
            Canceled
        }
        /// <summary>
        /// The substatus of the time-off request
        /// </summary>
        /// <value>The substatus of the time-off request</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum SubstatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Advancetimeelapsed for "AdvanceTimeElapsed"
            /// </summary>
            [EnumMember(Value = "AdvanceTimeElapsed")]
            Advancetimeelapsed,
            
            /// <summary>
            /// Enum Autoapproved for "AutoApproved"
            /// </summary>
            [EnumMember(Value = "AutoApproved")]
            Autoapproved,
            
            /// <summary>
            /// Enum Blockeddate for "BlockedDate"
            /// </summary>
            [EnumMember(Value = "BlockedDate")]
            Blockeddate,
            
            /// <summary>
            /// Enum Insufficientbalance for "InsufficientBalance"
            /// </summary>
            [EnumMember(Value = "InsufficientBalance")]
            Insufficientbalance,
            
            /// <summary>
            /// Enum Invaliddailyduration for "InvalidDailyDuration"
            /// </summary>
            [EnumMember(Value = "InvalidDailyDuration")]
            Invaliddailyduration,
            
            /// <summary>
            /// Enum Manualapproval for "ManualApproval"
            /// </summary>
            [EnumMember(Value = "ManualApproval")]
            Manualapproval,
            
            /// <summary>
            /// Enum Outsideshift for "OutsideShift"
            /// </summary>
            [EnumMember(Value = "OutsideShift")]
            Outsideshift,
            
            /// <summary>
            /// Enum Overlapsrestrictedactivitycode for "OverlapsRestrictedActivityCode"
            /// </summary>
            [EnumMember(Value = "OverlapsRestrictedActivityCode")]
            Overlapsrestrictedactivitycode,
            
            /// <summary>
            /// Enum Removedfromwaitlist for "RemovedFromWaitlist"
            /// </summary>
            [EnumMember(Value = "RemovedFromWaitlist")]
            Removedfromwaitlist,
            
            /// <summary>
            /// Enum Reviewdate for "ReviewDate"
            /// </summary>
            [EnumMember(Value = "ReviewDate")]
            Reviewdate,
            
            /// <summary>
            /// Enum Waitlisted for "Waitlisted"
            /// </summary>
            [EnumMember(Value = "Waitlisted")]
            Waitlisted
        }
        /// <summary>
        /// The processing status of the time-off request
        /// </summary>
        /// <value>The processing status of the time-off request</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ProcessingStatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Complete for "Complete"
            /// </summary>
            [EnumMember(Value = "Complete")]
            Complete,
            
            /// <summary>
            /// Enum Failed for "Failed"
            /// </summary>
            [EnumMember(Value = "Failed")]
            Failed,
            
            /// <summary>
            /// Enum Notstarted for "NotStarted"
            /// </summary>
            [EnumMember(Value = "NotStarted")]
            Notstarted,
            
            /// <summary>
            /// Enum Processing for "Processing"
            /// </summary>
            [EnumMember(Value = "Processing")]
            Processing
        }
        /// <summary>
        /// The status of the time-off request
        /// </summary>
        /// <value>The status of the time-off request</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }
        /// <summary>
        /// The substatus of the time-off request
        /// </summary>
        /// <value>The substatus of the time-off request</value>
        [DataMember(Name="substatus", EmitDefaultValue=false)]
        public SubstatusEnum? Substatus { get; set; }
        /// <summary>
        /// The processing status of the time-off request
        /// </summary>
        /// <value>The processing status of the time-off request</value>
        [DataMember(Name="processingStatus", EmitDefaultValue=false)]
        public ProcessingStatusEnum? ProcessingStatus { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeOffRequestBulkEvaluateTemplateItem" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TimeOffRequestBulkEvaluateTemplateItem() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeOffRequestBulkEvaluateTemplateItem" /> class.
        /// </summary>
        /// <param name="Id">The ID of the time-off request (required).</param>
        /// <param name="User">The user associated with this time-off request (required).</param>
        /// <param name="Status">The status of the time-off request (required).</param>
        /// <param name="Substatus">The substatus of the time-off request.</param>
        /// <param name="ProcessingStatus">The processing status of the time-off request (required).</param>
        /// <param name="Metadata">The version metadata of the time-off request (required).</param>
        public TimeOffRequestBulkEvaluateTemplateItem(string Id = null, UserReference User = null, StatusEnum? Status = null, SubstatusEnum? Substatus = null, ProcessingStatusEnum? ProcessingStatus = null, WfmVersionedEntityMetadata Metadata = null)
        {
            this.Id = Id;
            this.User = User;
            this.Status = Status;
            this.Substatus = Substatus;
            this.ProcessingStatus = ProcessingStatus;
            this.Metadata = Metadata;
            
        }
        


        /// <summary>
        /// The ID of the time-off request
        /// </summary>
        /// <value>The ID of the time-off request</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// The user associated with this time-off request
        /// </summary>
        /// <value>The user associated with this time-off request</value>
        [DataMember(Name="user", EmitDefaultValue=false)]
        public UserReference User { get; set; }









        /// <summary>
        /// The version metadata of the time-off request
        /// </summary>
        /// <value>The version metadata of the time-off request</value>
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
            sb.Append("class TimeOffRequestBulkEvaluateTemplateItem {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  User: ").Append(User).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Substatus: ").Append(Substatus).Append("\n");
            sb.Append("  ProcessingStatus: ").Append(ProcessingStatus).Append("\n");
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
            return this.Equals(obj as TimeOffRequestBulkEvaluateTemplateItem);
        }

        /// <summary>
        /// Returns true if TimeOffRequestBulkEvaluateTemplateItem instances are equal
        /// </summary>
        /// <param name="other">Instance of TimeOffRequestBulkEvaluateTemplateItem to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(TimeOffRequestBulkEvaluateTemplateItem other)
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
                    this.User == other.User ||
                    this.User != null &&
                    this.User.Equals(other.User)
                ) &&
                (
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
                ) &&
                (
                    this.Substatus == other.Substatus ||
                    this.Substatus != null &&
                    this.Substatus.Equals(other.Substatus)
                ) &&
                (
                    this.ProcessingStatus == other.ProcessingStatus ||
                    this.ProcessingStatus != null &&
                    this.ProcessingStatus.Equals(other.ProcessingStatus)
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

                if (this.User != null)
                    hash = hash * 59 + this.User.GetHashCode();

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                if (this.Substatus != null)
                    hash = hash * 59 + this.Substatus.GetHashCode();

                if (this.ProcessingStatus != null)
                    hash = hash * 59 + this.ProcessingStatus.GetHashCode();

                if (this.Metadata != null)
                    hash = hash * 59 + this.Metadata.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
