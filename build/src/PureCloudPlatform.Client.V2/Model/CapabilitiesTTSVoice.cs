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
    /// CapabilitiesTTSVoice
    /// </summary>
    [DataContract]
    public partial class CapabilitiesTTSVoice :  IEquatable<CapabilitiesTTSVoice>
    {
        /// <summary>
        /// The gender of the TTS voice
        /// </summary>
        /// <value>The gender of the TTS voice</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum GenderEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Female for "Female"
            /// </summary>
            [EnumMember(Value = "Female")]
            Female,
            
            /// <summary>
            /// Enum Male for "Male"
            /// </summary>
            [EnumMember(Value = "Male")]
            Male,
            
            /// <summary>
            /// Enum Neutral for "Neutral"
            /// </summary>
            [EnumMember(Value = "Neutral")]
            Neutral,
            
            /// <summary>
            /// Enum Unspecified for "Unspecified"
            /// </summary>
            [EnumMember(Value = "Unspecified")]
            Unspecified
        }
        /// <summary>
        /// The gender of the TTS voice
        /// </summary>
        /// <value>The gender of the TTS voice</value>
        [DataMember(Name="gender", EmitDefaultValue=false)]
        public GenderEnum? Gender { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesTTSVoice" /> class.
        /// </summary>
        /// <param name="DisplayName">The display name of the TTS voice.</param>
        /// <param name="Gender">The gender of the TTS voice.</param>
        /// <param name="Language">The language supported by the TTS voice, as a lowercase language-region tag, e.g. en-us.</param>
        /// <param name="Name">The name of the TTS voice.</param>
        /// <param name="Provider">The provider of the TTS voice. Values are defined by the upstream Speech Integration Service and driven by third-party vendor integrations, so new values may appear without a corresponding API change; treat as an opaque string.</param>
        /// <param name="SupportedModels">The models supported by the TTS voice. Model identifiers are vendor-specific and are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as opaque strings.</param>
        /// <param name="VoiceType">The type of the TTS voice. Values are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as an opaque string.</param>
        public CapabilitiesTTSVoice(string DisplayName = null, GenderEnum? Gender = null, string Language = null, string Name = null, string Provider = null, List<string> SupportedModels = null, string VoiceType = null)
        {
            this.DisplayName = DisplayName;
            this.Gender = Gender;
            this.Language = Language;
            this.Name = Name;
            this.Provider = Provider;
            this.SupportedModels = SupportedModels;
            this.VoiceType = VoiceType;
            
        }
        


        /// <summary>
        /// The display name of the TTS voice
        /// </summary>
        /// <value>The display name of the TTS voice</value>
        [DataMember(Name="displayName", EmitDefaultValue=false)]
        public string DisplayName { get; set; }





        /// <summary>
        /// The language supported by the TTS voice, as a lowercase language-region tag, e.g. en-us
        /// </summary>
        /// <value>The language supported by the TTS voice, as a lowercase language-region tag, e.g. en-us</value>
        [DataMember(Name="language", EmitDefaultValue=false)]
        public string Language { get; set; }



        /// <summary>
        /// The name of the TTS voice
        /// </summary>
        /// <value>The name of the TTS voice</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The provider of the TTS voice. Values are defined by the upstream Speech Integration Service and driven by third-party vendor integrations, so new values may appear without a corresponding API change; treat as an opaque string
        /// </summary>
        /// <value>The provider of the TTS voice. Values are defined by the upstream Speech Integration Service and driven by third-party vendor integrations, so new values may appear without a corresponding API change; treat as an opaque string</value>
        [DataMember(Name="provider", EmitDefaultValue=false)]
        public string Provider { get; set; }



        /// <summary>
        /// The models supported by the TTS voice. Model identifiers are vendor-specific and are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as opaque strings
        /// </summary>
        /// <value>The models supported by the TTS voice. Model identifiers are vendor-specific and are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as opaque strings</value>
        [DataMember(Name="supportedModels", EmitDefaultValue=false)]
        public List<string> SupportedModels { get; set; }



        /// <summary>
        /// The type of the TTS voice. Values are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as an opaque string
        /// </summary>
        /// <value>The type of the TTS voice. Values are defined by the upstream Speech Integration Service, so new values may appear without a corresponding API change; treat as an opaque string</value>
        [DataMember(Name="voiceType", EmitDefaultValue=false)]
        public string VoiceType { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesTTSVoice {\n");

            sb.Append("  DisplayName: ").Append(DisplayName).Append("\n");
            sb.Append("  Gender: ").Append(Gender).Append("\n");
            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Provider: ").Append(Provider).Append("\n");
            sb.Append("  SupportedModels: ").Append(SupportedModels).Append("\n");
            sb.Append("  VoiceType: ").Append(VoiceType).Append("\n");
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
            return this.Equals(obj as CapabilitiesTTSVoice);
        }

        /// <summary>
        /// Returns true if CapabilitiesTTSVoice instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesTTSVoice to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesTTSVoice other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DisplayName == other.DisplayName ||
                    this.DisplayName != null &&
                    this.DisplayName.Equals(other.DisplayName)
                ) &&
                (
                    this.Gender == other.Gender ||
                    this.Gender != null &&
                    this.Gender.Equals(other.Gender)
                ) &&
                (
                    this.Language == other.Language ||
                    this.Language != null &&
                    this.Language.Equals(other.Language)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.Provider == other.Provider ||
                    this.Provider != null &&
                    this.Provider.Equals(other.Provider)
                ) &&
                (
                    this.SupportedModels == other.SupportedModels ||
                    this.SupportedModels != null &&
                    this.SupportedModels.SequenceEqual(other.SupportedModels)
                ) &&
                (
                    this.VoiceType == other.VoiceType ||
                    this.VoiceType != null &&
                    this.VoiceType.Equals(other.VoiceType)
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
                if (this.DisplayName != null)
                    hash = hash * 59 + this.DisplayName.GetHashCode();

                if (this.Gender != null)
                    hash = hash * 59 + this.Gender.GetHashCode();

                if (this.Language != null)
                    hash = hash * 59 + this.Language.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.Provider != null)
                    hash = hash * 59 + this.Provider.GetHashCode();

                if (this.SupportedModels != null)
                    hash = hash * 59 + this.SupportedModels.GetHashCode();

                if (this.VoiceType != null)
                    hash = hash * 59 + this.VoiceType.GetHashCode();

                return hash;
            }
        }
    }

}
