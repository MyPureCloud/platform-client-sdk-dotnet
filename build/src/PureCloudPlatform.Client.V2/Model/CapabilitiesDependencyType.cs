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
    /// CapabilitiesDependencyType
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDependencyType :  IEquatable<CapabilitiesDependencyType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDependencyType" /> class.
        /// </summary>
        /// <param name="Availability">Availability.</param>
        /// <param name="IsVersioned">IsVersioned.</param>
        public CapabilitiesDependencyType(CapabilitiesAvailability Availability = null, bool? IsVersioned = null)
        {
            this.Availability = Availability;
            this.IsVersioned = IsVersioned;
            
        }
        


        /// <summary>
        /// Gets or Sets Availability
        /// </summary>
        [DataMember(Name="availability", EmitDefaultValue=false)]
        public CapabilitiesAvailability Availability { get; set; }



        /// <summary>
        /// Gets or Sets IsVersioned
        /// </summary>
        [DataMember(Name="isVersioned", EmitDefaultValue=false)]
        public bool? IsVersioned { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDependencyType {\n");

            sb.Append("  Availability: ").Append(Availability).Append("\n");
            sb.Append("  IsVersioned: ").Append(IsVersioned).Append("\n");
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
            return this.Equals(obj as CapabilitiesDependencyType);
        }

        /// <summary>
        /// Returns true if CapabilitiesDependencyType instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDependencyType to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDependencyType other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Availability == other.Availability ||
                    this.Availability != null &&
                    this.Availability.Equals(other.Availability)
                ) &&
                (
                    this.IsVersioned == other.IsVersioned ||
                    this.IsVersioned != null &&
                    this.IsVersioned.Equals(other.IsVersioned)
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
                if (this.Availability != null)
                    hash = hash * 59 + this.Availability.GetHashCode();

                if (this.IsVersioned != null)
                    hash = hash * 59 + this.IsVersioned.GetHashCode();

                return hash;
            }
        }
    }

}
