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
    /// CapabilitiesDataTypeCharacteristicModel
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeCharacteristicModel :  IEquatable<CapabilitiesDataTypeCharacteristicModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeCharacteristicModel" /> class.
        /// </summary>
        /// <param name="Passthrough">Passthrough.</param>
        /// <param name="Properties">Properties.</param>
        /// <param name="Property">Property.</param>
        public CapabilitiesDataTypeCharacteristicModel(CapabilitiesFuncOpOverloadIdModel Passthrough = null, List<string> Properties = null, string Property = null)
        {
            this.Passthrough = Passthrough;
            this.Properties = Properties;
            this.Property = Property;
            
        }
        


        /// <summary>
        /// Gets or Sets Passthrough
        /// </summary>
        [DataMember(Name="passthrough", EmitDefaultValue=false)]
        public CapabilitiesFuncOpOverloadIdModel Passthrough { get; set; }



        /// <summary>
        /// Gets or Sets Properties
        /// </summary>
        [DataMember(Name="properties", EmitDefaultValue=false)]
        public List<string> Properties { get; set; }



        /// <summary>
        /// Gets or Sets Property
        /// </summary>
        [DataMember(Name="property", EmitDefaultValue=false)]
        public string Property { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeCharacteristicModel {\n");

            sb.Append("  Passthrough: ").Append(Passthrough).Append("\n");
            sb.Append("  Properties: ").Append(Properties).Append("\n");
            sb.Append("  Property: ").Append(Property).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeCharacteristicModel);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeCharacteristicModel instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeCharacteristicModel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeCharacteristicModel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Passthrough == other.Passthrough ||
                    this.Passthrough != null &&
                    this.Passthrough.Equals(other.Passthrough)
                ) &&
                (
                    this.Properties == other.Properties ||
                    this.Properties != null &&
                    this.Properties.SequenceEqual(other.Properties)
                ) &&
                (
                    this.Property == other.Property ||
                    this.Property != null &&
                    this.Property.Equals(other.Property)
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
                if (this.Passthrough != null)
                    hash = hash * 59 + this.Passthrough.GetHashCode();

                if (this.Properties != null)
                    hash = hash * 59 + this.Properties.GetHashCode();

                if (this.Property != null)
                    hash = hash * 59 + this.Property.GetHashCode();

                return hash;
            }
        }
    }

}
