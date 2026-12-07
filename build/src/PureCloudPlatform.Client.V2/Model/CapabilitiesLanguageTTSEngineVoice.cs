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
    /// CapabilitiesLanguageTTSEngineVoice
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguageTTSEngineVoice :  IEquatable<CapabilitiesLanguageTTSEngineVoice>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguageTTSEngineVoice" /> class.
        /// </summary>
        /// <param name="IsDefault">IsDefault.</param>
        public CapabilitiesLanguageTTSEngineVoice(bool? IsDefault = null)
        {
            this.IsDefault = IsDefault;
            
        }
        


        /// <summary>
        /// Gets or Sets IsDefault
        /// </summary>
        [DataMember(Name="isDefault", EmitDefaultValue=false)]
        public bool? IsDefault { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguageTTSEngineVoice {\n");

            sb.Append("  IsDefault: ").Append(IsDefault).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguageTTSEngineVoice);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguageTTSEngineVoice instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguageTTSEngineVoice to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguageTTSEngineVoice other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IsDefault == other.IsDefault ||
                    this.IsDefault != null &&
                    this.IsDefault.Equals(other.IsDefault)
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
                if (this.IsDefault != null)
                    hash = hash * 59 + this.IsDefault.GetHashCode();

                return hash;
            }
        }
    }

}
