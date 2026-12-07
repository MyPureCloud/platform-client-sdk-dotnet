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
    /// The settings for video chat recording and customer consent
    /// </summary>
    [DataContract]
    public partial class VideoRecordingSettings :  IEquatable<VideoRecordingSettings>
    {
        /// <summary>
        /// customer consent behaviour when recording is allowed. Required when allowed is true
        /// </summary>
        /// <value>customer consent behaviour when recording is allowed. Required when allowed is true</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ConsentModeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Optional for "Optional"
            /// </summary>
            [EnumMember(Value = "Optional")]
            Optional,
            
            /// <summary>
            /// Enum Required for "Required"
            /// </summary>
            [EnumMember(Value = "Required")]
            Required,
            
            /// <summary>
            /// Enum None for "None"
            /// </summary>
            [EnumMember(Value = "None")]
            None
        }
        /// <summary>
        /// customer consent behaviour when recording is allowed. Required when allowed is true
        /// </summary>
        /// <value>customer consent behaviour when recording is allowed. Required when allowed is true</value>
        [DataMember(Name="consentMode", EmitDefaultValue=false)]
        public ConsentModeEnum? ConsentMode { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="VideoRecordingSettings" /> class.
        /// </summary>
        /// <param name="Allowed">whether or not video chat recording is allowed. Defaults to false when not set.</param>
        /// <param name="ConsentMode">customer consent behaviour when recording is allowed. Required when allowed is true.</param>
        public VideoRecordingSettings(bool? Allowed = null, ConsentModeEnum? ConsentMode = null)
        {
            this.Allowed = Allowed;
            this.ConsentMode = ConsentMode;
            
        }
        


        /// <summary>
        /// whether or not video chat recording is allowed. Defaults to false when not set
        /// </summary>
        /// <value>whether or not video chat recording is allowed. Defaults to false when not set</value>
        [DataMember(Name="allowed", EmitDefaultValue=false)]
        public bool? Allowed { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class VideoRecordingSettings {\n");

            sb.Append("  Allowed: ").Append(Allowed).Append("\n");
            sb.Append("  ConsentMode: ").Append(ConsentMode).Append("\n");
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
            return this.Equals(obj as VideoRecordingSettings);
        }

        /// <summary>
        /// Returns true if VideoRecordingSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of VideoRecordingSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(VideoRecordingSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Allowed == other.Allowed ||
                    this.Allowed != null &&
                    this.Allowed.Equals(other.Allowed)
                ) &&
                (
                    this.ConsentMode == other.ConsentMode ||
                    this.ConsentMode != null &&
                    this.ConsentMode.Equals(other.ConsentMode)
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
                if (this.Allowed != null)
                    hash = hash * 59 + this.Allowed.GetHashCode();

                if (this.ConsentMode != null)
                    hash = hash * 59 + this.ConsentMode.GetHashCode();

                return hash;
            }
        }
    }

}
