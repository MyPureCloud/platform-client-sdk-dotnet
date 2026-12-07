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
    /// QueryTimeOffLimitValuesForGranularityRequest
    /// </summary>
    [DataContract]
    public partial class QueryTimeOffLimitValuesForGranularityRequest :  IEquatable<QueryTimeOffLimitValuesForGranularityRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryTimeOffLimitValuesForGranularityRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected QueryTimeOffLimitValuesForGranularityRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryTimeOffLimitValuesForGranularityRequest" /> class.
        /// </summary>
        /// <param name="DateRanges">The date range to return time off limit, allocated and waitlisted minutes. Maximum allowed number of days in range in 366 (required).</param>
        public QueryTimeOffLimitValuesForGranularityRequest(List<LocalDateRange> DateRanges = null)
        {
            this.DateRanges = DateRanges;
            
        }
        


        /// <summary>
        /// The date range to return time off limit, allocated and waitlisted minutes. Maximum allowed number of days in range in 366
        /// </summary>
        /// <value>The date range to return time off limit, allocated and waitlisted minutes. Maximum allowed number of days in range in 366</value>
        [DataMember(Name="dateRanges", EmitDefaultValue=false)]
        public List<LocalDateRange> DateRanges { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class QueryTimeOffLimitValuesForGranularityRequest {\n");

            sb.Append("  DateRanges: ").Append(DateRanges).Append("\n");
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
            return this.Equals(obj as QueryTimeOffLimitValuesForGranularityRequest);
        }

        /// <summary>
        /// Returns true if QueryTimeOffLimitValuesForGranularityRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of QueryTimeOffLimitValuesForGranularityRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(QueryTimeOffLimitValuesForGranularityRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DateRanges == other.DateRanges ||
                    this.DateRanges != null &&
                    this.DateRanges.SequenceEqual(other.DateRanges)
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
                if (this.DateRanges != null)
                    hash = hash * 59 + this.DateRanges.GetHashCode();

                return hash;
            }
        }
    }

}
