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
    /// QueueAnomalyUpdateRequest
    /// </summary>
    [DataContract]
    public partial class QueueAnomalyUpdateRequest :  IEquatable<QueueAnomalyUpdateRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="QueueAnomalyUpdateRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected QueueAnomalyUpdateRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="QueueAnomalyUpdateRequest" /> class.
        /// </summary>
        /// <param name="FalsePositive">Indicates whether the anomaly has been flagged as a false positive (required).</param>
        public QueueAnomalyUpdateRequest(bool? FalsePositive = null)
        {
            this.FalsePositive = FalsePositive;
            
        }
        


        /// <summary>
        /// Indicates whether the anomaly has been flagged as a false positive
        /// </summary>
        /// <value>Indicates whether the anomaly has been flagged as a false positive</value>
        [DataMember(Name="falsePositive", EmitDefaultValue=false)]
        public bool? FalsePositive { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class QueueAnomalyUpdateRequest {\n");

            sb.Append("  FalsePositive: ").Append(FalsePositive).Append("\n");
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
            return this.Equals(obj as QueueAnomalyUpdateRequest);
        }

        /// <summary>
        /// Returns true if QueueAnomalyUpdateRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of QueueAnomalyUpdateRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(QueueAnomalyUpdateRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FalsePositive == other.FalsePositive ||
                    this.FalsePositive != null &&
                    this.FalsePositive.Equals(other.FalsePositive)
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
                if (this.FalsePositive != null)
                    hash = hash * 59 + this.FalsePositive.GetHashCode();

                return hash;
            }
        }
    }

}
