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
    /// CapabilitiesLanguageContextsModel
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguageContextsModel :  IEquatable<CapabilitiesLanguageContextsModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguageContextsModel" /> class.
        /// </summary>
        /// <param name="Gender">Gender.</param>
        /// <param name="Quantity">Quantity.</param>
        /// <param name="Case">Case.</param>
        public CapabilitiesLanguageContextsModel(List<string> Gender = null, List<string> Quantity = null, List<string> Case = null)
        {
            this.Gender = Gender;
            this.Quantity = Quantity;
            this.Case = Case;
            
        }
        


        /// <summary>
        /// Gets or Sets Gender
        /// </summary>
        [DataMember(Name="gender", EmitDefaultValue=false)]
        public List<string> Gender { get; set; }



        /// <summary>
        /// Gets or Sets Quantity
        /// </summary>
        [DataMember(Name="quantity", EmitDefaultValue=false)]
        public List<string> Quantity { get; set; }



        /// <summary>
        /// Gets or Sets Case
        /// </summary>
        [DataMember(Name="case", EmitDefaultValue=false)]
        public List<string> Case { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguageContextsModel {\n");

            sb.Append("  Gender: ").Append(Gender).Append("\n");
            sb.Append("  Quantity: ").Append(Quantity).Append("\n");
            sb.Append("  Case: ").Append(Case).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguageContextsModel);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguageContextsModel instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguageContextsModel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguageContextsModel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Gender == other.Gender ||
                    this.Gender != null &&
                    this.Gender.SequenceEqual(other.Gender)
                ) &&
                (
                    this.Quantity == other.Quantity ||
                    this.Quantity != null &&
                    this.Quantity.SequenceEqual(other.Quantity)
                ) &&
                (
                    this.Case == other.Case ||
                    this.Case != null &&
                    this.Case.SequenceEqual(other.Case)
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
                if (this.Gender != null)
                    hash = hash * 59 + this.Gender.GetHashCode();

                if (this.Quantity != null)
                    hash = hash * 59 + this.Quantity.GetHashCode();

                if (this.Case != null)
                    hash = hash * 59 + this.Case.GetHashCode();

                return hash;
            }
        }
    }

}
