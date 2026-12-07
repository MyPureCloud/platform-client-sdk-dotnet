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
    /// CapabilitiesSTTEngine
    /// </summary>
    [DataContract]
    public partial class CapabilitiesSTTEngine :  IEquatable<CapabilitiesSTTEngine>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesSTTEngine" /> class.
        /// </summary>
        /// <param name="Name">Name.</param>
        /// <param name="IsGrammarBased">IsGrammarBased.</param>
        /// <param name="IsDefault">IsDefault.</param>
        /// <param name="SupportedLanguages">SupportedLanguages.</param>
        public CapabilitiesSTTEngine(string Name = null, bool? IsGrammarBased = null, bool? IsDefault = null, List<string> SupportedLanguages = null)
        {
            this.Name = Name;
            this.IsGrammarBased = IsGrammarBased;
            this.IsDefault = IsDefault;
            this.SupportedLanguages = SupportedLanguages;
            
        }
        


        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// Gets or Sets IsGrammarBased
        /// </summary>
        [DataMember(Name="isGrammarBased", EmitDefaultValue=false)]
        public bool? IsGrammarBased { get; set; }



        /// <summary>
        /// Gets or Sets IsDefault
        /// </summary>
        [DataMember(Name="isDefault", EmitDefaultValue=false)]
        public bool? IsDefault { get; set; }



        /// <summary>
        /// If this STT engine has been deprecated or renamed, the identifier of the STT engine that should be used as a replacement
        /// </summary>
        /// <value>If this STT engine has been deprecated or renamed, the identifier of the STT engine that should be used as a replacement</value>
        [DataMember(Name="replacedBy", EmitDefaultValue=false)]
        public string ReplacedBy { get; private set; }



        /// <summary>
        /// Gets or Sets SupportedLanguages
        /// </summary>
        [DataMember(Name="supportedLanguages", EmitDefaultValue=false)]
        public List<string> SupportedLanguages { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesSTTEngine {\n");

            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  IsGrammarBased: ").Append(IsGrammarBased).Append("\n");
            sb.Append("  IsDefault: ").Append(IsDefault).Append("\n");
            sb.Append("  ReplacedBy: ").Append(ReplacedBy).Append("\n");
            sb.Append("  SupportedLanguages: ").Append(SupportedLanguages).Append("\n");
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
            return this.Equals(obj as CapabilitiesSTTEngine);
        }

        /// <summary>
        /// Returns true if CapabilitiesSTTEngine instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesSTTEngine to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesSTTEngine other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.IsGrammarBased == other.IsGrammarBased ||
                    this.IsGrammarBased != null &&
                    this.IsGrammarBased.Equals(other.IsGrammarBased)
                ) &&
                (
                    this.IsDefault == other.IsDefault ||
                    this.IsDefault != null &&
                    this.IsDefault.Equals(other.IsDefault)
                ) &&
                (
                    this.ReplacedBy == other.ReplacedBy ||
                    this.ReplacedBy != null &&
                    this.ReplacedBy.Equals(other.ReplacedBy)
                ) &&
                (
                    this.SupportedLanguages == other.SupportedLanguages ||
                    this.SupportedLanguages != null &&
                    this.SupportedLanguages.SequenceEqual(other.SupportedLanguages)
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
                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.IsGrammarBased != null)
                    hash = hash * 59 + this.IsGrammarBased.GetHashCode();

                if (this.IsDefault != null)
                    hash = hash * 59 + this.IsDefault.GetHashCode();

                if (this.ReplacedBy != null)
                    hash = hash * 59 + this.ReplacedBy.GetHashCode();

                if (this.SupportedLanguages != null)
                    hash = hash * 59 + this.SupportedLanguages.GetHashCode();

                return hash;
            }
        }
    }

}
