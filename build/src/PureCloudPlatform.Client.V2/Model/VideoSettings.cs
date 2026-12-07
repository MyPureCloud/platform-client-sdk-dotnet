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
    /// The settings to enable video chat
    /// </summary>
    [DataContract]
    public partial class VideoSettings :  IEquatable<VideoSettings>
    {
        /// <summary>
        /// Gets or Sets Channels
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ChannelsEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Webmessaging for "Webmessaging"
            /// </summary>
            [EnumMember(Value = "Webmessaging")]
            Webmessaging,
            
            /// <summary>
            /// Enum Voice for "Voice"
            /// </summary>
            [EnumMember(Value = "Voice")]
            Voice
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="VideoSettings" /> class.
        /// </summary>
        /// <param name="Enabled">whether or not video is enabled.</param>
        /// <param name="Channels">The channels on which video chat is available.</param>
        /// <param name="Agent">Video Settings for agent.</param>
        /// <param name="User">Video Settings for user.</param>
        /// <param name="Recording">Video chat recording and customer consent settings.</param>
        public VideoSettings(bool? Enabled = null, List<ChannelsEnum> Channels = null, AgentVideoSettings Agent = null, UserVideoSettings User = null, VideoRecordingSettings Recording = null)
        {
            this.Enabled = Enabled;
            this.Channels = Channels;
            this.Agent = Agent;
            this.User = User;
            this.Recording = Recording;
            
        }
        


        /// <summary>
        /// whether or not video is enabled
        /// </summary>
        /// <value>whether or not video is enabled</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// The channels on which video chat is available
        /// </summary>
        /// <value>The channels on which video chat is available</value>
        [DataMember(Name="channels", EmitDefaultValue=false)]
        public List<ChannelsEnum> Channels { get; set; }



        /// <summary>
        /// Video Settings for agent
        /// </summary>
        /// <value>Video Settings for agent</value>
        [DataMember(Name="agent", EmitDefaultValue=false)]
        public AgentVideoSettings Agent { get; set; }



        /// <summary>
        /// Video Settings for user
        /// </summary>
        /// <value>Video Settings for user</value>
        [DataMember(Name="user", EmitDefaultValue=false)]
        public UserVideoSettings User { get; set; }



        /// <summary>
        /// Video chat recording and customer consent settings
        /// </summary>
        /// <value>Video chat recording and customer consent settings</value>
        [DataMember(Name="recording", EmitDefaultValue=false)]
        public VideoRecordingSettings Recording { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class VideoSettings {\n");

            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  Channels: ").Append(Channels).Append("\n");
            sb.Append("  Agent: ").Append(Agent).Append("\n");
            sb.Append("  User: ").Append(User).Append("\n");
            sb.Append("  Recording: ").Append(Recording).Append("\n");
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
            return this.Equals(obj as VideoSettings);
        }

        /// <summary>
        /// Returns true if VideoSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of VideoSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(VideoSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
                ) &&
                (
                    this.Channels == other.Channels ||
                    this.Channels != null &&
                    this.Channels.SequenceEqual(other.Channels)
                ) &&
                (
                    this.Agent == other.Agent ||
                    this.Agent != null &&
                    this.Agent.Equals(other.Agent)
                ) &&
                (
                    this.User == other.User ||
                    this.User != null &&
                    this.User.Equals(other.User)
                ) &&
                (
                    this.Recording == other.Recording ||
                    this.Recording != null &&
                    this.Recording.Equals(other.Recording)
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
                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                if (this.Channels != null)
                    hash = hash * 59 + this.Channels.GetHashCode();

                if (this.Agent != null)
                    hash = hash * 59 + this.Agent.GetHashCode();

                if (this.User != null)
                    hash = hash * 59 + this.User.GetHashCode();

                if (this.Recording != null)
                    hash = hash * 59 + this.Recording.GetHashCode();

                return hash;
            }
        }
    }

}
