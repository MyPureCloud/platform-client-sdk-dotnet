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
    /// AnomalySummary
    /// </summary>
    [DataContract]
    public partial class AnomalySummary :  IEquatable<AnomalySummary>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummary" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalySummary() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummary" /> class.
        /// </summary>
        /// <param name="DateIntervalStart">The start of the time interval for the anomaly summary count, in ISO-8601 format (required).</param>
        /// <param name="DateIntervalEnd">The end of the time interval for the anomaly summary count, in ISO-8601 format (required).</param>
        /// <param name="AnomalyCount">The number of anomalies detected in the time window (required).</param>
        public AnomalySummary(DateTime? DateIntervalStart = null, DateTime? DateIntervalEnd = null, int? AnomalyCount = null)
        {
            this.DateIntervalStart = DateIntervalStart;
            this.DateIntervalEnd = DateIntervalEnd;
            this.AnomalyCount = AnomalyCount;
            
        }
        


        /// <summary>
        /// The start of the time interval for the anomaly summary count, in ISO-8601 format
        /// </summary>
        /// <value>The start of the time interval for the anomaly summary count, in ISO-8601 format</value>
        [DataMember(Name="dateIntervalStart", EmitDefaultValue=false)]
        public DateTime? DateIntervalStart { get; set; }



        /// <summary>
        /// The end of the time interval for the anomaly summary count, in ISO-8601 format
        /// </summary>
        /// <value>The end of the time interval for the anomaly summary count, in ISO-8601 format</value>
        [DataMember(Name="dateIntervalEnd", EmitDefaultValue=false)]
        public DateTime? DateIntervalEnd { get; set; }



        /// <summary>
        /// The number of anomalies detected in the time window
        /// </summary>
        /// <value>The number of anomalies detected in the time window</value>
        [DataMember(Name="anomalyCount", EmitDefaultValue=false)]
        public int? AnomalyCount { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalySummary {\n");

            sb.Append("  DateIntervalStart: ").Append(DateIntervalStart).Append("\n");
            sb.Append("  DateIntervalEnd: ").Append(DateIntervalEnd).Append("\n");
            sb.Append("  AnomalyCount: ").Append(AnomalyCount).Append("\n");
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
            return this.Equals(obj as AnomalySummary);
        }

        /// <summary>
        /// Returns true if AnomalySummary instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalySummary to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalySummary other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DateIntervalStart == other.DateIntervalStart ||
                    this.DateIntervalStart != null &&
                    this.DateIntervalStart.Equals(other.DateIntervalStart)
                ) &&
                (
                    this.DateIntervalEnd == other.DateIntervalEnd ||
                    this.DateIntervalEnd != null &&
                    this.DateIntervalEnd.Equals(other.DateIntervalEnd)
                ) &&
                (
                    this.AnomalyCount == other.AnomalyCount ||
                    this.AnomalyCount != null &&
                    this.AnomalyCount.Equals(other.AnomalyCount)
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
                if (this.DateIntervalStart != null)
                    hash = hash * 59 + this.DateIntervalStart.GetHashCode();

                if (this.DateIntervalEnd != null)
                    hash = hash * 59 + this.DateIntervalEnd.GetHashCode();

                if (this.AnomalyCount != null)
                    hash = hash * 59 + this.AnomalyCount.GetHashCode();

                return hash;
            }
        }
    }

}
