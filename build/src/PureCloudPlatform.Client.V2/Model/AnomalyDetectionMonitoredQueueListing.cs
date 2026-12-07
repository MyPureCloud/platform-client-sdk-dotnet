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
    /// AnomalyDetectionMonitoredQueueListing
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionMonitoredQueueListing :  IEquatable<AnomalyDetectionMonitoredQueueListing>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueueListing" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionMonitoredQueueListing() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueueListing" /> class.
        /// </summary>
        /// <param name="Entities">Entities.</param>
        /// <param name="TotalQueuesMonitored">Total count of queues monitored across all divisions in the organization (required).</param>
        public AnomalyDetectionMonitoredQueueListing(List<AnomalyDetectionMonitoredQueue> Entities = null, int? TotalQueuesMonitored = null)
        {
            this.Entities = Entities;
            this.TotalQueuesMonitored = TotalQueuesMonitored;
            
        }
        


        /// <summary>
        /// Gets or Sets Entities
        /// </summary>
        [DataMember(Name="entities", EmitDefaultValue=false)]
        public List<AnomalyDetectionMonitoredQueue> Entities { get; set; }



        /// <summary>
        /// Total count of queues monitored across all divisions in the organization
        /// </summary>
        /// <value>Total count of queues monitored across all divisions in the organization</value>
        [DataMember(Name="totalQueuesMonitored", EmitDefaultValue=false)]
        public int? TotalQueuesMonitored { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionMonitoredQueueListing {\n");

            sb.Append("  Entities: ").Append(Entities).Append("\n");
            sb.Append("  TotalQueuesMonitored: ").Append(TotalQueuesMonitored).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionMonitoredQueueListing);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionMonitoredQueueListing instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionMonitoredQueueListing to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionMonitoredQueueListing other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Entities == other.Entities ||
                    this.Entities != null &&
                    this.Entities.SequenceEqual(other.Entities)
                ) &&
                (
                    this.TotalQueuesMonitored == other.TotalQueuesMonitored ||
                    this.TotalQueuesMonitored != null &&
                    this.TotalQueuesMonitored.Equals(other.TotalQueuesMonitored)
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
                if (this.Entities != null)
                    hash = hash * 59 + this.Entities.GetHashCode();

                if (this.TotalQueuesMonitored != null)
                    hash = hash * 59 + this.TotalQueuesMonitored.GetHashCode();

                return hash;
            }
        }
    }

}
