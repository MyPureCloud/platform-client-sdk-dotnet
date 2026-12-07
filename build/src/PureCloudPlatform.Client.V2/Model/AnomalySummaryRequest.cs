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
    /// AnomalySummaryRequest
    /// </summary>
    [DataContract]
    public partial class AnomalySummaryRequest :  IEquatable<AnomalySummaryRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummaryRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalySummaryRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummaryRequest" /> class.
        /// </summary>
        /// <param name="Interval">Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss (required).</param>
        /// <param name="Filters">Expresses boolean logical predicates as well as dimensional filters.</param>
        /// <param name="Settings">The summary settings which include the granularity for time window grouping (required).</param>
        public AnomalySummaryRequest(string Interval = null, AnomalyQueryFilters Filters = null, AnomalySummarySettings Settings = null)
        {
            this.Interval = Interval;
            this.Filters = Filters;
            this.Settings = Settings;
            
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
        /// The summary settings which include the granularity for time window grouping
        /// </summary>
        /// <value>The summary settings which include the granularity for time window grouping</value>
        [DataMember(Name="settings", EmitDefaultValue=false)]
        public AnomalySummarySettings Settings { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalySummaryRequest {\n");

            sb.Append("  Interval: ").Append(Interval).Append("\n");
            sb.Append("  Filters: ").Append(Filters).Append("\n");
            sb.Append("  Settings: ").Append(Settings).Append("\n");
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
            return this.Equals(obj as AnomalySummaryRequest);
        }

        /// <summary>
        /// Returns true if AnomalySummaryRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalySummaryRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalySummaryRequest other)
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
                ) &&
                (
                    this.Settings == other.Settings ||
                    this.Settings != null &&
                    this.Settings.Equals(other.Settings)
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

                if (this.Settings != null)
                    hash = hash * 59 + this.Settings.GetHashCode();

                return hash;
            }
        }
    }

}
