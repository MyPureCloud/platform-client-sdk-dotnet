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
    /// AgenticVirtualAgentStructuredInputValidation
    /// AgenticVirtualAgentStructuredInputValidation is a child class of AgenticVirtualAgentInputValidation.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentStructuredInputValidation : AgenticVirtualAgentInputValidation,  IEquatable<AgenticVirtualAgentStructuredInputValidation>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredInputValidation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentStructuredInputValidation() {
            this.Type = "Structured";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentStructuredInputValidation" /> class.
        /// </summary>
        /// <param name="If">Structured condition group that must evaluate to true before invoking the tool. (required).</param>
        /// <param name="Else">Instruction for the virtual agent when the validation condition is not met. (required).</param>
        public AgenticVirtualAgentStructuredInputValidation(
            AgenticVirtualAgentStructuredConditionGroup If = null,
            string Else = null
        )
        {
            this.Type = "Structured";
            this.If = If;
            this.Else = Else;
        }
        
        /// <summary>
        /// Validation type discriminator.
        /// </summary>
        /// <value>Validation type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; } = "Structured";

        /// <summary>
        /// Structured condition group that must evaluate to true before invoking the tool.
        /// </summary>
        /// <value>Structured condition group that must evaluate to true before invoking the tool.</value>
        [DataMember(Name="if", EmitDefaultValue=false)]
        public AgenticVirtualAgentStructuredConditionGroup If { get; set; }

        /// <summary>
        /// Instruction for the virtual agent when the validation condition is not met.
        /// </summary>
        /// <value>Instruction for the virtual agent when the validation condition is not met.</value>
        [DataMember(Name="else", EmitDefaultValue=false)]
        public string Else { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentStructuredInputValidation {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  If: ").Append(If).Append("\n");
            sb.Append("  Else: ").Append(Else).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentStructuredInputValidation);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentStructuredInputValidation instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentStructuredInputValidation to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentStructuredInputValidation other)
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
                    this.If == other.If ||
                    this.If != null &&
                    this.If.Equals(other.If)
                ) &&
                (
                    this.Else == other.Else ||
                    this.Else != null &&
                    this.Else.Equals(other.Else)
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

                if (this.If != null)
                    hash = hash * 59 + this.If.GetHashCode();

                if (this.Else != null)
                    hash = hash * 59 + this.Else.GetHashCode();

                return hash;
            }
        }
    }

}
