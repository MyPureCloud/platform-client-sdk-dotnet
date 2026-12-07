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
    /// UpdateAgenticVirtualAgentVersion
    /// </summary>
    [DataContract]
    public partial class UpdateAgenticVirtualAgentVersion :  IEquatable<UpdateAgenticVirtualAgentVersion>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgenticVirtualAgentVersion" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected UpdateAgenticVirtualAgentVersion() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgenticVirtualAgentVersion" /> class.
        /// </summary>
        /// <param name="Definition">The definition of the virtual agent. (required).</param>
        public UpdateAgenticVirtualAgentVersion(AgenticVirtualAgentVersionDefinition Definition = null)
        {
            this.Definition = Definition;
            
        }
        


        /// <summary>
        /// The definition of the virtual agent.
        /// </summary>
        /// <value>The definition of the virtual agent.</value>
        [DataMember(Name="definition", EmitDefaultValue=false)]
        public AgenticVirtualAgentVersionDefinition Definition { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateAgenticVirtualAgentVersion {\n");

            sb.Append("  Definition: ").Append(Definition).Append("\n");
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
            return this.Equals(obj as UpdateAgenticVirtualAgentVersion);
        }

        /// <summary>
        /// Returns true if UpdateAgenticVirtualAgentVersion instances are equal
        /// </summary>
        /// <param name="other">Instance of UpdateAgenticVirtualAgentVersion to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(UpdateAgenticVirtualAgentVersion other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Definition == other.Definition ||
                    this.Definition != null &&
                    this.Definition.Equals(other.Definition)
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
                if (this.Definition != null)
                    hash = hash * 59 + this.Definition.GetHashCode();

                return hash;
            }
        }
    }

}
