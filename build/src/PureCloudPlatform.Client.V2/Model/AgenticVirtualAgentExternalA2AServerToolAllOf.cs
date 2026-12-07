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
    /// External A2A server tool.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentExternalA2AServerToolAllOf :  IEquatable<AgenticVirtualAgentExternalA2AServerToolAllOf>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentExternalA2AServerToolAllOf" /> class.
        /// </summary>
        /// <param name="Skills">Agent card skills available for this external A2A server tool..</param>
        public AgenticVirtualAgentExternalA2AServerToolAllOf(List<AgenticVirtualAgentAgentCardSkill> Skills = null)
        {
            this.Skills = Skills;
            
        }
        


        /// <summary>
        /// Agent card skills available for this external A2A server tool.
        /// </summary>
        /// <value>Agent card skills available for this external A2A server tool.</value>
        [DataMember(Name="skills", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentAgentCardSkill> Skills { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentExternalA2AServerToolAllOf {\n");

            sb.Append("  Skills: ").Append(Skills).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentExternalA2AServerToolAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentExternalA2AServerToolAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentExternalA2AServerToolAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentExternalA2AServerToolAllOf other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Skills == other.Skills ||
                    this.Skills != null &&
                    this.Skills.SequenceEqual(other.Skills)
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
                if (this.Skills != null)
                    hash = hash * 59 + this.Skills.GetHashCode();

                return hash;
            }
        }
    }

}
