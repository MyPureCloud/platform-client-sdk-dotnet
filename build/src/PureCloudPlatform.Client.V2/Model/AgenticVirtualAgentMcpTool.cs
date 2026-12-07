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
    /// AgenticVirtualAgentMcpTool
    /// AgenticVirtualAgentMcpTool is a child class of AgenticVirtualAgentTool.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentMcpTool : AgenticVirtualAgentTool,  IEquatable<AgenticVirtualAgentMcpTool>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentMcpTool" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentMcpTool() {
            this.Type = "MCP";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentMcpTool" /> class.
        /// </summary>
        /// <param name="Name">Name of the tool. Use a clear, specific action name. (required).</param>
        /// <param name="Description">Additional information about how this tool works to help the virtual agent decide when and how to use it. (required).</param>
        /// <param name="InputInstructions">Additional instructions specific to using this tool..</param>
        /// <param name="OutputInstructions">Instructions that apply after successful tool execution based on tool output conditions. AgenticVirtualAgentToolOutputInstruction is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonOutputInstruction (type: Python), AgenticVirtualAgentStructuredOutputInstruction (type: Structured) or AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Target">Resource selected for this tool. (required).</param>
        /// <param name="Inputs">Inputs passed to this MCP tool..</param>
        /// <param name="Output">Name of the output type this tool returns when it completes successfully. When the MCP tool declares no output schema, this must reference a string aliased type..</param>
        /// <param name="InputValidation">Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Schemas">MCP tool input and output JSON schemas used as schema metadata..</param>
        /// <param name="ContextRetentionEnabled">Whether this tool&#39;s call and result are retained in the virtual agent&#39;s conversation context when older turns are pruned to fit the model&#39;s context window. When true, the tool&#39;s messages are kept so the virtual agent does not lose or re-request this information..</param>
        public AgenticVirtualAgentMcpTool(
            string Name = null,
            string Description = null,
            List<string> InputInstructions = null,
            List<AgenticVirtualAgentToolOutputInstruction> OutputInstructions = null,
            DomainEntityRef Target = null,
            List<AgenticVirtualAgentToolInput> Inputs = null,
            string Output = null,
            List<AgenticVirtualAgentInputValidation> InputValidation = null,
            AgenticVirtualAgentMcpSchemas Schemas = null,
            bool? ContextRetentionEnabled = null
        )
        {
            this.Type = "MCP";
            this.Name = Name;
            this.Description = Description;
            this.InputInstructions = InputInstructions;
            this.OutputInstructions = OutputInstructions;
            this.Target = Target;
            this.Inputs = Inputs;
            this.Output = Output;
            this.InputValidation = InputValidation;
            this.Schemas = Schemas;
            this.ContextRetentionEnabled = ContextRetentionEnabled;
        }
        
        /// <summary>
        /// Tool type discriminator.
        /// </summary>
        /// <value>Tool type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; } = "MCP";

        /// <summary>
        /// Name of the tool. Use a clear, specific action name.
        /// </summary>
        /// <value>Name of the tool. Use a clear, specific action name.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public override string Name { get; set; }

        /// <summary>
        /// Additional information about how this tool works to help the virtual agent decide when and how to use it.
        /// </summary>
        /// <value>Additional information about how this tool works to help the virtual agent decide when and how to use it.</value>
        [DataMember(Name="description", EmitDefaultValue=false)]
        public override string Description { get; set; }

        /// <summary>
        /// Additional instructions specific to using this tool.
        /// </summary>
        /// <value>Additional instructions specific to using this tool.</value>
        [DataMember(Name="inputInstructions", EmitDefaultValue=false)]
        public override List<string> InputInstructions { get; set; }

        /// <summary>
        /// Instructions that apply after successful tool execution based on tool output conditions. AgenticVirtualAgentToolOutputInstruction is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonOutputInstruction (type: Python), AgenticVirtualAgentStructuredOutputInstruction (type: Structured) or AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
        /// </summary>
        /// <value>Instructions that apply after successful tool execution based on tool output conditions. AgenticVirtualAgentToolOutputInstruction is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonOutputInstruction (type: Python), AgenticVirtualAgentStructuredOutputInstruction (type: Structured) or AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).</value>
        [DataMember(Name="outputInstructions", EmitDefaultValue=false)]
        public override List<AgenticVirtualAgentToolOutputInstruction> OutputInstructions { get; set; }

        /// <summary>
        /// Resource selected for this tool.
        /// </summary>
        /// <value>Resource selected for this tool.</value>
        [DataMember(Name="target", EmitDefaultValue=false)]
        public override DomainEntityRef Target { get; set; }

        /// <summary>
        /// Inputs passed to this MCP tool.
        /// </summary>
        /// <value>Inputs passed to this MCP tool.</value>
        [DataMember(Name="inputs", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentToolInput> Inputs { get; set; }

        /// <summary>
        /// Name of the output type this tool returns when it completes successfully. When the MCP tool declares no output schema, this must reference a string aliased type.
        /// </summary>
        /// <value>Name of the output type this tool returns when it completes successfully. When the MCP tool declares no output schema, this must reference a string aliased type.</value>
        [DataMember(Name="output", EmitDefaultValue=false)]
        public string Output { get; set; }

        /// <summary>
        /// Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
        /// </summary>
        /// <value>Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).</value>
        [DataMember(Name="inputValidation", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentInputValidation> InputValidation { get; set; }

        /// <summary>
        /// MCP tool input and output JSON schemas used as schema metadata.
        /// </summary>
        /// <value>MCP tool input and output JSON schemas used as schema metadata.</value>
        [DataMember(Name="schemas", EmitDefaultValue=false)]
        public AgenticVirtualAgentMcpSchemas Schemas { get; set; }

        /// <summary>
        /// Whether this tool&#39;s call and result are retained in the virtual agent&#39;s conversation context when older turns are pruned to fit the model&#39;s context window. When true, the tool&#39;s messages are kept so the virtual agent does not lose or re-request this information.
        /// </summary>
        /// <value>Whether this tool&#39;s call and result are retained in the virtual agent&#39;s conversation context when older turns are pruned to fit the model&#39;s context window. When true, the tool&#39;s messages are kept so the virtual agent does not lose or re-request this information.</value>
        [DataMember(Name="contextRetentionEnabled", EmitDefaultValue=false)]
        public bool? ContextRetentionEnabled { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentMcpTool {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  InputInstructions: ").Append(InputInstructions).Append("\n");
            sb.Append("  OutputInstructions: ").Append(OutputInstructions).Append("\n");
            sb.Append("  Target: ").Append(Target).Append("\n");
            sb.Append("  Inputs: ").Append(Inputs).Append("\n");
            sb.Append("  Output: ").Append(Output).Append("\n");
            sb.Append("  InputValidation: ").Append(InputValidation).Append("\n");
            sb.Append("  Schemas: ").Append(Schemas).Append("\n");
            sb.Append("  ContextRetentionEnabled: ").Append(ContextRetentionEnabled).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentMcpTool);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentMcpTool instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentMcpTool to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentMcpTool other)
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
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.Description == other.Description ||
                    this.Description != null &&
                    this.Description.Equals(other.Description)
                ) &&
                (
                    this.InputInstructions == other.InputInstructions ||
                    this.InputInstructions != null &&
                    this.InputInstructions.SequenceEqual(other.InputInstructions)
                ) &&
                (
                    this.OutputInstructions == other.OutputInstructions ||
                    this.OutputInstructions != null &&
                    this.OutputInstructions.SequenceEqual(other.OutputInstructions)
                ) &&
                (
                    this.Target == other.Target ||
                    this.Target != null &&
                    this.Target.Equals(other.Target)
                ) &&
                (
                    this.Inputs == other.Inputs ||
                    this.Inputs != null &&
                    this.Inputs.SequenceEqual(other.Inputs)
                ) &&
                (
                    this.Output == other.Output ||
                    this.Output != null &&
                    this.Output.Equals(other.Output)
                ) &&
                (
                    this.InputValidation == other.InputValidation ||
                    this.InputValidation != null &&
                    this.InputValidation.SequenceEqual(other.InputValidation)
                ) &&
                (
                    this.Schemas == other.Schemas ||
                    this.Schemas != null &&
                    this.Schemas.Equals(other.Schemas)
                ) &&
                (
                    this.ContextRetentionEnabled == other.ContextRetentionEnabled ||
                    this.ContextRetentionEnabled != null &&
                    this.ContextRetentionEnabled.Equals(other.ContextRetentionEnabled)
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

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.Description != null)
                    hash = hash * 59 + this.Description.GetHashCode();

                if (this.InputInstructions != null)
                    hash = hash * 59 + this.InputInstructions.GetHashCode();

                if (this.OutputInstructions != null)
                    hash = hash * 59 + this.OutputInstructions.GetHashCode();

                if (this.Target != null)
                    hash = hash * 59 + this.Target.GetHashCode();

                if (this.Inputs != null)
                    hash = hash * 59 + this.Inputs.GetHashCode();

                if (this.Output != null)
                    hash = hash * 59 + this.Output.GetHashCode();

                if (this.InputValidation != null)
                    hash = hash * 59 + this.InputValidation.GetHashCode();

                if (this.Schemas != null)
                    hash = hash * 59 + this.Schemas.GetHashCode();

                if (this.ContextRetentionEnabled != null)
                    hash = hash * 59 + this.ContextRetentionEnabled.GetHashCode();

                return hash;
            }
        }
    }

}
