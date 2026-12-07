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
    /// Phrase
    /// </summary>
    [DataContract]
    public partial class Phrase :  IEquatable<Phrase>
    {
        /// <summary>
        /// The phrase strictness, default value is null
        /// </summary>
        /// <value>The phrase strictness, default value is null</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum StrictnessEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum NUMBER_1 for 1
            /// </summary>
            [EnumMember(Value = "1")]
            NUMBER_1 = 1,
            
            /// <summary>
            /// Enum NUMBER_55 for 55
            /// </summary>
            [EnumMember(Value = "55")]
            NUMBER_55 = 55,
            
            /// <summary>
            /// Enum NUMBER_65 for 65
            /// </summary>
            [EnumMember(Value = "65")]
            NUMBER_65 = 65,
            
            /// <summary>
            /// Enum NUMBER_72 for 72
            /// </summary>
            [EnumMember(Value = "72")]
            NUMBER_72 = 72,
            
            /// <summary>
            /// Enum NUMBER_85 for 85
            /// </summary>
            [EnumMember(Value = "85")]
            NUMBER_85 = 85,
            
            /// <summary>
            /// Enum NUMBER_90 for 90
            /// </summary>
            [EnumMember(Value = "90")]
            NUMBER_90 = 90
        }
        /// <summary>
        /// The phrase sentiment, default value is Unspecified. Note: Sentiment value for phrases is currently not in use and has no impact to the system.
        /// </summary>
        /// <value>The phrase sentiment, default value is Unspecified. Note: Sentiment value for phrases is currently not in use and has no impact to the system.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum SentimentEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unspecified for "Unspecified"
            /// </summary>
            [EnumMember(Value = "Unspecified")]
            Unspecified,
            
            /// <summary>
            /// Enum Positive for "Positive"
            /// </summary>
            [EnumMember(Value = "Positive")]
            Positive,
            
            /// <summary>
            /// Enum Neutral for "Neutral"
            /// </summary>
            [EnumMember(Value = "Neutral")]
            Neutral,
            
            /// <summary>
            /// Enum Negative for "Negative"
            /// </summary>
            [EnumMember(Value = "Negative")]
            Negative
        }
        /// <summary>
        /// The phrase strictness, default value is null
        /// </summary>
        /// <value>The phrase strictness, default value is null</value>
        [DataMember(Name="strictness", EmitDefaultValue=false)]
        public StrictnessEnum? Strictness { get; set; }
        /// <summary>
        /// The phrase sentiment, default value is Unspecified. Note: Sentiment value for phrases is currently not in use and has no impact to the system.
        /// </summary>
        /// <value>The phrase sentiment, default value is Unspecified. Note: Sentiment value for phrases is currently not in use and has no impact to the system.</value>
        [DataMember(Name="sentiment", EmitDefaultValue=false)]
        public SentimentEnum? Sentiment { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Phrase" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Phrase() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Phrase" /> class.
        /// </summary>
        /// <param name="Text">The phrase text (required).</param>
        /// <param name="Strictness">The phrase strictness, default value is null.</param>
        /// <param name="Sentiment">The phrase sentiment, default value is Unspecified. Note: Sentiment value for phrases is currently not in use and has no impact to the system..</param>
        /// <param name="IsAIGenerated">Indicates whether the phrase is AI generated.</param>
        public Phrase(string Text = null, StrictnessEnum? Strictness = null, SentimentEnum? Sentiment = null, bool? IsAIGenerated = null)
        {
            this.Text = Text;
            this.Strictness = Strictness;
            this.Sentiment = Sentiment;
            this.IsAIGenerated = IsAIGenerated;
            
        }
        


        /// <summary>
        /// The phrase text
        /// </summary>
        /// <value>The phrase text</value>
        [DataMember(Name="text", EmitDefaultValue=false)]
        public string Text { get; set; }







        /// <summary>
        /// Indicates whether the phrase is AI generated
        /// </summary>
        /// <value>Indicates whether the phrase is AI generated</value>
        [DataMember(Name="isAIGenerated", EmitDefaultValue=false)]
        public bool? IsAIGenerated { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Phrase {\n");

            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Strictness: ").Append(Strictness).Append("\n");
            sb.Append("  Sentiment: ").Append(Sentiment).Append("\n");
            sb.Append("  IsAIGenerated: ").Append(IsAIGenerated).Append("\n");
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
            return this.Equals(obj as Phrase);
        }

        /// <summary>
        /// Returns true if Phrase instances are equal
        /// </summary>
        /// <param name="other">Instance of Phrase to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Phrase other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Text == other.Text ||
                    this.Text != null &&
                    this.Text.Equals(other.Text)
                ) &&
                (
                    this.Strictness == other.Strictness ||
                    this.Strictness != null &&
                    this.Strictness.Equals(other.Strictness)
                ) &&
                (
                    this.Sentiment == other.Sentiment ||
                    this.Sentiment != null &&
                    this.Sentiment.Equals(other.Sentiment)
                ) &&
                (
                    this.IsAIGenerated == other.IsAIGenerated ||
                    this.IsAIGenerated != null &&
                    this.IsAIGenerated.Equals(other.IsAIGenerated)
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
                if (this.Text != null)
                    hash = hash * 59 + this.Text.GetHashCode();

                if (this.Strictness != null)
                    hash = hash * 59 + this.Strictness.GetHashCode();

                if (this.Sentiment != null)
                    hash = hash * 59 + this.Sentiment.GetHashCode();

                if (this.IsAIGenerated != null)
                    hash = hash * 59 + this.IsAIGenerated.GetHashCode();

                return hash;
            }
        }
    }

}
