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
    /// AnomalyDetectionMonitoredQueue
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionMonitoredQueue :  IEquatable<AnomalyDetectionMonitoredQueue>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueue" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionMonitoredQueue() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueue" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object..</param>
        /// <param name="OverallAnomalyScore">System-determined numeric value representing how anomalous the queue was when last evaluated. Only present when the queue has been evaluated by the anomaly detection model.</param>
        /// <param name="DateLastEvaluated">The timestamp when the queue was last evaluated for anomalies, in ISO-8601 format. Only present when the queue has been evaluated by the anomaly detection model.</param>
        /// <param name="DateModified">The timestamp when this monitoring configuration was last updated, in ISO-8601 format (required).</param>
        public AnomalyDetectionMonitoredQueue(string Id = null, double? OverallAnomalyScore = null, DateTime? DateLastEvaluated = null, DateTime? DateModified = null)
        {
            this.Id = Id;
            this.OverallAnomalyScore = OverallAnomalyScore;
            this.DateLastEvaluated = DateLastEvaluated;
            this.DateModified = DateModified;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// System-determined numeric value representing how anomalous the queue was when last evaluated. Only present when the queue has been evaluated by the anomaly detection model
        /// </summary>
        /// <value>System-determined numeric value representing how anomalous the queue was when last evaluated. Only present when the queue has been evaluated by the anomaly detection model</value>
        [DataMember(Name="overallAnomalyScore", EmitDefaultValue=false)]
        public double? OverallAnomalyScore { get; set; }



        /// <summary>
        /// The timestamp when the queue was last evaluated for anomalies, in ISO-8601 format. Only present when the queue has been evaluated by the anomaly detection model
        /// </summary>
        /// <value>The timestamp when the queue was last evaluated for anomalies, in ISO-8601 format. Only present when the queue has been evaluated by the anomaly detection model</value>
        [DataMember(Name="dateLastEvaluated", EmitDefaultValue=false)]
        public DateTime? DateLastEvaluated { get; set; }



        /// <summary>
        /// The timestamp when this monitoring configuration was last updated, in ISO-8601 format
        /// </summary>
        /// <value>The timestamp when this monitoring configuration was last updated, in ISO-8601 format</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; set; }



        /// <summary>
        /// The URI for this object
        /// </summary>
        /// <value>The URI for this object</value>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionMonitoredQueue {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  OverallAnomalyScore: ").Append(OverallAnomalyScore).Append("\n");
            sb.Append("  DateLastEvaluated: ").Append(DateLastEvaluated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionMonitoredQueue);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionMonitoredQueue instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionMonitoredQueue to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionMonitoredQueue other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.OverallAnomalyScore == other.OverallAnomalyScore ||
                    this.OverallAnomalyScore != null &&
                    this.OverallAnomalyScore.Equals(other.OverallAnomalyScore)
                ) &&
                (
                    this.DateLastEvaluated == other.DateLastEvaluated ||
                    this.DateLastEvaluated != null &&
                    this.DateLastEvaluated.Equals(other.DateLastEvaluated)
                ) &&
                (
                    this.DateModified == other.DateModified ||
                    this.DateModified != null &&
                    this.DateModified.Equals(other.DateModified)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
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
                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.OverallAnomalyScore != null)
                    hash = hash * 59 + this.OverallAnomalyScore.GetHashCode();

                if (this.DateLastEvaluated != null)
                    hash = hash * 59 + this.DateLastEvaluated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
