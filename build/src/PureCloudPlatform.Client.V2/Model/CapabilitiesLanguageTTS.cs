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
    /// CapabilitiesLanguageTTS
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguageTTS :  IEquatable<CapabilitiesLanguageTTS>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguageTTS" /> class.
        /// </summary>
        /// <param name="Engines">Engines.</param>
        public CapabilitiesLanguageTTS(Dictionary<string, CapabilitiesLanguageTTSEngine> Engines = null)
        {
            this.Engines = Engines;
            
        }
        


        /// <summary>
        /// Gets or Sets Engines
        /// </summary>
        [DataMember(Name="engines", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesLanguageTTSEngine> Engines { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguageTTS {\n");

            sb.Append("  Engines: ").Append(Engines).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguageTTS);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguageTTS instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguageTTS to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguageTTS other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Engines == other.Engines ||
                    this.Engines != null &&
                    this.Engines.SequenceEqual(other.Engines)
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
                if (this.Engines != null)
                    hash = hash * 59 + this.Engines.GetHashCode();

                return hash;
            }
        }
    }

}
