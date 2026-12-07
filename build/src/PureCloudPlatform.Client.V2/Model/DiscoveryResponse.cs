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
    /// DiscoveryResponse
    /// </summary>
    [DataContract]
    public partial class DiscoveryResponse :  IEquatable<DiscoveryResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveryResponse" /> class.
        /// </summary>
        /// <param name="SnapshotId">The snapshot ID for the discovery job..</param>
        public DiscoveryResponse(string SnapshotId = null)
        {
            this.SnapshotId = SnapshotId;
            
        }
        


        /// <summary>
        /// The snapshot ID for the discovery job.
        /// </summary>
        /// <value>The snapshot ID for the discovery job.</value>
        [DataMember(Name="snapshotId", EmitDefaultValue=false)]
        public string SnapshotId { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DiscoveryResponse {\n");

            sb.Append("  SnapshotId: ").Append(SnapshotId).Append("\n");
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
            return this.Equals(obj as DiscoveryResponse);
        }

        /// <summary>
        /// Returns true if DiscoveryResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of DiscoveryResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(DiscoveryResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SnapshotId == other.SnapshotId ||
                    this.SnapshotId != null &&
                    this.SnapshotId.Equals(other.SnapshotId)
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

                return hash;
            }
        }
    }

}
