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
    /// CapabilitiesFlowTypeUserVariableLimits
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFlowTypeUserVariableLimits :  IEquatable<CapabilitiesFlowTypeUserVariableLimits>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFlowTypeUserVariableLimits" /> class.
        /// </summary>
        public CapabilitiesFlowTypeUserVariableLimits()
        {
            
        }
        


        /// <summary>
        /// Maximum number of user variables for a given flow type
        /// </summary>
        /// <value>Maximum number of user variables for a given flow type</value>
        [DataMember(Name="maxCount", EmitDefaultValue=false)]
        public long? MaxCount { get; private set; }



        /// <summary>
        /// Maximum size associated with all of the user variables
        /// </summary>
        /// <value>Maximum size associated with all of the user variables</value>
        [DataMember(Name="maxSize", EmitDefaultValue=false)]
        public long? MaxSize { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFlowTypeUserVariableLimits {\n");

            sb.Append("  MaxCount: ").Append(MaxCount).Append("\n");
            sb.Append("  MaxSize: ").Append(MaxSize).Append("\n");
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
            return this.Equals(obj as CapabilitiesFlowTypeUserVariableLimits);
        }

        /// <summary>
        /// Returns true if CapabilitiesFlowTypeUserVariableLimits instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFlowTypeUserVariableLimits to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFlowTypeUserVariableLimits other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.MaxCount == other.MaxCount ||
                    this.MaxCount != null &&
                    this.MaxCount.Equals(other.MaxCount)
                ) &&
                (
                    this.MaxSize == other.MaxSize ||
                    this.MaxSize != null &&
                    this.MaxSize.Equals(other.MaxSize)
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
                if (this.MaxCount != null)
                    hash = hash * 59 + this.MaxCount.GetHashCode();

                if (this.MaxSize != null)
                    hash = hash * 59 + this.MaxSize.GetHashCode();

                return hash;
            }
        }
    }

}
