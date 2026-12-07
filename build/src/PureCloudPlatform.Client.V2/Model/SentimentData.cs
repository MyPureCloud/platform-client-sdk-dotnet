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
    /// SentimentData
    /// </summary>
    [DataContract]
    public partial class SentimentData :  IEquatable<SentimentData>
    {
        /// <summary>
        /// The classification of the sentiment trend
        /// </summary>
        /// <value>The classification of the sentiment trend</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TrendClassEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Notcalculated for "NotCalculated"
            /// </summary>
            [EnumMember(Value = "NotCalculated")]
            Notcalculated,
            
            /// <summary>
            /// Enum Declining for "Declining"
            /// </summary>
            [EnumMember(Value = "Declining")]
            Declining,
            
            /// <summary>
            /// Enum Slightlydeclining for "SlightlyDeclining"
            /// </summary>
            [EnumMember(Value = "SlightlyDeclining")]
            Slightlydeclining,
            
            /// <summary>
            /// Enum Nochange for "NoChange"
            /// </summary>
            [EnumMember(Value = "NoChange")]
            Nochange,
            
            /// <summary>
            /// Enum Slightlyimproving for "SlightlyImproving"
            /// </summary>
            [EnumMember(Value = "SlightlyImproving")]
            Slightlyimproving,
            
            /// <summary>
            /// Enum Improving for "Improving"
            /// </summary>
            [EnumMember(Value = "Improving")]
            Improving
        }
        /// <summary>
        /// The media type of the conversation
        /// </summary>
        /// <value>The media type of the conversation</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MediaTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown,
            
            /// <summary>
            /// Enum Message for "Message"
            /// </summary>
            [EnumMember(Value = "Message")]
            Message,
            
            /// <summary>
            /// Enum Call for "Call"
            /// </summary>
            [EnumMember(Value = "Call")]
            Call,
            
            /// <summary>
            /// Enum Email for "Email"
            /// </summary>
            [EnumMember(Value = "Email")]
            Email,
            
            /// <summary>
            /// Enum Chat for "Chat"
            /// </summary>
            [EnumMember(Value = "Chat")]
            Chat
        }
        /// <summary>
        /// The classification of the sentiment trend
        /// </summary>
        /// <value>The classification of the sentiment trend</value>
        [DataMember(Name="trendClass", EmitDefaultValue=false)]
        public TrendClassEnum? TrendClass { get; set; }
        /// <summary>
        /// The media type of the conversation
        /// </summary>
        /// <value>The media type of the conversation</value>
        [DataMember(Name="mediaType", EmitDefaultValue=false)]
        public MediaTypeEnum? MediaType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="SentimentData" /> class.
        /// </summary>
        /// <param name="Insights">The sentiment insights extracted from the conversation.</param>
        /// <param name="Sentiments">The sentiment of each customer phrase in the conversation.</param>
        /// <param name="Score">The overall sentiment score of the conversation.</param>
        /// <param name="Trend">The sentiment trend of the conversation.</param>
        /// <param name="TrendClass">The classification of the sentiment trend.</param>
        /// <param name="MediaType">The media type of the conversation.</param>
        public SentimentData(SentimentInsights Insights = null, List<SentimentItem> Sentiments = null, double? Score = null, double? Trend = null, TrendClassEnum? TrendClass = null, MediaTypeEnum? MediaType = null)
        {
            this.Insights = Insights;
            this.Sentiments = Sentiments;
            this.Score = Score;
            this.Trend = Trend;
            this.TrendClass = TrendClass;
            this.MediaType = MediaType;
            
        }
        


        /// <summary>
        /// The sentiment insights extracted from the conversation
        /// </summary>
        /// <value>The sentiment insights extracted from the conversation</value>
        [DataMember(Name="insights", EmitDefaultValue=false)]
        public SentimentInsights Insights { get; set; }



        /// <summary>
        /// The sentiment of each customer phrase in the conversation
        /// </summary>
        /// <value>The sentiment of each customer phrase in the conversation</value>
        [DataMember(Name="sentiments", EmitDefaultValue=false)]
        public List<SentimentItem> Sentiments { get; set; }



        /// <summary>
        /// The overall sentiment score of the conversation
        /// </summary>
        /// <value>The overall sentiment score of the conversation</value>
        [DataMember(Name="score", EmitDefaultValue=false)]
        public double? Score { get; set; }



        /// <summary>
        /// The sentiment trend of the conversation
        /// </summary>
        /// <value>The sentiment trend of the conversation</value>
        [DataMember(Name="trend", EmitDefaultValue=false)]
        public double? Trend { get; set; }






        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SentimentData {\n");

            sb.Append("  Insights: ").Append(Insights).Append("\n");
            sb.Append("  Sentiments: ").Append(Sentiments).Append("\n");
            sb.Append("  Score: ").Append(Score).Append("\n");
            sb.Append("  Trend: ").Append(Trend).Append("\n");
            sb.Append("  TrendClass: ").Append(TrendClass).Append("\n");
            sb.Append("  MediaType: ").Append(MediaType).Append("\n");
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
            return this.Equals(obj as SentimentData);
        }

        /// <summary>
        /// Returns true if SentimentData instances are equal
        /// </summary>
        /// <param name="other">Instance of SentimentData to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(SentimentData other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Insights == other.Insights ||
                    this.Insights != null &&
                    this.Insights.Equals(other.Insights)
                ) &&
                (
                    this.Sentiments == other.Sentiments ||
                    this.Sentiments != null &&
                    this.Sentiments.SequenceEqual(other.Sentiments)
                ) &&
                (
                    this.Score == other.Score ||
                    this.Score != null &&
                    this.Score.Equals(other.Score)
                ) &&
                (
                    this.Trend == other.Trend ||
                    this.Trend != null &&
                    this.Trend.Equals(other.Trend)
                ) &&
                (
                    this.TrendClass == other.TrendClass ||
                    this.TrendClass != null &&
                    this.TrendClass.Equals(other.TrendClass)
                ) &&
                (
                    this.MediaType == other.MediaType ||
                    this.MediaType != null &&
                    this.MediaType.Equals(other.MediaType)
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
                if (this.Insights != null)
                    hash = hash * 59 + this.Insights.GetHashCode();

                if (this.Sentiments != null)
                    hash = hash * 59 + this.Sentiments.GetHashCode();

                if (this.Score != null)
                    hash = hash * 59 + this.Score.GetHashCode();

                if (this.Trend != null)
                    hash = hash * 59 + this.Trend.GetHashCode();

                if (this.TrendClass != null)
                    hash = hash * 59 + this.TrendClass.GetHashCode();

                if (this.MediaType != null)
                    hash = hash * 59 + this.MediaType.GetHashCode();

                return hash;
            }
        }
    }

}
