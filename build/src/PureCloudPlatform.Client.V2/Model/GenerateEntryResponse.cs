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
    /// GenerateEntryResponse
    /// </summary>
    [DataContract]
    public partial class GenerateEntryResponse :  IEquatable<GenerateEntryResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateEntryResponse" /> class.
        /// </summary>
        /// <param name="SnapshotId">The snapshot ID for the generation job..</param>
        /// <param name="RfcName">The name of the RFC (Reason For Contact)..</param>
        public GenerateEntryResponse(string SnapshotId = null, string RfcName = null)
        {
            this.SnapshotId = SnapshotId;
            this.RfcName = RfcName;
            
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
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class GenerateEntryResponse {\n");

            sb.Append("  SnapshotId: ").Append(SnapshotId).Append("\n");
            sb.Append("  RfcName: ").Append(RfcName).Append("\n");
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
            return this.Equals(obj as GenerateEntryResponse);
        }

        /// <summary>
        /// Returns true if GenerateEntryResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of GenerateEntryResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GenerateEntryResponse other)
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

                return hash;
            }
        }
    }

}
