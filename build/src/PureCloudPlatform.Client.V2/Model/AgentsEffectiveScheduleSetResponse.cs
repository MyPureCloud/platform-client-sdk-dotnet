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
    /// AgentsEffectiveScheduleSetResponse
    /// </summary>
    [DataContract]
    public partial class AgentsEffectiveScheduleSetResponse :  IEquatable<AgentsEffectiveScheduleSetResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsEffectiveScheduleSetResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgentsEffectiveScheduleSetResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsEffectiveScheduleSetResponse" /> class.
        /// </summary>
        /// <param name="EffectiveBids">Bids that are effective from the startDate until the weekCount (required).</param>
        public AgentsEffectiveScheduleSetResponse(List<AgentEffectiveBid> EffectiveBids = null)
        {
            this.EffectiveBids = EffectiveBids;
            
        }
        


        /// <summary>
        /// Bids that are effective from the startDate until the weekCount
        /// </summary>
        /// <value>Bids that are effective from the startDate until the weekCount</value>
        [DataMember(Name="effectiveBids", EmitDefaultValue=false)]
        public List<AgentEffectiveBid> EffectiveBids { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgentsEffectiveScheduleSetResponse {\n");

            sb.Append("  EffectiveBids: ").Append(EffectiveBids).Append("\n");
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
            return this.Equals(obj as AgentsEffectiveScheduleSetResponse);
        }

        /// <summary>
        /// Returns true if AgentsEffectiveScheduleSetResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of AgentsEffectiveScheduleSetResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgentsEffectiveScheduleSetResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EffectiveBids == other.EffectiveBids ||
                    this.EffectiveBids != null &&
                    this.EffectiveBids.SequenceEqual(other.EffectiveBids)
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
                if (this.EffectiveBids != null)
                    hash = hash * 59 + this.EffectiveBids.GetHashCode();

                return hash;
            }
        }
    }

}
