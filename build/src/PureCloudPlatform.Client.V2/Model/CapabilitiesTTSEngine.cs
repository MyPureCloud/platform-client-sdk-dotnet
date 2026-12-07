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
    /// CapabilitiesTTSEngine
    /// </summary>
    [DataContract]
    public partial class CapabilitiesTTSEngine :  IEquatable<CapabilitiesTTSEngine>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesTTSEngine" /> class.
        /// </summary>
        /// <param name="IsSecure">IsSecure.</param>
        /// <param name="Name">Name.</param>
        /// <param name="MaxRequestLength">MaxRequestLength.</param>
        /// <param name="Voices">Voices.</param>
        public CapabilitiesTTSEngine(bool? IsSecure = null, string Name = null, int? MaxRequestLength = null, Dictionary<string, CapabilitiesTTSVoice> Voices = null)
        {
            this.IsSecure = IsSecure;
            this.Name = Name;
            this.MaxRequestLength = MaxRequestLength;
            this.Voices = Voices;
            
        }
        


        /// <summary>
        /// Gets or Sets IsSecure
        /// </summary>
        [DataMember(Name="isSecure", EmitDefaultValue=false)]
        public bool? IsSecure { get; set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// Gets or Sets MaxRequestLength
        /// </summary>
        [DataMember(Name="maxRequestLength", EmitDefaultValue=false)]
        public int? MaxRequestLength { get; set; }



        /// <summary>
        /// Gets or Sets Voices
        /// </summary>
        [DataMember(Name="voices", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesTTSVoice> Voices { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesTTSEngine {\n");

            sb.Append("  IsSecure: ").Append(IsSecure).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  MaxRequestLength: ").Append(MaxRequestLength).Append("\n");
            sb.Append("  Voices: ").Append(Voices).Append("\n");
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
            return this.Equals(obj as CapabilitiesTTSEngine);
        }

        /// <summary>
        /// Returns true if CapabilitiesTTSEngine instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesTTSEngine to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesTTSEngine other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IsSecure == other.IsSecure ||
                    this.IsSecure != null &&
                    this.IsSecure.Equals(other.IsSecure)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.MaxRequestLength == other.MaxRequestLength ||
                    this.MaxRequestLength != null &&
                    this.MaxRequestLength.Equals(other.MaxRequestLength)
                ) &&
                (
                    this.Voices == other.Voices ||
                    this.Voices != null &&
                    this.Voices.SequenceEqual(other.Voices)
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
                if (this.IsSecure != null)
                    hash = hash * 59 + this.IsSecure.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.MaxRequestLength != null)
                    hash = hash * 59 + this.MaxRequestLength.GetHashCode();

                if (this.Voices != null)
                    hash = hash * 59 + this.Voices.GetHashCode();

                return hash;
            }
        }
    }

}
