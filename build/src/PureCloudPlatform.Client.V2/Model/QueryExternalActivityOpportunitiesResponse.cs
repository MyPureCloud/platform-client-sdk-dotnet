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
    /// QueryExternalActivityOpportunitiesResponse
    /// </summary>
    [DataContract]
    public partial class QueryExternalActivityOpportunitiesResponse :  IEquatable<QueryExternalActivityOpportunitiesResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryExternalActivityOpportunitiesResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected QueryExternalActivityOpportunitiesResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryExternalActivityOpportunitiesResponse" /> class.
        /// </summary>
        /// <param name="ExternalActivities">The external activities and associated opportunity details (required).</param>
        public QueryExternalActivityOpportunitiesResponse(List<QueryExternalActivityOpportunityResult> ExternalActivities = null)
        {
            this.ExternalActivities = ExternalActivities;
            
        }
        


        /// <summary>
        /// The external activities and associated opportunity details
        /// </summary>
        /// <value>The external activities and associated opportunity details</value>
        [DataMember(Name="externalActivities", EmitDefaultValue=false)]
        public List<QueryExternalActivityOpportunityResult> ExternalActivities { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class QueryExternalActivityOpportunitiesResponse {\n");

            sb.Append("  ExternalActivities: ").Append(ExternalActivities).Append("\n");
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
            return this.Equals(obj as QueryExternalActivityOpportunitiesResponse);
        }

        /// <summary>
        /// Returns true if QueryExternalActivityOpportunitiesResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of QueryExternalActivityOpportunitiesResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(QueryExternalActivityOpportunitiesResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ExternalActivities == other.ExternalActivities ||
                    this.ExternalActivities != null &&
                    this.ExternalActivities.SequenceEqual(other.ExternalActivities)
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
                if (this.ExternalActivities != null)
                    hash = hash * 59 + this.ExternalActivities.GetHashCode();

                return hash;
            }
        }
    }

}
