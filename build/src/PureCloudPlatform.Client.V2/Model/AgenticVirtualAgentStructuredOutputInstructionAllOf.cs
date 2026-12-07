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
    /// Instruction for handling tool output based on a structured condition group.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentStructuredOutputInstructionAllOf :  IEquatable<AgenticVirtualAgentStructuredOutputInstructionAllOf>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredOutputInstructionAllOf" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentStructuredOutputInstructionAllOf() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredOutputInstructionAllOf" /> class.
        /// </summary>
        /// <param name="When">Structured condition group evaluated against the successful tool result to determine when this instruction applies. Output rules identify the value to evaluate with a mapping path into the tool output type. (required).</param>
        public AgenticVirtualAgentStructuredOutputInstructionAllOf(AgenticVirtualAgentStructuredOutputConditionGroup When = null)
        {
            this.When = When;
            
        }
        


        /// <summary>
        /// Structured condition group evaluated against the successful tool result to determine when this instruction applies. Output rules identify the value to evaluate with a mapping path into the tool output type.
        /// </summary>
        /// <value>Structured condition group evaluated against the successful tool result to determine when this instruction applies. Output rules identify the value to evaluate with a mapping path into the tool output type.</value>
        [DataMember(Name="when", EmitDefaultValue=false)]
        public AgenticVirtualAgentStructuredOutputConditionGroup When { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentStructuredOutputInstructionAllOf {\n");

            sb.Append("  When: ").Append(When).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentStructuredOutputInstructionAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentStructuredOutputInstructionAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentStructuredOutputInstructionAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentStructuredOutputInstructionAllOf other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.When == other.When ||
                    this.When != null &&
                    this.When.Equals(other.When)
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
                if (this.When != null)
                    hash = hash * 59 + this.When.GetHashCode();

                return hash;
            }
        }
    }

}
