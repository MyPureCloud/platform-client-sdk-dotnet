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
    /// SentimentItem
    /// </summary>
    [DataContract]
    public partial class SentimentItem :  IEquatable<SentimentItem>
    {
        /// <summary>
        /// The part of the email the phrase belongs to. Only set for email interactions, null otherwise
        /// </summary>
        /// <value>The part of the email the phrase belongs to. Only set for email interactions, null otherwise</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Body for "Body"
            /// </summary>
            [EnumMember(Value = "Body")]
            Body,
            
            /// <summary>
            /// Enum Subject for "Subject"
            /// </summary>
            [EnumMember(Value = "Subject")]
            Subject
        }
        /// <summary>
        /// The part of the email the phrase belongs to. Only set for email interactions, null otherwise
        /// </summary>
        /// <value>The part of the email the phrase belongs to. Only set for email interactions, null otherwise</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="SentimentItem" /> class.
        /// </summary>
        /// <param name="TranscriptId">The ID of the transcript the phrase belongs to.</param>
        /// <param name="Duration">The duration of the phrase.</param>
        /// <param name="Score">The sentiment score of the phrase.</param>
        /// <param name="Phrase">The phrase text.</param>
        /// <param name="StartTimeMs">The start time of the phrase in milliseconds.</param>
        /// <param name="Offset">The offset of the phrase within the transcript.</param>
        /// <param name="Type">The part of the email the phrase belongs to. Only set for email interactions, null otherwise.</param>
        public SentimentItem(string TranscriptId = null, SentimentItemDuration Duration = null, double? Score = null, string Phrase = null, long? StartTimeMs = null, SentimentItemOffset Offset = null, TypeEnum? Type = null)
        {
            this.TranscriptId = TranscriptId;
            this.Duration = Duration;
            this.Score = Score;
            this.Phrase = Phrase;
            this.StartTimeMs = StartTimeMs;
            this.Offset = Offset;
            this.Type = Type;
            
        }
        


        /// <summary>
        /// The ID of the transcript the phrase belongs to
        /// </summary>
        /// <value>The ID of the transcript the phrase belongs to</value>
        [DataMember(Name="transcriptId", EmitDefaultValue=false)]
        public string TranscriptId { get; set; }



        /// <summary>
        /// The duration of the phrase
        /// </summary>
        /// <value>The duration of the phrase</value>
        [DataMember(Name="duration", EmitDefaultValue=false)]
        public SentimentItemDuration Duration { get; set; }



        /// <summary>
        /// The sentiment score of the phrase
        /// </summary>
        /// <value>The sentiment score of the phrase</value>
        [DataMember(Name="score", EmitDefaultValue=false)]
        public double? Score { get; set; }



        /// <summary>
        /// The phrase text
        /// </summary>
        /// <value>The phrase text</value>
        [DataMember(Name="phrase", EmitDefaultValue=false)]
        public string Phrase { get; set; }



        /// <summary>
        /// The start time of the phrase in milliseconds
        /// </summary>
        /// <value>The start time of the phrase in milliseconds</value>
        [DataMember(Name="startTimeMs", EmitDefaultValue=false)]
        public long? StartTimeMs { get; set; }



        /// <summary>
        /// The offset of the phrase within the transcript
        /// </summary>
        /// <value>The offset of the phrase within the transcript</value>
        [DataMember(Name="offset", EmitDefaultValue=false)]
        public SentimentItemOffset Offset { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SentimentItem {\n");

            sb.Append("  TranscriptId: ").Append(TranscriptId).Append("\n");
            sb.Append("  Duration: ").Append(Duration).Append("\n");
            sb.Append("  Score: ").Append(Score).Append("\n");
            sb.Append("  Phrase: ").Append(Phrase).Append("\n");
            sb.Append("  StartTimeMs: ").Append(StartTimeMs).Append("\n");
            sb.Append("  Offset: ").Append(Offset).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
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
            return this.Equals(obj as SentimentItem);
        }

        /// <summary>
        /// Returns true if SentimentItem instances are equal
        /// </summary>
        /// <param name="other">Instance of SentimentItem to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SentimentItem other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.TranscriptId == other.TranscriptId ||
                    this.TranscriptId != null &&
                    this.TranscriptId.Equals(other.TranscriptId)
                ) &&
                (
                    this.Duration == other.Duration ||
                    this.Duration != null &&
                    this.Duration.Equals(other.Duration)
                ) &&
                (
                    this.Score == other.Score ||
                    this.Score != null &&
                    this.Score.Equals(other.Score)
                ) &&
                (
                    this.Phrase == other.Phrase ||
                    this.Phrase != null &&
                    this.Phrase.Equals(other.Phrase)
                ) &&
                (
                    this.StartTimeMs == other.StartTimeMs ||
                    this.StartTimeMs != null &&
                    this.StartTimeMs.Equals(other.StartTimeMs)
                ) &&
                (
                    this.Offset == other.Offset ||
                    this.Offset != null &&
                    this.Offset.Equals(other.Offset)
                ) &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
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
                if (this.TranscriptId != null)
                    hash = hash * 59 + this.TranscriptId.GetHashCode();

                if (this.Duration != null)
                    hash = hash * 59 + this.Duration.GetHashCode();

                if (this.Score != null)
                    hash = hash * 59 + this.Score.GetHashCode();

                if (this.Phrase != null)
                    hash = hash * 59 + this.Phrase.GetHashCode();

                if (this.StartTimeMs != null)
                    hash = hash * 59 + this.StartTimeMs.GetHashCode();

                if (this.Offset != null)
                    hash = hash * 59 + this.Offset.GetHashCode();

                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                return hash;
            }
        }
    }

}
