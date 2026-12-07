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
    /// AnomalySummaryResponse
    /// </summary>
    [DataContract]
    public partial class AnomalySummaryResponse :  IEquatable<AnomalySummaryResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummaryResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalySummaryResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalySummaryResponse" /> class.
        /// </summary>
        /// <param name="Interval">Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss (required).</param>
        /// <param name="TimeZone">The time zone identifier for the organization, in IANA format (required).</param>
        /// <param name="Summaries">The summarized anomaly count for each time window (required).</param>
        public AnomalySummaryResponse(string Interval = null, string TimeZone = null, List<AnomalySummary> Summaries = null)
        {
            this.Interval = Interval;
            this.TimeZone = TimeZone;
            this.Summaries = Summaries;
            
        }
        


        /// <summary>
        /// Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss
        /// </summary>
        /// <value>Specifies the date and time range of data being queried. Intervals are represented as an ISO-8601 string. For example: YYYY-MM-DDThh:mm:ss/YYYY-MM-DDThh:mm:ss</value>
        [DataMember(Name="interval", EmitDefaultValue=false)]
        public string Interval { get; set; }



        /// <summary>
        /// The time zone identifier for the organization, in IANA format
        /// </summary>
        /// <value>The time zone identifier for the organization, in IANA format</value>
        [DataMember(Name="timeZone", EmitDefaultValue=false)]
        public string TimeZone { get; set; }



        /// <summary>
        /// The summarized anomaly count for each time window
        /// </summary>
        /// <value>The summarized anomaly count for each time window</value>
        [DataMember(Name="summaries", EmitDefaultValue=false)]
        public List<AnomalySummary> Summaries { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalySummaryResponse {\n");

            sb.Append("  Interval: ").Append(Interval).Append("\n");
            sb.Append("  TimeZone: ").Append(TimeZone).Append("\n");
            sb.Append("  Summaries: ").Append(Summaries).Append("\n");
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
            return this.Equals(obj as AnomalySummaryResponse);
        }

        /// <summary>
        /// Returns true if AnomalySummaryResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalySummaryResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalySummaryResponse other)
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
                    this.TimeZone == other.TimeZone ||
                    this.TimeZone != null &&
                    this.TimeZone.Equals(other.TimeZone)
                ) &&
                (
                    this.Summaries == other.Summaries ||
                    this.Summaries != null &&
                    this.Summaries.SequenceEqual(other.Summaries)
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

                if (this.TimeZone != null)
                    hash = hash * 59 + this.TimeZone.GetHashCode();

                if (this.Summaries != null)
                    hash = hash * 59 + this.Summaries.GetHashCode();

                return hash;
            }
        }
    }

}
