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
    /// GetGenerationResponse
    /// </summary>
    [DataContract]
    public partial class GetGenerationResponse :  IEquatable<GetGenerationResponse>
    {
        /// <summary>
        /// The current status of the generation job.
        /// </summary>
        /// <value>The current status of the generation job.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum GenerationStatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Inprogress for "InProgress"
            /// </summary>
            [EnumMember(Value = "InProgress")]
            Inprogress,
            
            /// <summary>
            /// Enum Ready for "Ready"
            /// </summary>
            [EnumMember(Value = "Ready")]
            Ready,
            
            /// <summary>
            /// Enum Failed for "Failed"
            /// </summary>
            [EnumMember(Value = "Failed")]
            Failed
        }
        /// <summary>
        /// The current status of the generation job.
        /// </summary>
        /// <value>The current status of the generation job.</value>
        [DataMember(Name="generationStatus", EmitDefaultValue=false)]
        public GenerationStatusEnum? GenerationStatus { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="GetGenerationResponse" /> class.
        /// </summary>
        /// <param name="SnapshotId">The snapshot ID for the generation job..</param>
        /// <param name="RfcName">The name of the RFC (Reason For Contact)..</param>
        /// <param name="GenerationStatus">The current status of the generation job..</param>
        /// <param name="GuideDraft">The generated guide draft (only present when status is READY)..</param>
        /// <param name="ErrorCode">Error code (only present when status is FAILED)..</param>
        public GetGenerationResponse(string SnapshotId = null, string RfcName = null, GenerationStatusEnum? GenerationStatus = null, string GuideDraft = null, string ErrorCode = null)
        {
            this.SnapshotId = SnapshotId;
            this.RfcName = RfcName;
            this.GenerationStatus = GenerationStatus;
            this.GuideDraft = GuideDraft;
            this.ErrorCode = ErrorCode;
            
        }
        


        /// <summary>
        /// The snapshot ID for the generation job.
        /// </summary>
        /// <value>The snapshot ID for the generation job.</value>
        [DataMember(Name="snapshotId", EmitDefaultValue=false)]
        public string SnapshotId { get; set; }



        /// <summary>
        /// The name of the RFC (Reason For Contact).
        /// </summary>
        /// <value>The name of the RFC (Reason For Contact).</value>
        [DataMember(Name="rfcName", EmitDefaultValue=false)]
        public string RfcName { get; set; }





        /// <summary>
        /// The generated guide draft (only present when status is READY).
        /// </summary>
        /// <value>The generated guide draft (only present when status is READY).</value>
        [DataMember(Name="guideDraft", EmitDefaultValue=false)]
        public string GuideDraft { get; set; }



        /// <summary>
        /// Error code (only present when status is FAILED).
        /// </summary>
        /// <value>Error code (only present when status is FAILED).</value>
        [DataMember(Name="errorCode", EmitDefaultValue=false)]
        public string ErrorCode { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class GetGenerationResponse {\n");

            sb.Append("  SnapshotId: ").Append(SnapshotId).Append("\n");
            sb.Append("  RfcName: ").Append(RfcName).Append("\n");
            sb.Append("  GenerationStatus: ").Append(GenerationStatus).Append("\n");
            sb.Append("  GuideDraft: ").Append(GuideDraft).Append("\n");
            sb.Append("  ErrorCode: ").Append(ErrorCode).Append("\n");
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
            return this.Equals(obj as GetGenerationResponse);
        }

        /// <summary>
        /// Returns true if GetGenerationResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of GetGenerationResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GetGenerationResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SnapshotId == other.SnapshotId ||
                    this.SnapshotId != null &&
                    this.SnapshotId.Equals(other.SnapshotId)
                ) &&
                (
                    this.RfcName == other.RfcName ||
                    this.RfcName != null &&
                    this.RfcName.Equals(other.RfcName)
                ) &&
                (
                    this.GenerationStatus == other.GenerationStatus ||
                    this.GenerationStatus != null &&
                    this.GenerationStatus.Equals(other.GenerationStatus)
                ) &&
                (
                    this.GuideDraft == other.GuideDraft ||
                    this.GuideDraft != null &&
                    this.GuideDraft.Equals(other.GuideDraft)
                ) &&
                (
                    this.ErrorCode == other.ErrorCode ||
                    this.ErrorCode != null &&
                    this.ErrorCode.Equals(other.ErrorCode)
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
                if (this.SnapshotId != null)
                    hash = hash * 59 + this.SnapshotId.GetHashCode();

                if (this.RfcName != null)
                    hash = hash * 59 + this.RfcName.GetHashCode();

                if (this.GenerationStatus != null)
                    hash = hash * 59 + this.GenerationStatus.GetHashCode();

                if (this.GuideDraft != null)
                    hash = hash * 59 + this.GuideDraft.GetHashCode();

                if (this.ErrorCode != null)
                    hash = hash * 59 + this.ErrorCode.GetHashCode();

                return hash;
            }
        }
    }

}
