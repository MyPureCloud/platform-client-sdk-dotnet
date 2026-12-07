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
    /// CapabilitiesLanguageTTSEngine
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguageTTSEngine :  IEquatable<CapabilitiesLanguageTTSEngine>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguageTTSEngine" /> class.
        /// </summary>
        /// <param name="FlowTypes">FlowTypes.</param>
        /// <param name="Id">Id.</param>
        /// <param name="IsDefault">IsDefault.</param>
        /// <param name="Voices">Voices.</param>
        public CapabilitiesLanguageTTSEngine(Dictionary<string, CapabilitiesAvailability> FlowTypes = null, string Id = null, bool? IsDefault = null, Dictionary<string, CapabilitiesLanguageTTSEngineVoice> Voices = null)
        {
            this.FlowTypes = FlowTypes;
            this.Id = Id;
            this.IsDefault = IsDefault;
            this.Voices = Voices;
            
        }
        


        /// <summary>
        /// Gets or Sets FlowTypes
        /// </summary>
        [DataMember(Name="flowTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> FlowTypes { get; set; }



        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Gets or Sets IsDefault
        /// </summary>
        [DataMember(Name="isDefault", EmitDefaultValue=false)]
        public bool? IsDefault { get; set; }



        /// <summary>
        /// Gets or Sets Voices
        /// </summary>
        [DataMember(Name="voices", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesLanguageTTSEngineVoice> Voices { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguageTTSEngine {\n");

            sb.Append("  FlowTypes: ").Append(FlowTypes).Append("\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  IsDefault: ").Append(IsDefault).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguageTTSEngine);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguageTTSEngine instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguageTTSEngine to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguageTTSEngine other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FlowTypes == other.FlowTypes ||
                    this.FlowTypes != null &&
                    this.FlowTypes.SequenceEqual(other.FlowTypes)
                ) &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.IsDefault == other.IsDefault ||
                    this.IsDefault != null &&
                    this.IsDefault.Equals(other.IsDefault)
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
                if (this.FlowTypes != null)
                    hash = hash * 59 + this.FlowTypes.GetHashCode();

                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.IsDefault != null)
                    hash = hash * 59 + this.IsDefault.GetHashCode();

                if (this.Voices != null)
                    hash = hash * 59 + this.Voices.GetHashCode();

                return hash;
            }
        }
    }

}
