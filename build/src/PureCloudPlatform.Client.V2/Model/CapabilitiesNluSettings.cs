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
    /// CapabilitiesNluSettings
    /// </summary>
    [DataContract]
    public partial class CapabilitiesNluSettings :  IEquatable<CapabilitiesNluSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesNluSettings" /> class.
        /// </summary>
        /// <param name="SupportedLanguages">SupportedLanguages.</param>
        /// <param name="Limits">Limits.</param>
        public CapabilitiesNluSettings(List<CapabilitiesNluSupportedLanguage> SupportedLanguages = null, Dictionary<string, int?> Limits = null)
        {
            this.SupportedLanguages = SupportedLanguages;
            this.Limits = Limits;
            
        }
        


        /// <summary>
        /// Gets or Sets SupportedLanguages
        /// </summary>
        [DataMember(Name="supportedLanguages", EmitDefaultValue=false)]
        public List<CapabilitiesNluSupportedLanguage> SupportedLanguages { get; set; }



        /// <summary>
        /// Gets or Sets Limits
        /// </summary>
        [DataMember(Name="limits", EmitDefaultValue=false)]
        public Dictionary<string, int?> Limits { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesNluSettings {\n");

            sb.Append("  SupportedLanguages: ").Append(SupportedLanguages).Append("\n");
            sb.Append("  Limits: ").Append(Limits).Append("\n");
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
            return this.Equals(obj as CapabilitiesNluSettings);
        }

        /// <summary>
        /// Returns true if CapabilitiesNluSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesNluSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesNluSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SupportedLanguages == other.SupportedLanguages ||
                    this.SupportedLanguages != null &&
                    this.SupportedLanguages.SequenceEqual(other.SupportedLanguages)
                ) &&
                (
                    this.Limits == other.Limits ||
                    this.Limits != null &&
                    this.Limits.SequenceEqual(other.Limits)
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
                if (this.SupportedLanguages != null)
                    hash = hash * 59 + this.SupportedLanguages.GetHashCode();

                if (this.Limits != null)
                    hash = hash * 59 + this.Limits.GetHashCode();

                return hash;
            }
        }
    }

}
