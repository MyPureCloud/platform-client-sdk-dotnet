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
    /// Custom guardrail rule for a virtual agent.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentGuardrailInstruction :  IEquatable<AgenticVirtualAgentGuardrailInstruction>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailInstruction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentGuardrailInstruction() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentGuardrailInstruction" /> class.
        /// </summary>
        /// <param name="Instruction">Natural language rule describing user behavior to detect and block. (required).</param>
        /// <param name="Enabled">Whether this custom guardrail rule is active..</param>
        public AgenticVirtualAgentGuardrailInstruction(string Instruction = null, bool? Enabled = null)
        {
            this.Instruction = Instruction;
            this.Enabled = Enabled;
            
        }
        


        /// <summary>
        /// Natural language rule describing user behavior to detect and block.
        /// </summary>
        /// <value>Natural language rule describing user behavior to detect and block.</value>
        [DataMember(Name="instruction", EmitDefaultValue=false)]
        public string Instruction { get; set; }



        /// <summary>
        /// Whether this custom guardrail rule is active.
        /// </summary>
        /// <value>Whether this custom guardrail rule is active.</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentGuardrailInstruction {\n");

            sb.Append("  Instruction: ").Append(Instruction).Append("\n");
            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentGuardrailInstruction);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentGuardrailInstruction instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentGuardrailInstruction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentGuardrailInstruction other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Instruction == other.Instruction ||
                    this.Instruction != null &&
                    this.Instruction.Equals(other.Instruction)
                ) &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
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
                if (this.Instruction != null)
                    hash = hash * 59 + this.Instruction.GetHashCode();

                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                return hash;
            }
        }
    }

}
