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
    /// ConversationKnowledgeArticleSuggestionsTopicActiveSentiment
    /// </summary>
    [DataContract]
    public partial class ConversationKnowledgeArticleSuggestionsTopicActiveSentiment :  IEquatable<ConversationKnowledgeArticleSuggestionsTopicActiveSentiment>
    {
        /// <summary>
        /// Gets or Sets Level
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum LevelEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unknown for "UNKNOWN"
            /// </summary>
            [EnumMember(Value = "UNKNOWN")]
            Unknown,
            
            /// <summary>
            /// Enum VeryNegative for "VERY_NEGATIVE"
            /// </summary>
            [EnumMember(Value = "VERY_NEGATIVE")]
            VeryNegative,
            
            /// <summary>
            /// Enum Negative for "NEGATIVE"
            /// </summary>
            [EnumMember(Value = "NEGATIVE")]
            Negative,
            
            /// <summary>
            /// Enum Neutral for "NEUTRAL"
            /// </summary>
            [EnumMember(Value = "NEUTRAL")]
            Neutral,
            
            /// <summary>
            /// Enum Positive for "POSITIVE"
            /// </summary>
            [EnumMember(Value = "POSITIVE")]
            Positive,
            
            /// <summary>
            /// Enum VeryPositive for "VERY_POSITIVE"
            /// </summary>
            [EnumMember(Value = "VERY_POSITIVE")]
            VeryPositive
        }
        /// <summary>
        /// Gets or Sets Level
        /// </summary>
        [DataMember(Name="level", EmitDefaultValue=false)]
        public LevelEnum? Level { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationKnowledgeArticleSuggestionsTopicActiveSentiment" /> class.
        /// </summary>
        /// <param name="Level">Level.</param>
        public ConversationKnowledgeArticleSuggestionsTopicActiveSentiment(LevelEnum? Level = null)
        {
            this.Level = Level;
            
        }
        



        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationKnowledgeArticleSuggestionsTopicActiveSentiment {\n");

            sb.Append("  Level: ").Append(Level).Append("\n");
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
            return this.Equals(obj as ConversationKnowledgeArticleSuggestionsTopicActiveSentiment);
        }

        /// <summary>
        /// Returns true if ConversationKnowledgeArticleSuggestionsTopicActiveSentiment instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationKnowledgeArticleSuggestionsTopicActiveSentiment to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationKnowledgeArticleSuggestionsTopicActiveSentiment other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Level == other.Level ||
                    this.Level != null &&
                    this.Level.Equals(other.Level)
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
                if (this.Level != null)
                    hash = hash * 59 + this.Level.GetHashCode();

                return hash;
            }
        }
    }

}
