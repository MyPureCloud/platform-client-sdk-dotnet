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
    /// AgenticVirtualAgentToolOutputInstruction
    /// AgenticVirtualAgentToolOutputInstruction is the parent class of AgenticVirtualAgentPythonOutputInstruction, AgenticVirtualAgentStructuredOutputInstruction, and AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion.
    /// AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the AgenticVirtualAgentToolOutputInstruction class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(AgenticVirtualAgentToolOutputInstructionConverter))]
    public abstract partial class AgenticVirtualAgentToolOutputInstruction :  IEquatable<AgenticVirtualAgentToolOutputInstruction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentToolOutputInstruction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentToolOutputInstruction() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentToolOutputInstruction" /> class.
        /// </summary>
        /// <param name="Type">Output instruction type discriminator. (required).</param>
        /// <param name="Then">Instruction to follow when the condition is met. (required).</param>
        public AgenticVirtualAgentToolOutputInstruction(string Type = null, string Then = null)
        {
            this.Type = Type;
            this.Then = Then;
            
        }
        
        /// <summary>
        /// Output instruction type discriminator.
        /// </summary>
        /// <value>Output instruction type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type", Required = Required.Always)]
        public abstract string Type { get; set; }

        /// <summary>
        /// Instruction to follow when the condition is met.
        /// </summary>
        /// <value>Instruction to follow when the condition is met.</value>
        [DataMember(Name="then", EmitDefaultValue=false)]
        public abstract string Then { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentToolOutputInstruction {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Then: ").Append(Then).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentToolOutputInstruction);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentToolOutputInstruction instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentToolOutputInstruction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentToolOutputInstruction other)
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

    public class AgenticVirtualAgentToolOutputInstructionConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AgenticVirtualAgentToolOutputInstruction);
        }

        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            var jsonObject = JObject.Load(reader);

            var discriminator = jsonObject["type"]?.Value<string>();

            AgenticVirtualAgentToolOutputInstruction target;

            switch (discriminator)
            {
                case "Python":
                    target = new AgenticVirtualAgentPythonOutputInstruction();
                    break;
                case "Structured":
                    target = new AgenticVirtualAgentStructuredOutputInstruction();
                    break;
                default:
                    target = new AgenticVirtualAgentToolOutputInstructionOutdatedSdkVersion();
                    break;
            }

            serializer.Populate(jsonObject.CreateReader(), target);

            return target;
        }

        public override void WriteJson(
            JsonWriter writer,
            object value,
            JsonSerializer serializer)
        {
            // We only need this converter for deserialization.
            throw new NotSupportedException();
        }

        public override bool CanWrite => false;
    }

}
