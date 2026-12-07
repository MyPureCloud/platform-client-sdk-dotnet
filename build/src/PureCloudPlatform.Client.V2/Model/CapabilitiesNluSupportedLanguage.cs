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
    /// CapabilitiesNluSupportedLanguage
    /// </summary>
    [DataContract]
    public partial class CapabilitiesNluSupportedLanguage :  IEquatable<CapabilitiesNluSupportedLanguage>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesNluSupportedLanguage" /> class.
        /// </summary>
        /// <param name="IntentClassification">Establishes if administration actions are available/allowed for the supported language.</param>
        public CapabilitiesNluSupportedLanguage(bool? IntentClassification = null)
        {
            this.IntentClassification = IntentClassification;
            
        }
        


        /// <summary>
        /// The language tag, e.g. en-us, fr-ca, etc.
        /// </summary>
        /// <value>The language tag, e.g. en-us, fr-ca, etc.</value>
        [DataMember(Name="language", EmitDefaultValue=false)]
        public string Language { get; private set; }



        /// <summary>
        /// The entity types that are supported for this language
        /// </summary>
        /// <value>The entity types that are supported for this language</value>
        [DataMember(Name="supportedEntityTypes", EmitDefaultValue=false)]
        public List<string> SupportedEntityTypes { get; private set; }



        /// <summary>
        /// Establishes if administration actions are available/allowed for the supported language
        /// </summary>
        /// <value>Establishes if administration actions are available/allowed for the supported language</value>
        [DataMember(Name="intentClassification", EmitDefaultValue=false)]
        public bool? IntentClassification { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesNluSupportedLanguage {\n");

            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  SupportedEntityTypes: ").Append(SupportedEntityTypes).Append("\n");
            sb.Append("  IntentClassification: ").Append(IntentClassification).Append("\n");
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
            return this.Equals(obj as CapabilitiesNluSupportedLanguage);
        }

        /// <summary>
        /// Returns true if CapabilitiesNluSupportedLanguage instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesNluSupportedLanguage to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesNluSupportedLanguage other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Language == other.Language ||
                    this.Language != null &&
                    this.Language.Equals(other.Language)
                ) &&
                (
                    this.SupportedEntityTypes == other.SupportedEntityTypes ||
                    this.SupportedEntityTypes != null &&
                    this.SupportedEntityTypes.SequenceEqual(other.SupportedEntityTypes)
                ) &&
                (
                    this.IntentClassification == other.IntentClassification ||
                    this.IntentClassification != null &&
                    this.IntentClassification.Equals(other.IntentClassification)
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
                if (this.Language != null)
                    hash = hash * 59 + this.Language.GetHashCode();

                if (this.SupportedEntityTypes != null)
                    hash = hash * 59 + this.SupportedEntityTypes.GetHashCode();

                if (this.IntentClassification != null)
                    hash = hash * 59 + this.IntentClassification.GetHashCode();

                return hash;
            }
        }
    }

}
