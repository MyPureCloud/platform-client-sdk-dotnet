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
    /// AnomalyEventSummary
    /// </summary>
    [DataContract]
    public partial class AnomalyEventSummary :  IEquatable<AnomalyEventSummary>
    {
        /// <summary>
        /// The media type that was being monitored by the rule that triggred the alert.
        /// </summary>
        /// <value>The media type that was being monitored by the rule that triggred the alert.</value>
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
            /// Enum Voice for "Voice"
            /// </summary>
            [EnumMember(Value = "Voice")]
            Voice,
            
            /// <summary>
            /// Enum Chat for "Chat"
            /// </summary>
            [EnumMember(Value = "Chat")]
            Chat,
            
            /// <summary>
            /// Enum Email for "Email"
            /// </summary>
            [EnumMember(Value = "Email")]
            Email,
            
            /// <summary>
            /// Enum Callback for "Callback"
            /// </summary>
            [EnumMember(Value = "Callback")]
            Callback,
            
            /// <summary>
            /// Enum Message for "Message"
            /// </summary>
            [EnumMember(Value = "Message")]
            Message
        }
        /// <summary>
        /// The value type of the metric monitored in the event.
        /// </summary>
        /// <value>The value type of the metric monitored in the event.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum MetricValueTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Count for "Count"
            /// </summary>
            [EnumMember(Value = "Count")]
            Count,
            
            /// <summary>
            /// Enum Min for "Min"
            /// </summary>
            [EnumMember(Value = "Min")]
            Min,
            
            /// <summary>
            /// Enum Timer for "Timer"
            /// </summary>
            [EnumMember(Value = "Timer")]
            Timer,
            
            /// <summary>
            /// Enum Max for "Max"
            /// </summary>
            [EnumMember(Value = "Max")]
            Max,
            
            /// <summary>
            /// Enum Percentage for "Percentage"
            /// </summary>
            [EnumMember(Value = "Percentage")]
            Percentage,
            
            /// <summary>
            /// Enum Average for "Average"
            /// </summary>
            [EnumMember(Value = "Average")]
            Average,
            
            /// <summary>
            /// Enum Observation for "Observation"
            /// </summary>
            [EnumMember(Value = "Observation")]
            Observation
        }
        /// <summary>
        /// The media type that was being monitored by the rule that triggred the alert.
        /// </summary>
        /// <value>The media type that was being monitored by the rule that triggred the alert.</value>
        [DataMember(Name="mediaType", EmitDefaultValue=false)]
        public MediaTypeEnum? MediaType { get; set; }
        /// <summary>
        /// The value type of the metric monitored in the event.
        /// </summary>
        /// <value>The value type of the metric monitored in the event.</value>
        [DataMember(Name="metricValueType", EmitDefaultValue=false)]
        public MetricValueTypeEnum? MetricValueType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyEventSummary" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyEventSummary() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyEventSummary" /> class.
        /// </summary>
        /// <param name="MetricName">The metric that was being monitored by the rule that triggered the alert. (required).</param>
        /// <param name="QueueName">The queue that was being monitored by the rule that triggered the alert. (required).</param>
        /// <param name="MediaType">The media type that was being monitored by the rule that triggred the alert. (required).</param>
        /// <param name="ExpectedValue">The expected value of the metric. (required).</param>
        /// <param name="ActualValue">The reported value of the metric at the time the alert was triggred. (required).</param>
        /// <param name="AnomalyScore">The reported score at the time the alert was triggered. (required).</param>
        /// <param name="MetricValueType">The value type of the metric monitored in the event. (required).</param>
        public AnomalyEventSummary(string MetricName = null, string QueueName = null, MediaTypeEnum? MediaType = null, double? ExpectedValue = null, double? ActualValue = null, double? AnomalyScore = null, MetricValueTypeEnum? MetricValueType = null)
        {
            this.MetricName = MetricName;
            this.QueueName = QueueName;
            this.MediaType = MediaType;
            this.ExpectedValue = ExpectedValue;
            this.ActualValue = ActualValue;
            this.AnomalyScore = AnomalyScore;
            this.MetricValueType = MetricValueType;
            
        }
        


        /// <summary>
        /// The metric that was being monitored by the rule that triggered the alert.
        /// </summary>
        /// <value>The metric that was being monitored by the rule that triggered the alert.</value>
        [DataMember(Name="metricName", EmitDefaultValue=false)]
        public string MetricName { get; set; }



        /// <summary>
        /// The queue that was being monitored by the rule that triggered the alert.
        /// </summary>
        /// <value>The queue that was being monitored by the rule that triggered the alert.</value>
        [DataMember(Name="queueName", EmitDefaultValue=false)]
        public string QueueName { get; set; }





        /// <summary>
        /// The expected value of the metric.
        /// </summary>
        /// <value>The expected value of the metric.</value>
        [DataMember(Name="expectedValue", EmitDefaultValue=false)]
        public double? ExpectedValue { get; set; }



        /// <summary>
        /// The reported value of the metric at the time the alert was triggred.
        /// </summary>
        /// <value>The reported value of the metric at the time the alert was triggred.</value>
        [DataMember(Name="actualValue", EmitDefaultValue=false)]
        public double? ActualValue { get; set; }



        /// <summary>
        /// The reported score at the time the alert was triggered.
        /// </summary>
        /// <value>The reported score at the time the alert was triggered.</value>
        [DataMember(Name="anomalyScore", EmitDefaultValue=false)]
        public double? AnomalyScore { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyEventSummary {\n");

            sb.Append("  MetricName: ").Append(MetricName).Append("\n");
            sb.Append("  QueueName: ").Append(QueueName).Append("\n");
            sb.Append("  MediaType: ").Append(MediaType).Append("\n");
            sb.Append("  ExpectedValue: ").Append(ExpectedValue).Append("\n");
            sb.Append("  ActualValue: ").Append(ActualValue).Append("\n");
            sb.Append("  AnomalyScore: ").Append(AnomalyScore).Append("\n");
            sb.Append("  MetricValueType: ").Append(MetricValueType).Append("\n");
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
            return this.Equals(obj as AnomalyEventSummary);
        }

        /// <summary>
        /// Returns true if AnomalyEventSummary instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyEventSummary to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyEventSummary other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.MetricName == other.MetricName ||
                    this.MetricName != null &&
                    this.MetricName.Equals(other.MetricName)
                ) &&
                (
                    this.QueueName == other.QueueName ||
                    this.QueueName != null &&
                    this.QueueName.Equals(other.QueueName)
                ) &&
                (
                    this.MediaType == other.MediaType ||
                    this.MediaType != null &&
                    this.MediaType.Equals(other.MediaType)
                ) &&
                (
                    this.ExpectedValue == other.ExpectedValue ||
                    this.ExpectedValue != null &&
                    this.ExpectedValue.Equals(other.ExpectedValue)
                ) &&
                (
                    this.ActualValue == other.ActualValue ||
                    this.ActualValue != null &&
                    this.ActualValue.Equals(other.ActualValue)
                ) &&
                (
                    this.AnomalyScore == other.AnomalyScore ||
                    this.AnomalyScore != null &&
                    this.AnomalyScore.Equals(other.AnomalyScore)
                ) &&
                (
                    this.MetricValueType == other.MetricValueType ||
                    this.MetricValueType != null &&
                    this.MetricValueType.Equals(other.MetricValueType)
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
                if (this.MetricName != null)
                    hash = hash * 59 + this.MetricName.GetHashCode();

                if (this.QueueName != null)
                    hash = hash * 59 + this.QueueName.GetHashCode();

                if (this.MediaType != null)
                    hash = hash * 59 + this.MediaType.GetHashCode();

                if (this.ExpectedValue != null)
                    hash = hash * 59 + this.ExpectedValue.GetHashCode();

                if (this.ActualValue != null)
                    hash = hash * 59 + this.ActualValue.GetHashCode();

                if (this.AnomalyScore != null)
                    hash = hash * 59 + this.AnomalyScore.GetHashCode();

                if (this.MetricValueType != null)
                    hash = hash * 59 + this.MetricValueType.GetHashCode();

                return hash;
            }
        }
    }

}
