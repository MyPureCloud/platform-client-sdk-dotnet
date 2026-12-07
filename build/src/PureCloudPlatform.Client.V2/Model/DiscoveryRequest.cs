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
    /// DiscoveryRequest
    /// </summary>
    [DataContract]
    public partial class DiscoveryRequest :  IEquatable<DiscoveryRequest>
    {
        /// <summary>
        /// Gets or Sets MediaTypes
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MediaTypesEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Call for "Call"
            /// </summary>
            [EnumMember(Value = "Call")]
            Call,
            
            /// <summary>
            /// Enum Message for "Message"
            /// </summary>
            [EnumMember(Value = "Message")]
            Message
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveryRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DiscoveryRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoveryRequest" /> class.
        /// </summary>
        /// <param name="Language">The language code for the discovery job. (required).</param>
        /// <param name="DateStart">The start date for the discovery job in ISO 8601 format. (required).</param>
        /// <param name="DateEnd">The end date for the discovery job in ISO 8601 format. (required).</param>
        /// <param name="QueueId">The queue ID to include in the discovery job. (required).</param>
        /// <param name="MediaTypes">The media types to include in the discovery job. (required).</param>
        public DiscoveryRequest(string Language = null, DateTime? DateStart = null, DateTime? DateEnd = null, string QueueId = null, List<MediaTypesEnum> MediaTypes = null)
        {
            this.Language = Language;
            this.DateStart = DateStart;
            this.DateEnd = DateEnd;
            this.QueueId = QueueId;
            this.MediaTypes = MediaTypes;
            
        }
        


        /// <summary>
        /// The language code for the discovery job.
        /// </summary>
        /// <value>The language code for the discovery job.</value>
        [DataMember(Name="language", EmitDefaultValue=false)]
        public string Language { get; set; }



        /// <summary>
        /// The start date for the discovery job in ISO 8601 format.
        /// </summary>
        /// <value>The start date for the discovery job in ISO 8601 format.</value>
        [DataMember(Name="dateStart", EmitDefaultValue=false)]
        public DateTime? DateStart { get; set; }



        /// <summary>
        /// The end date for the discovery job in ISO 8601 format.
        /// </summary>
        /// <value>The end date for the discovery job in ISO 8601 format.</value>
        [DataMember(Name="dateEnd", EmitDefaultValue=false)]
        public DateTime? DateEnd { get; set; }



        /// <summary>
        /// The queue ID to include in the discovery job.
        /// </summary>
        /// <value>The queue ID to include in the discovery job.</value>
        [DataMember(Name="queueId", EmitDefaultValue=false)]
        public string QueueId { get; set; }



        /// <summary>
        /// The media types to include in the discovery job.
        /// </summary>
        /// <value>The media types to include in the discovery job.</value>
        [DataMember(Name="mediaTypes", EmitDefaultValue=false)]
        public List<MediaTypesEnum> MediaTypes { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DiscoveryRequest {\n");

            sb.Append("  Language: ").Append(Language).Append("\n");
            sb.Append("  DateStart: ").Append(DateStart).Append("\n");
            sb.Append("  DateEnd: ").Append(DateEnd).Append("\n");
            sb.Append("  QueueId: ").Append(QueueId).Append("\n");
            sb.Append("  MediaTypes: ").Append(MediaTypes).Append("\n");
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
            return this.Equals(obj as DiscoveryRequest);
        }

        /// <summary>
        /// Returns true if DiscoveryRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of DiscoveryRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(DiscoveryRequest other)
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
                    this.DateStart == other.DateStart ||
                    this.DateStart != null &&
                    this.DateStart.Equals(other.DateStart)
                ) &&
                (
                    this.DateEnd == other.DateEnd ||
                    this.DateEnd != null &&
                    this.DateEnd.Equals(other.DateEnd)
                ) &&
                (
                    this.QueueId == other.QueueId ||
                    this.QueueId != null &&
                    this.QueueId.Equals(other.QueueId)
                ) &&
                (
                    this.MediaTypes == other.MediaTypes ||
                    this.MediaTypes != null &&
                    this.MediaTypes.SequenceEqual(other.MediaTypes)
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

                if (this.DateStart != null)
                    hash = hash * 59 + this.DateStart.GetHashCode();

                if (this.DateEnd != null)
                    hash = hash * 59 + this.DateEnd.GetHashCode();

                if (this.QueueId != null)
                    hash = hash * 59 + this.QueueId.GetHashCode();

                if (this.MediaTypes != null)
                    hash = hash * 59 + this.MediaTypes.GetHashCode();

                return hash;
            }
        }
    }

}
