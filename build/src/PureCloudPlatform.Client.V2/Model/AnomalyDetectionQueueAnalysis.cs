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
    /// AnomalyDetectionQueueAnalysis
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionQueueAnalysis :  IEquatable<AnomalyDetectionQueueAnalysis>
    {
        /// <summary>
        /// The media type that was analyzed
        /// </summary>
        /// <value>The media type that was analyzed</value>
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
            /// Enum Email for "Email"
            /// </summary>
            [EnumMember(Value = "Email")]
            Email,
            
            /// <summary>
            /// Enum Message for "Message"
            /// </summary>
            [EnumMember(Value = "Message")]
            Message,
            
            /// <summary>
            /// Enum Voice for "Voice"
            /// </summary>
            [EnumMember(Value = "Voice")]
            Voice
        }
        /// <summary>
        /// When specified, indicates issues with the anomaly detection analysis
        /// </summary>
        /// <value>When specified, indicates issues with the anomaly detection analysis</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum AnalysisCodeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Modelingfailed for "ModelingFailed"
            /// </summary>
            [EnumMember(Value = "ModelingFailed")]
            Modelingfailed,
            
            /// <summary>
            /// Enum Sparsitycheckfailed for "SparsityCheckFailed"
            /// </summary>
            [EnumMember(Value = "SparsityCheckFailed")]
            Sparsitycheckfailed
        }
        /// <summary>
        /// The media type that was analyzed
        /// </summary>
        /// <value>The media type that was analyzed</value>
        [DataMember(Name="mediaType", EmitDefaultValue=false)]
        public MediaTypeEnum? MediaType { get; set; }
        /// <summary>
        /// When specified, indicates issues with the anomaly detection analysis
        /// </summary>
        /// <value>When specified, indicates issues with the anomaly detection analysis</value>
        [DataMember(Name="analysisCode", EmitDefaultValue=false)]
        public AnalysisCodeEnum? AnalysisCode { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionQueueAnalysis" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionQueueAnalysis() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionQueueAnalysis" /> class.
        /// </summary>
        /// <param name="Metric">The name of the metric for which analysis was performed (required).</param>
        /// <param name="MediaType">The media type that was analyzed (required).</param>
        /// <param name="DateLastUpdated">The timestamp when the model was last updated, in ISO-8601 format (required).</param>
        /// <param name="AnalysisCode">When specified, indicates issues with the anomaly detection analysis.</param>
        /// <param name="TimeIntervalData">The time interval data with forecasted bounds. Not populated when analysisCode indicates an issue with the analysis.</param>
        public AnomalyDetectionQueueAnalysis(string Metric = null, MediaTypeEnum? MediaType = null, DateTime? DateLastUpdated = null, AnalysisCodeEnum? AnalysisCode = null, List<AnomalyDetectionTimeIntervalData> TimeIntervalData = null)
        {
            this.Metric = Metric;
            this.MediaType = MediaType;
            this.DateLastUpdated = DateLastUpdated;
            this.AnalysisCode = AnalysisCode;
            this.TimeIntervalData = TimeIntervalData;
            
        }
        


        /// <summary>
        /// The name of the metric for which analysis was performed
        /// </summary>
        /// <value>The name of the metric for which analysis was performed</value>
        [DataMember(Name="metric", EmitDefaultValue=false)]
        public string Metric { get; set; }





        /// <summary>
        /// The timestamp when the model was last updated, in ISO-8601 format
        /// </summary>
        /// <value>The timestamp when the model was last updated, in ISO-8601 format</value>
        [DataMember(Name="dateLastUpdated", EmitDefaultValue=false)]
        public DateTime? DateLastUpdated { get; set; }





        /// <summary>
        /// The time interval data with forecasted bounds. Not populated when analysisCode indicates an issue with the analysis
        /// </summary>
        /// <value>The time interval data with forecasted bounds. Not populated when analysisCode indicates an issue with the analysis</value>
        [DataMember(Name="timeIntervalData", EmitDefaultValue=false)]
        public List<AnomalyDetectionTimeIntervalData> TimeIntervalData { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionQueueAnalysis {\n");

            sb.Append("  Metric: ").Append(Metric).Append("\n");
            sb.Append("  MediaType: ").Append(MediaType).Append("\n");
            sb.Append("  DateLastUpdated: ").Append(DateLastUpdated).Append("\n");
            sb.Append("  AnalysisCode: ").Append(AnalysisCode).Append("\n");
            sb.Append("  TimeIntervalData: ").Append(TimeIntervalData).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionQueueAnalysis);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionQueueAnalysis instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionQueueAnalysis to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionQueueAnalysis other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Metric == other.Metric ||
                    this.Metric != null &&
                    this.Metric.Equals(other.Metric)
                ) &&
                (
                    this.MediaType == other.MediaType ||
                    this.MediaType != null &&
                    this.MediaType.Equals(other.MediaType)
                ) &&
                (
                    this.DateLastUpdated == other.DateLastUpdated ||
                    this.DateLastUpdated != null &&
                    this.DateLastUpdated.Equals(other.DateLastUpdated)
                ) &&
                (
                    this.AnalysisCode == other.AnalysisCode ||
                    this.AnalysisCode != null &&
                    this.AnalysisCode.Equals(other.AnalysisCode)
                ) &&
                (
                    this.TimeIntervalData == other.TimeIntervalData ||
                    this.TimeIntervalData != null &&
                    this.TimeIntervalData.SequenceEqual(other.TimeIntervalData)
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
                if (this.Metric != null)
                    hash = hash * 59 + this.Metric.GetHashCode();

                if (this.MediaType != null)
                    hash = hash * 59 + this.MediaType.GetHashCode();

                if (this.DateLastUpdated != null)
                    hash = hash * 59 + this.DateLastUpdated.GetHashCode();

                if (this.AnalysisCode != null)
                    hash = hash * 59 + this.AnalysisCode.GetHashCode();

                if (this.TimeIntervalData != null)
                    hash = hash * 59 + this.TimeIntervalData.GetHashCode();

                return hash;
            }
        }
    }

}
