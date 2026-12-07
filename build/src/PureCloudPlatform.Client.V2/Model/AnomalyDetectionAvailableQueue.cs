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
    /// AnomalyDetectionAvailableQueue
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionAvailableQueue :  IEquatable<AnomalyDetectionAvailableQueue>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionAvailableQueue" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionAvailableQueue() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionAvailableQueue" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object..</param>
        /// <param name="AverageInteractionsPerDay">Average number of interactions offered per day for this queue over the past 90 days, rounded to the nearest whole number (required).</param>
        /// <param name="Allowed">Indicates whether the queue is eligible for anomaly detection monitoring (required).</param>
        public AnomalyDetectionAvailableQueue(string Id = null, int? AverageInteractionsPerDay = null, bool? Allowed = null)
        {
            this.Id = Id;
            this.AverageInteractionsPerDay = AverageInteractionsPerDay;
            this.Allowed = Allowed;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Average number of interactions offered per day for this queue over the past 90 days, rounded to the nearest whole number
        /// </summary>
        /// <value>Average number of interactions offered per day for this queue over the past 90 days, rounded to the nearest whole number</value>
        [DataMember(Name="averageInteractionsPerDay", EmitDefaultValue=false)]
        public int? AverageInteractionsPerDay { get; set; }



        /// <summary>
        /// Indicates whether the queue is eligible for anomaly detection monitoring
        /// </summary>
        /// <value>Indicates whether the queue is eligible for anomaly detection monitoring</value>
        [DataMember(Name="allowed", EmitDefaultValue=false)]
        public bool? Allowed { get; set; }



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
            sb.Append("class AnomalyDetectionAvailableQueue {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  AverageInteractionsPerDay: ").Append(AverageInteractionsPerDay).Append("\n");
            sb.Append("  Allowed: ").Append(Allowed).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionAvailableQueue);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionAvailableQueue instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionAvailableQueue to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionAvailableQueue other)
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
                    this.AverageInteractionsPerDay == other.AverageInteractionsPerDay ||
                    this.AverageInteractionsPerDay != null &&
                    this.AverageInteractionsPerDay.Equals(other.AverageInteractionsPerDay)
                ) &&
                (
                    this.Allowed == other.Allowed ||
                    this.Allowed != null &&
                    this.Allowed.Equals(other.Allowed)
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

                if (this.AverageInteractionsPerDay != null)
                    hash = hash * 59 + this.AverageInteractionsPerDay.GetHashCode();

                if (this.Allowed != null)
                    hash = hash * 59 + this.Allowed.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
