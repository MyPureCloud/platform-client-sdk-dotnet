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
    /// CapabilitiesAvailability
    /// </summary>
    [DataContract]
    public partial class CapabilitiesAvailability :  IEquatable<CapabilitiesAvailability>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesAvailability" /> class.
        /// </summary>
        /// <param name="IsAvailable">IsAvailable.</param>
        /// <param name="UnavailableReason">UnavailableReason.</param>
        public CapabilitiesAvailability(bool? IsAvailable = null, CapabilitiesUnavailableReason UnavailableReason = null)
        {
            this.IsAvailable = IsAvailable;
            this.UnavailableReason = UnavailableReason;
            
        }
        


        /// <summary>
        /// Gets or Sets IsAvailable
        /// </summary>
        [DataMember(Name="isAvailable", EmitDefaultValue=false)]
        public bool? IsAvailable { get; set; }



        /// <summary>
        /// Gets or Sets UnavailableReason
        /// </summary>
        [DataMember(Name="unavailableReason", EmitDefaultValue=false)]
        public CapabilitiesUnavailableReason UnavailableReason { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesAvailability {\n");

            sb.Append("  IsAvailable: ").Append(IsAvailable).Append("\n");
            sb.Append("  UnavailableReason: ").Append(UnavailableReason).Append("\n");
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
            return this.Equals(obj as CapabilitiesAvailability);
        }

        /// <summary>
        /// Returns true if CapabilitiesAvailability instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesAvailability to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesAvailability other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IsAvailable == other.IsAvailable ||
                    this.IsAvailable != null &&
                    this.IsAvailable.Equals(other.IsAvailable)
                ) &&
                (
                    this.UnavailableReason == other.UnavailableReason ||
                    this.UnavailableReason != null &&
                    this.UnavailableReason.Equals(other.UnavailableReason)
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
                if (this.IsAvailable != null)
                    hash = hash * 59 + this.IsAvailable.GetHashCode();

                if (this.UnavailableReason != null)
                    hash = hash * 59 + this.UnavailableReason.GetHashCode();

                return hash;
            }
        }
    }

}
