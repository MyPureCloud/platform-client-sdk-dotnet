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
    /// Data action tool.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentDataActionToolAllOf :  IEquatable<AgenticVirtualAgentDataActionToolAllOf>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentDataActionToolAllOf" /> class.
        /// </summary>
        /// <param name="Errors">Error types this tool can raise..</param>
        /// <param name="Inputs">Inputs passed to this data action tool..</param>
        /// <param name="Output">Name of the output type this tool returns when it completes successfully..</param>
        /// <param name="InputValidation">Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK)..</param>
        /// <param name="Schemas">Data action input and output JSON schemas used as schema metadata..</param>
        public AgenticVirtualAgentDataActionToolAllOf(List<AgenticVirtualAgentToolError> Errors = null, List<AgenticVirtualAgentToolInput> Inputs = null, string Output = null, List<AgenticVirtualAgentInputValidation> InputValidation = null, AgenticVirtualAgentDataActionSchemas Schemas = null)
        {
            this.Errors = Errors;
            this.Inputs = Inputs;
            this.Output = Output;
            this.InputValidation = InputValidation;
            this.Schemas = Schemas;
            
        }
        


        /// <summary>
        /// Error types this tool can raise.
        /// </summary>
        /// <value>Error types this tool can raise.</value>
        [DataMember(Name="errors", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentToolError> Errors { get; set; }



        /// <summary>
        /// Inputs passed to this data action tool.
        /// </summary>
        /// <value>Inputs passed to this data action tool.</value>
        [DataMember(Name="inputs", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentToolInput> Inputs { get; set; }



        /// <summary>
        /// Name of the output type this tool returns when it completes successfully.
        /// </summary>
        /// <value>Name of the output type this tool returns when it completes successfully.</value>
        [DataMember(Name="output", EmitDefaultValue=false)]
        public string Output { get; set; }



        /// <summary>
        /// Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
        /// </summary>
        /// <value>Conditions that must be checked before invoking this tool. AgenticVirtualAgentInputValidation is a parent class (using type property as discriminator). In this context, it means the property value is an instance of one of its children classes: AgenticVirtualAgentPythonInputValidation (type: Python), AgenticVirtualAgentStructuredInputValidation (type: Structured) or AgenticVirtualAgentInputValidationOutdatedSdkVersion (type: unknown values). AgenticVirtualAgentInputValidationOutdatedSdkVersion is added in this SDK to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).</value>
        [DataMember(Name="inputValidation", EmitDefaultValue=false)]
        public List<AgenticVirtualAgentInputValidation> InputValidation { get; set; }



        /// <summary>
        /// Data action input and output JSON schemas used as schema metadata.
        /// </summary>
        /// <value>Data action input and output JSON schemas used as schema metadata.</value>
        [DataMember(Name="schemas", EmitDefaultValue=false)]
        public AgenticVirtualAgentDataActionSchemas Schemas { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentDataActionToolAllOf {\n");

            sb.Append("  Errors: ").Append(Errors).Append("\n");
            sb.Append("  Inputs: ").Append(Inputs).Append("\n");
            sb.Append("  Output: ").Append(Output).Append("\n");
            sb.Append("  InputValidation: ").Append(InputValidation).Append("\n");
            sb.Append("  Schemas: ").Append(Schemas).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentDataActionToolAllOf);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentDataActionToolAllOf instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentDataActionToolAllOf to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentDataActionToolAllOf other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Errors == other.Errors ||
                    this.Errors != null &&
                    this.Errors.SequenceEqual(other.Errors)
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
                if (this.Errors != null)
                    hash = hash * 59 + this.Errors.GetHashCode();

                if (this.Inputs != null)
                    hash = hash * 59 + this.Inputs.GetHashCode();

                if (this.Output != null)
                    hash = hash * 59 + this.Output.GetHashCode();

                if (this.InputValidation != null)
                    hash = hash * 59 + this.InputValidation.GetHashCode();

                if (this.Schemas != null)
                    hash = hash * 59 + this.Schemas.GetHashCode();

                return hash;
            }
        }
    }

}
