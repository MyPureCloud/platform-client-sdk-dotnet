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
    /// A built-in input instruction for a tool. Built-in instructions are stored separately from inputInstructions and merged into them at the given index when the version is published.
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentBuiltinInputInstruction :  IEquatable<AgenticVirtualAgentBuiltinInputInstruction>
    {
        /// <summary>
        /// The kind of built-in instruction. A tool can have at most one built-in instruction of each type.
        /// </summary>
        /// <value>The kind of built-in instruction. A tool can have at most one built-in instruction of each type.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Comfortstatement for "ComfortStatement"
            /// </summary>
            [EnumMember(Value = "ComfortStatement")]
            Comfortstatement
        }
        /// <summary>
        /// The kind of built-in instruction. A tool can have at most one built-in instruction of each type.
        /// </summary>
        /// <value>The kind of built-in instruction. A tool can have at most one built-in instruction of each type.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentBuiltinInputInstruction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgenticVirtualAgentBuiltinInputInstruction() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentBuiltinInputInstruction" /> class.
        /// </summary>
        /// <param name="Type">The kind of built-in instruction. A tool can have at most one built-in instruction of each type. (required).</param>
        /// <param name="Index">Position of this instruction in the tool&#39;s merged input instruction list. Must be unique per tool and less than the combined count of inputInstructions and builtinInputInstructions. (required).</param>
        /// <param name="Override">Author-provided instruction text that replaces the default. Omit or set to null to use the default. Maximum 4000 characters..</param>
        /// <param name="Default">The default instruction text. Used when no override is set. Maximum 4000 characters. (required).</param>
        public AgenticVirtualAgentBuiltinInputInstruction(TypeEnum? Type = null, int? Index = null, string Override = null, string Default = null)
        {
            this.Type = Type;
            this.Index = Index;
            this.Override = Override;
            this.Default = Default;
            
        }
        




        /// <summary>
        /// Position of this instruction in the tool&#39;s merged input instruction list. Must be unique per tool and less than the combined count of inputInstructions and builtinInputInstructions.
        /// </summary>
        /// <value>Position of this instruction in the tool&#39;s merged input instruction list. Must be unique per tool and less than the combined count of inputInstructions and builtinInputInstructions.</value>
        [DataMember(Name="index", EmitDefaultValue=false)]
        public int? Index { get; set; }



        /// <summary>
        /// Author-provided instruction text that replaces the default. Omit or set to null to use the default. Maximum 4000 characters.
        /// </summary>
        /// <value>Author-provided instruction text that replaces the default. Omit or set to null to use the default. Maximum 4000 characters.</value>
        [DataMember(Name="override", EmitDefaultValue=false)]
        public string Override { get; set; }



        /// <summary>
        /// The default instruction text. Used when no override is set. Maximum 4000 characters.
        /// </summary>
        /// <value>The default instruction text. Used when no override is set. Maximum 4000 characters.</value>
        [DataMember(Name="default", EmitDefaultValue=false)]
        public string Default { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentBuiltinInputInstruction {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Index: ").Append(Index).Append("\n");
            sb.Append("  Override: ").Append(Override).Append("\n");
            sb.Append("  Default: ").Append(Default).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentBuiltinInputInstruction);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentBuiltinInputInstruction instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentBuiltinInputInstruction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentBuiltinInputInstruction other)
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
                    this.Index == other.Index ||
                    this.Index != null &&
                    this.Index.Equals(other.Index)
                ) &&
                (
                    this.Override == other.Override ||
                    this.Override != null &&
                    this.Override.Equals(other.Override)
                ) &&
                (
                    this.Default == other.Default ||
                    this.Default != null &&
                    this.Default.Equals(other.Default)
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

                if (this.Index != null)
                    hash = hash * 59 + this.Index.GetHashCode();

                if (this.Override != null)
                    hash = hash * 59 + this.Override.GetHashCode();

                if (this.Default != null)
                    hash = hash * 59 + this.Default.GetHashCode();

                return hash;
            }
        }
    }

}
