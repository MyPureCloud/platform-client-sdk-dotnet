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
    /// AnomalyFilterRequest
    /// </summary>
    [DataContract]
    public partial class AnomalyFilterRequest :  IEquatable<AnomalyFilterRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyFilterRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyFilterRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyFilterRequest" /> class.
        /// </summary>
        /// <param name="Interval">Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss (required).</param>
        /// <param name="Filters">Expresses boolean logical predicates as well as dimensional filters.</param>
        public AnomalyFilterRequest(string Interval = null, AnomalyQueryFilters Filters = null)
        {
            this.Interval = Interval;
            this.Filters = Filters;
            
        }
        


        /// <summary>
        /// Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss
        /// </summary>
        /// <value>Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss</value>
        [DataMember(Name="interval", EmitDefaultValue=false)]
        public string Interval { get; set; }



        /// <summary>
        /// Expresses boolean logical predicates as well as dimensional filters
        /// </summary>
        /// <value>Expresses boolean logical predicates as well as dimensional filters</value>
        [DataMember(Name="filters", EmitDefaultValue=false)]
        public AnomalyQueryFilters Filters { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyFilterRequest {\n");

            sb.Append("  Interval: ").Append(Interval).Append("\n");
            sb.Append("  Filters: ").Append(Filters).Append("\n");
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
            return this.Equals(obj as AnomalyFilterRequest);
        }

        /// <summary>
        /// Returns true if AnomalyFilterRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyFilterRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyFilterRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Interval == other.Interval ||
                    this.Interval != null &&
                    this.Interval.Equals(other.Interval)
                ) &&
                (
                    this.Filters == other.Filters ||
                    this.Filters != null &&
                    this.Filters.Equals(other.Filters)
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
                if (this.Interval != null)
                    hash = hash * 59 + this.Interval.GetHashCode();

                if (this.Filters != null)
                    hash = hash * 59 + this.Filters.GetHashCode();

                return hash;
            }
        }
    }

}
