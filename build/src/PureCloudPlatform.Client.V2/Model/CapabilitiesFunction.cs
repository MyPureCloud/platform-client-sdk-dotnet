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
    /// CapabilitiesFunction
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFunction :  IEquatable<CapabilitiesFunction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFunction" /> class.
        /// </summary>
        /// <param name="Overloads">Overloads.</param>
        public CapabilitiesFunction(Dictionary<string, CapabilitiesFlowTypesAvailability> Overloads = null)
        {
            this.Overloads = Overloads;
            
        }
        


        /// <summary>
        /// Gets or Sets Overloads
        /// </summary>
        [DataMember(Name="overloads", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFlowTypesAvailability> Overloads { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFunction {\n");

            sb.Append("  Overloads: ").Append(Overloads).Append("\n");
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
            return this.Equals(obj as CapabilitiesFunction);
        }

        /// <summary>
        /// Returns true if CapabilitiesFunction instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFunction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFunction other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Overloads == other.Overloads ||
                    this.Overloads != null &&
                    this.Overloads.SequenceEqual(other.Overloads)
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
                if (this.Overloads != null)
                    hash = hash * 59 + this.Overloads.GetHashCode();

                return hash;
            }
        }
    }

}
