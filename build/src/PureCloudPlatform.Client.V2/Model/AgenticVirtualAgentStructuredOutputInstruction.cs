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
    /// AgenticVirtualAgentStructuredOutputInstruction
    /// AgenticVirtualAgentStructuredOutputInstruction is a child class of AgenticVirtualAgentToolOutputInstruction.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentStructuredOutputInstruction : AgenticVirtualAgentToolOutputInstruction,  IEquatable<AgenticVirtualAgentStructuredOutputInstruction>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredOutputInstruction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentStructuredOutputInstruction() {
            this.Type = "Structured";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredOutputInstruction" /> class.
        /// </summary>
        /// <param name="Then">Instruction to follow when the condition is met. (required).</param>
        /// <param name="When">Structured condition group evaluated against the successful tool result to determine when this instruction applies. Output rules identify the value to evaluate with a mapping path into the tool output type. (required).</param>
        public AgenticVirtualAgentStructuredOutputInstruction(
            string Then = null,
            AgenticVirtualAgentStructuredOutputConditionGroup When = null
        )
        {
            this.Type = "Structured";
            this.Then = Then;
            this.When = When;
        }
        
        /// <summary>
        /// Output instruction type discriminator.
        /// </summary>
        /// <value>Output instruction type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; } = "Structured";

        /// <summary>
        /// Instruction to follow when the condition is met.
        /// </summary>
        /// <value>Instruction to follow when the condition is met.</value>
        [DataMember(Name="then", EmitDefaultValue=false)]
        public override string Then { get; set; }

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
            sb.Append("class AgenticVirtualAgentStructuredOutputInstruction {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Then: ").Append(Then).Append("\n");
            sb.Append("  When: ").Append(When).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }
  
        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public  new string ToJson()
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
            return this.Equals(obj as AgenticVirtualAgentStructuredOutputInstruction);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentStructuredOutputInstruction instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentStructuredOutputInstruction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentStructuredOutputInstruction other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.Then == other.Then ||
                    this.Then != null &&
                    this.Then.Equals(other.Then)
                ) &&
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
                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.Then != null)
                    hash = hash * 59 + this.Then.GetHashCode();

                if (this.When != null)
                    hash = hash * 59 + this.When.GetHashCode();

                return hash;
            }
        }
    }

}
