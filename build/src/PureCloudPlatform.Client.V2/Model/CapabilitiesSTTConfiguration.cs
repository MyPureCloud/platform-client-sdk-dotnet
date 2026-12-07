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
    /// CapabilitiesSTTConfiguration
    /// </summary>
    [DataContract]
    public partial class CapabilitiesSTTConfiguration :  IEquatable<CapabilitiesSTTConfiguration>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesSTTConfiguration" /> class.
        /// </summary>
        /// <param name="SttEngines">SttEngines.</param>
        /// <param name="SttSettings">SttSettings.</param>
        public CapabilitiesSTTConfiguration(Dictionary<string, CapabilitiesSTTEngine> SttEngines = null, CapabilitiesSTTSettings SttSettings = null)
        {
            this.SttEngines = SttEngines;
            this.SttSettings = SttSettings;
            
        }
        


        /// <summary>
        /// Gets or Sets SttEngines
        /// </summary>
        [DataMember(Name="sttEngines", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesSTTEngine> SttEngines { get; set; }



        /// <summary>
        /// Gets or Sets SttSettings
        /// </summary>
        [DataMember(Name="sttSettings", EmitDefaultValue=false)]
        public CapabilitiesSTTSettings SttSettings { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesSTTConfiguration {\n");

            sb.Append("  SttEngines: ").Append(SttEngines).Append("\n");
            sb.Append("  SttSettings: ").Append(SttSettings).Append("\n");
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
            return this.Equals(obj as CapabilitiesSTTConfiguration);
        }

        /// <summary>
        /// Returns true if CapabilitiesSTTConfiguration instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesSTTConfiguration to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesSTTConfiguration other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SttEngines == other.SttEngines ||
                    this.SttEngines != null &&
                    this.SttEngines.SequenceEqual(other.SttEngines)
                ) &&
                (
                    this.SttSettings == other.SttSettings ||
                    this.SttSettings != null &&
                    this.SttSettings.Equals(other.SttSettings)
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
                if (this.SttEngines != null)
                    hash = hash * 59 + this.SttEngines.GetHashCode();

                if (this.SttSettings != null)
                    hash = hash * 59 + this.SttSettings.GetHashCode();

                return hash;
            }
        }
    }

}
