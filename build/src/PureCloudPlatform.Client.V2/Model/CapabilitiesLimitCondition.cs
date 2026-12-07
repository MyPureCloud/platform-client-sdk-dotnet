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
    /// CapabilitiesLimitCondition
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLimitCondition :  IEquatable<CapabilitiesLimitCondition>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLimitCondition" /> class.
        /// </summary>
        public CapabilitiesLimitCondition()
        {
            
        }
        


        /// <summary>
        /// Whether this limit is available for the organization
        /// </summary>
        /// <value>Whether this limit is available for the organization</value>
        [DataMember(Name="isAvailable", EmitDefaultValue=false)]
        public bool? IsAvailable { get; private set; }



        /// <summary>
        /// The resolved limit value
        /// </summary>
        /// <value>The resolved limit value</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public CapabilitiesLimitValue Value { get; private set; }



        /// <summary>
        /// Flow-type-specific limit overrides that take precedence over the action-level default.  Only present on action limits.
        /// </summary>
        /// <value>Flow-type-specific limit overrides that take precedence over the action-level default.  Only present on action limits.</value>
        [DataMember(Name="flowTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesLimitCondition> FlowTypes { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLimitCondition {\n");

            sb.Append("  IsAvailable: ").Append(IsAvailable).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  FlowTypes: ").Append(FlowTypes).Append("\n");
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
            return this.Equals(obj as CapabilitiesLimitCondition);
        }

        /// <summary>
        /// Returns true if CapabilitiesLimitCondition instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLimitCondition to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLimitCondition other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IsAvailable == other.IsAvailable ||
                    this.IsAvailable != null &&
                    this.IsAvailable.Equals(other.IsAvailable)
                ) &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
                ) &&
                (
                    this.FlowTypes == other.FlowTypes ||
                    this.FlowTypes != null &&
                    this.FlowTypes.SequenceEqual(other.FlowTypes)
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
                if (this.IsAvailable != null)
                    hash = hash * 59 + this.IsAvailable.GetHashCode();

                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                if (this.FlowTypes != null)
                    hash = hash * 59 + this.FlowTypes.GetHashCode();

                return hash;
            }
        }
    }

}
