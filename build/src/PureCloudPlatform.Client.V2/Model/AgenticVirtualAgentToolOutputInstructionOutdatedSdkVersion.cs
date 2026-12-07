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
    /// AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion
    /// AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is a child class of AgenticVirtualAgentToolOutputInstruction.
    /// AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the AgenticVirtualAgentToolOutputInstruction class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion : AgenticVirtualAgentToolOutputInstruction,  IEquatable<AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion() {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion" /> class.
        /// </summary>
        /// <param name="Type">Output instruction type discriminator. (required).</param>
        /// <param name="Then">Instruction to follow when the condition is met. (required).</param>
        public AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion(
            string Type = null,
            string Then = null
        )
        {
            this.Type = Type;
            this.Then = Then;
        }
        
        /// <summary>
        /// Output instruction type discriminator.
        /// </summary>
        /// <value>Output instruction type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; }

        /// <summary>
        /// Instruction to follow when the condition is met.
        /// </summary>
        /// <value>Instruction to follow when the condition is met.</value>
        [DataMember(Name="then", EmitDefaultValue=false)]
        public override string Then { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Then: ").Append(Then).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion other)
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

                return hash;
            }
        }
    }

}
