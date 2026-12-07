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
    /// GetDiscoveryResponse
    /// </summary>
    [DataContract]
    public partial class GetDiscoveryResponse :  IEquatable<GetDiscoveryResponse>
    {
        /// <summary>
        /// The current status of the discovery snapshot.
        /// </summary>
        /// <value>The current status of the discovery snapshot.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum SnapshotStatusEnum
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
        /// The current status of the discovery snapshot.
        /// </summary>
        /// <value>The current status of the discovery snapshot.</value>
        [DataMember(Name="snapshotStatus", EmitDefaultValue=false)]
        public SnapshotStatusEnum? SnapshotStatus { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="GetDiscoveryResponse" /> class.
        /// </summary>
        /// <param name="SnapshotId">The snapshot ID for the discovery job..</param>
        /// <param name="SnapshotStatus">The current status of the discovery snapshot..</param>
        /// <param name="Items">List of RFC metadata items (only present when status is READY)..</param>
        /// <param name="ErrorCode">Error code (only present when status is FAILED)..</param>
        public GetDiscoveryResponse(string SnapshotId = null, SnapshotStatusEnum? SnapshotStatus = null, List<RfcMetadata> Items = null, string ErrorCode = null)
        {
            this.SnapshotId = SnapshotId;
            this.SnapshotStatus = SnapshotStatus;
            this.Items = Items;
            this.ErrorCode = ErrorCode;
            
        }
        


        /// <summary>
        /// The snapshot ID for the discovery job.
        /// </summary>
        /// <value>The snapshot ID for the discovery job.</value>
        [DataMember(Name="snapshotId", EmitDefaultValue=false)]
        public string SnapshotId { get; set; }





        /// <summary>
        /// List of RFC metadata items (only present when status is READY).
        /// </summary>
        /// <value>List of RFC metadata items (only present when status is READY).</value>
        [DataMember(Name="items", EmitDefaultValue=false)]
        public List<RfcMetadata> Items { get; set; }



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
            sb.Append("class GetDiscoveryResponse {\n");

            sb.Append("  SnapshotId: ").Append(SnapshotId).Append("\n");
            sb.Append("  SnapshotStatus: ").Append(SnapshotStatus).Append("\n");
            sb.Append("  Items: ").Append(Items).Append("\n");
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
            return this.Equals(obj as GetDiscoveryResponse);
        }

        /// <summary>
        /// Returns true if GetDiscoveryResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of GetDiscoveryResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GetDiscoveryResponse other)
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
                    this.SnapshotStatus == other.SnapshotStatus ||
                    this.SnapshotStatus != null &&
                    this.SnapshotStatus.Equals(other.SnapshotStatus)
                ) &&
                (
                    this.Items == other.Items ||
                    this.Items != null &&
                    this.Items.SequenceEqual(other.Items)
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

                if (this.SnapshotStatus != null)
                    hash = hash * 59 + this.SnapshotStatus.GetHashCode();

                if (this.Items != null)
                    hash = hash * 59 + this.Items.GetHashCode();

                if (this.ErrorCode != null)
                    hash = hash * 59 + this.ErrorCode.GetHashCode();

                return hash;
            }
        }
    }

}
