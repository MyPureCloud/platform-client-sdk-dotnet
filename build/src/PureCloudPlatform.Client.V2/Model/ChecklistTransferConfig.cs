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
    /// ChecklistTransferConfig
    /// </summary>
    [DataContract]
    public partial class ChecklistTransferConfig :  IEquatable<ChecklistTransferConfig>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ChecklistTransferConfig" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ChecklistTransferConfig() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ChecklistTransferConfig" /> class.
        /// </summary>
        /// <param name="Enabled">Whether checklist transfer data is visible to the receiving agent. Defaults to false when not set; newly created Copilots have this enabled by default. (required).</param>
        public ChecklistTransferConfig(bool? Enabled = null)
        {
            this.Enabled = Enabled;
            
        }
        


        /// <summary>
        /// Whether checklist transfer data is visible to the receiving agent. Defaults to false when not set; newly created Copilots have this enabled by default.
        /// </summary>
        /// <value>Whether checklist transfer data is visible to the receiving agent. Defaults to false when not set; newly created Copilots have this enabled by default.</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ChecklistTransferConfig {\n");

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
            return this.Equals(obj as ChecklistTransferConfig);
        }

        /// <summary>
        /// Returns true if ChecklistTransferConfig instances are equal
        /// </summary>
        /// <param name="other">Instance of ChecklistTransferConfig to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ChecklistTransferConfig other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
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
                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                return hash;
            }
        }
    }

}
