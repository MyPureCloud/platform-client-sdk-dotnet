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
    /// AnomalyDetectionMonitoredQueuesUpdateRequest
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionMonitoredQueuesUpdateRequest :  IEquatable<AnomalyDetectionMonitoredQueuesUpdateRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueuesUpdateRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionMonitoredQueuesUpdateRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoredQueuesUpdateRequest" /> class.
        /// </summary>
        /// <param name="Operations">Operations to perform on queue monitoring configuration. Each operation can only be specified a maximum of once (required).</param>
        public AnomalyDetectionMonitoredQueuesUpdateRequest(List<AnomalyDetectionMonitoringQueueOperation> Operations = null)
        {
            this.Operations = Operations;
            
        }
        


        /// <summary>
        /// Operations to perform on queue monitoring configuration. Each operation can only be specified a maximum of once
        /// </summary>
        /// <value>Operations to perform on queue monitoring configuration. Each operation can only be specified a maximum of once</value>
        [DataMember(Name="operations", EmitDefaultValue=false)]
        public List<AnomalyDetectionMonitoringQueueOperation> Operations { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionMonitoredQueuesUpdateRequest {\n");

            sb.Append("  Operations: ").Append(Operations).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionMonitoredQueuesUpdateRequest);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionMonitoredQueuesUpdateRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionMonitoredQueuesUpdateRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionMonitoredQueuesUpdateRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Operations == other.Operations ||
                    this.Operations != null &&
                    this.Operations.SequenceEqual(other.Operations)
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
                if (this.Operations != null)
                    hash = hash * 59 + this.Operations.GetHashCode();

                return hash;
            }
        }
    }

}
