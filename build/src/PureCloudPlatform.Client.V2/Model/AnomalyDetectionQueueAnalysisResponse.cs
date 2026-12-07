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
    /// AnomalyDetectionQueueAnalysisResponse
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionQueueAnalysisResponse :  IEquatable<AnomalyDetectionQueueAnalysisResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionQueueAnalysisResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionQueueAnalysisResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionQueueAnalysisResponse" /> class.
        /// </summary>
        /// <param name="Id">The globally unique identifier for the object..</param>
        /// <param name="Analyses">Anomaly analysis for each signal (required).</param>
        public AnomalyDetectionQueueAnalysisResponse(string Id = null, List<AnomalyDetectionQueueAnalysis> Analyses = null)
        {
            this.Id = Id;
            this.Analyses = Analyses;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Anomaly analysis for each signal
        /// </summary>
        /// <value>Anomaly analysis for each signal</value>
        [DataMember(Name="analyses", EmitDefaultValue=false)]
        public List<AnomalyDetectionQueueAnalysis> Analyses { get; set; }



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
            sb.Append("class AnomalyDetectionQueueAnalysisResponse {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Analyses: ").Append(Analyses).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionQueueAnalysisResponse);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionQueueAnalysisResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionQueueAnalysisResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionQueueAnalysisResponse other)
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
                    this.Analyses == other.Analyses ||
                    this.Analyses != null &&
                    this.Analyses.SequenceEqual(other.Analyses)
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

                if (this.Analyses != null)
                    hash = hash * 59 + this.Analyses.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
