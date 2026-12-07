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
    /// Instruction for handling tool output based on a Python condition.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentPythonOutputInstructionAllOf :  IEquatable<AgenticVirtualAgentPythonOutputInstructionAllOf>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentPythonOutputInstructionAllOf" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentPythonOutputInstructionAllOf() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentPythonOutputInstructionAllOf" /> class.
        /// </summary>
        /// <param name="When">Python condition evaluated against the successful tool result to determine when this instruction applies. (required).</param>
        public AgenticVirtualAgentPythonOutputInstructionAllOf(string When = null)
        {
            this.When = When;
            
        }
        


        /// <summary>
        /// Python condition evaluated against the successful tool result to determine when this instruction applies.
        /// </summary>
        /// <value>Python condition evaluated against the successful tool result to determine when this instruction applies.</value>
        [DataMember(Name="when", EmitDefaultValue=false)]
        public string When { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentPythonOutputInstructionAllOf {\n");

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
            return this.Equals(obj as AgenticVirtualAgentPythonOutputInstructionAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentPythonOutputInstructionAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentPythonOutputInstructionAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentPythonOutputInstructionAllOf other)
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
