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
    /// CapabilitiesDataTypeCharacteristicsModel
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeCharacteristicsModel :  IEquatable<CapabilitiesDataTypeCharacteristicsModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeCharacteristicsModel" /> class.
        /// </summary>
        /// <param name="Equality">Equality.</param>
        /// <param name="InvariantString">InvariantString.</param>
        /// <param name="LocalizedString">LocalizedString.</param>
        public CapabilitiesDataTypeCharacteristicsModel(CapabilitiesDataTypeCharacteristicModel Equality = null, CapabilitiesDataTypeCharacteristicModel InvariantString = null, CapabilitiesDataTypeCharacteristicModel LocalizedString = null)
        {
            this.Equality = Equality;
            this.InvariantString = InvariantString;
            this.LocalizedString = LocalizedString;
            
        }
        


        /// <summary>
        /// Gets or Sets Equality
        /// </summary>
        [DataMember(Name="equality", EmitDefaultValue=false)]
        public CapabilitiesDataTypeCharacteristicModel Equality { get; set; }



        /// <summary>
        /// Gets or Sets InvariantString
        /// </summary>
        [DataMember(Name="invariantString", EmitDefaultValue=false)]
        public CapabilitiesDataTypeCharacteristicModel InvariantString { get; set; }



        /// <summary>
        /// Gets or Sets LocalizedString
        /// </summary>
        [DataMember(Name="localizedString", EmitDefaultValue=false)]
        public CapabilitiesDataTypeCharacteristicModel LocalizedString { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeCharacteristicsModel {\n");

            sb.Append("  Equality: ").Append(Equality).Append("\n");
            sb.Append("  InvariantString: ").Append(InvariantString).Append("\n");
            sb.Append("  LocalizedString: ").Append(LocalizedString).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeCharacteristicsModel);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeCharacteristicsModel instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeCharacteristicsModel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeCharacteristicsModel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Equality == other.Equality ||
                    this.Equality != null &&
                    this.Equality.Equals(other.Equality)
                ) &&
                (
                    this.InvariantString == other.InvariantString ||
                    this.InvariantString != null &&
                    this.InvariantString.Equals(other.InvariantString)
                ) &&
                (
                    this.LocalizedString == other.LocalizedString ||
                    this.LocalizedString != null &&
                    this.LocalizedString.Equals(other.LocalizedString)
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
                if (this.Equality != null)
                    hash = hash * 59 + this.Equality.GetHashCode();

                if (this.InvariantString != null)
                    hash = hash * 59 + this.InvariantString.GetHashCode();

                if (this.LocalizedString != null)
                    hash = hash * 59 + this.LocalizedString.GetHashCode();

                return hash;
            }
        }
    }

}
