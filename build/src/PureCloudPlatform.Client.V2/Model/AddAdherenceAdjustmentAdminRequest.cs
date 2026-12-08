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
    /// AddAdherenceAdjustmentAdminRequest
    /// </summary>
    [DataContract]
    public partial class AddAdherenceAdjustmentAdminRequest :  IEquatable<AddAdherenceAdjustmentAdminRequest>
    {
        /// <summary>
        /// The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending
        /// </summary>
        /// <value>The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending</value>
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
            /// Enum Approved for "Approved"
            /// </summary>
            [EnumMember(Value = "Approved")]
            Approved,
            
            /// <summary>
            /// Enum Denied for "Denied"
            /// </summary>
            [EnumMember(Value = "Denied")]
            Denied,
            
            /// <summary>
            /// Enum Pending for "Pending"
            /// </summary>
            [EnumMember(Value = "Pending")]
            Pending
        }
        /// <summary>
        /// The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending
        /// </summary>
        /// <value>The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddAdherenceAdjustmentAdminRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AddAdherenceAdjustmentAdminRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AddAdherenceAdjustmentAdminRequest" /> class.
        /// </summary>
        /// <param name="ReasonCodeId">The ID of the reason code for this adherence adjustment (required).</param>
        /// <param name="StartDate">The start timestamp of the adherence adjustment in ISO-8601 format (required).</param>
        /// <param name="LengthMinutes">The length of the adherence adjustment in minutes (required).</param>
        /// <param name="SubmitterNotes">Notes provided by the submitter for this adherence adjustment.</param>
        /// <param name="Status">The status for the adherence adjustment. Defaults to Pending if not specified. Requires the wfm:adherenceAdjustments:edit permission to set to any value besides Pending.</param>
        public AddAdherenceAdjustmentAdminRequest(string ReasonCodeId = null, DateTime? StartDate = null, int? LengthMinutes = null, string SubmitterNotes = null, StatusEnum? Status = null)
        {
            this.ReasonCodeId = ReasonCodeId;
            this.StartDate = StartDate;
            this.LengthMinutes = LengthMinutes;
            this.SubmitterNotes = SubmitterNotes;
            this.Status = Status;
            
        }
        


        /// <summary>
        /// The ID of the reason code for this adherence adjustment
        /// </summary>
        /// <value>The ID of the reason code for this adherence adjustment</value>
        [DataMember(Name="reasonCodeId", EmitDefaultValue=false)]
        public string ReasonCodeId { get; set; }



        /// <summary>
        /// The start timestamp of the adherence adjustment in ISO-8601 format
        /// </summary>
        /// <value>The start timestamp of the adherence adjustment in ISO-8601 format</value>
        [DataMember(Name="startDate", EmitDefaultValue=false)]
        public DateTime? StartDate { get; set; }



        /// <summary>
        /// The length of the adherence adjustment in minutes
        /// </summary>
        /// <value>The length of the adherence adjustment in minutes</value>
        [DataMember(Name="lengthMinutes", EmitDefaultValue=false)]
        public int? LengthMinutes { get; set; }



        /// <summary>
        /// Notes provided by the submitter for this adherence adjustment
        /// </summary>
        /// <value>Notes provided by the submitter for this adherence adjustment</value>
        [DataMember(Name="submitterNotes", EmitDefaultValue=false)]
        public string SubmitterNotes { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AddAdherenceAdjustmentAdminRequest {\n");

            sb.Append("  ReasonCodeId: ").Append(ReasonCodeId).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  LengthMinutes: ").Append(LengthMinutes).Append("\n");
            sb.Append("  SubmitterNotes: ").Append(SubmitterNotes).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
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
            return this.Equals(obj as AddAdherenceAdjustmentAdminRequest);
        }

        /// <summary>
        /// Returns true if AddAdherenceAdjustmentAdminRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of AddAdherenceAdjustmentAdminRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AddAdherenceAdjustmentAdminRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ReasonCodeId == other.ReasonCodeId ||
                    this.ReasonCodeId != null &&
                    this.ReasonCodeId.Equals(other.ReasonCodeId)
                ) &&
                (
                    this.StartDate == other.StartDate ||
                    this.StartDate != null &&
                    this.StartDate.Equals(other.StartDate)
                ) &&
                (
                    this.LengthMinutes == other.LengthMinutes ||
                    this.LengthMinutes != null &&
                    this.LengthMinutes.Equals(other.LengthMinutes)
                ) &&
                (
                    this.SubmitterNotes == other.SubmitterNotes ||
                    this.SubmitterNotes != null &&
                    this.SubmitterNotes.Equals(other.SubmitterNotes)
                ) &&
                (
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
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
                if (this.ReasonCodeId != null)
                    hash = hash * 59 + this.ReasonCodeId.GetHashCode();

                if (this.StartDate != null)
                    hash = hash * 59 + this.StartDate.GetHashCode();

                if (this.LengthMinutes != null)
                    hash = hash * 59 + this.LengthMinutes.GetHashCode();

                if (this.SubmitterNotes != null)
                    hash = hash * 59 + this.SubmitterNotes.GetHashCode();

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                return hash;
            }
        }
    }

}
