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
    /// MCP tool.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentMcpToolAllOf :  IEquatable<AgenticVirtualAgentMcpToolAllOf>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentMcpToolAllOf" /> class.
        /// </summary>
        /// <param name="Inputs">Inputs passed to this MCP tool..</param>
        /// <param name="Output">Name of the output type this tool returns when it completes successfully. When the MCP tool declares no output schema, this must reference a string aliased type..</param>
        /// <param name="InputValidation">Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Schemas">MCP tool input and output JSON schemas used as schema metadata..</param>
        /// <param name="ContextRetentionEnabled">Whether this tool&#39;s call and result are retained in the virtual agent&#39;s conversation context when older turns are pruned to fit the model&#39;s context window. When true, the tool&#39;s messages are kept so the virtual agent does not lose or re-request this information..</param>
        public AgenticVirtualAgentMcpToolAllOf(List<AgenticVirtualAgentToolInput> Inputs = null, string Output = null, List<AgenticVirtualAgentInputValidation> InputValidation = null, AgenticVirtualAgentMcpSchemas Schemas = null, bool? ContextRetentionEnabled = null)
        {
            this.Inputs = Inputs;
            this.Output = Output;
            this.InputValidation = InputValidation;
            this.Schemas = Schemas;
            this.ContextRetentionEnabled = ContextRetentionEnabled;
            
        }
        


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
            sb.Append("class AgenticVirtualAgentMcpToolAllOf {\n");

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
            return this.Equals(obj as AgenticVirtualAgentMcpToolAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentMcpToolAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentMcpToolAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentMcpToolAllOf other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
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
