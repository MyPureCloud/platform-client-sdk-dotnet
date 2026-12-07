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
    /// CapabilitiesAction
    /// </summary>
    [DataContract]
    public partial class CapabilitiesAction :  IEquatable<CapabilitiesAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesAction" /> class.
        /// </summary>
        /// <param name="FlowTypes">FlowTypes.</param>
        /// <param name="CategoryInfo">CategoryInfo.</param>
        /// <param name="FlowTypesDeprecated">FlowTypesDeprecated.</param>
        public CapabilitiesAction(Dictionary<string, CapabilitiesAvailability> FlowTypes = null, CapabilitiesCategoryInfo CategoryInfo = null, Dictionary<string, CapabilitiesAvailability> FlowTypesDeprecated = null)
        {
            this.FlowTypes = FlowTypes;
            this.CategoryInfo = CategoryInfo;
            this.FlowTypesDeprecated = FlowTypesDeprecated;
            
        }
        


        /// <summary>
        /// Gets or Sets FlowTypes
        /// </summary>
        [DataMember(Name="flowTypes", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> FlowTypes { get; set; }



        /// <summary>
        /// Gets or Sets CategoryInfo
        /// </summary>
        [DataMember(Name="categoryInfo", EmitDefaultValue=false)]
        public CapabilitiesCategoryInfo CategoryInfo { get; set; }



        /// <summary>
        /// Gets or Sets FlowTypesDeprecated
        /// </summary>
        [DataMember(Name="flowTypesDeprecated", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesAvailability> FlowTypesDeprecated { get; set; }



        /// <summary>
        /// Limit information for this action including per-flow invocation maximums
        /// </summary>
        /// <value>Limit information for this action including per-flow invocation maximums</value>
        [DataMember(Name="limits", EmitDefaultValue=false)]
        public CapabilitiesActionLimitInfo Limits { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesAction {\n");

            sb.Append("  FlowTypes: ").Append(FlowTypes).Append("\n");
            sb.Append("  CategoryInfo: ").Append(CategoryInfo).Append("\n");
            sb.Append("  FlowTypesDeprecated: ").Append(FlowTypesDeprecated).Append("\n");
            sb.Append("  Limits: ").Append(Limits).Append("\n");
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
            return this.Equals(obj as CapabilitiesAction);
        }

        /// <summary>
        /// Returns true if CapabilitiesAction instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesAction to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesAction other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FlowTypes == other.FlowTypes ||
                    this.FlowTypes != null &&
                    this.FlowTypes.SequenceEqual(other.FlowTypes)
                ) &&
                (
                    this.CategoryInfo == other.CategoryInfo ||
                    this.CategoryInfo != null &&
                    this.CategoryInfo.Equals(other.CategoryInfo)
                ) &&
                (
                    this.FlowTypesDeprecated == other.FlowTypesDeprecated ||
                    this.FlowTypesDeprecated != null &&
                    this.FlowTypesDeprecated.SequenceEqual(other.FlowTypesDeprecated)
                ) &&
                (
                    this.Limits == other.Limits ||
                    this.Limits != null &&
                    this.Limits.Equals(other.Limits)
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
                if (this.FlowTypes != null)
                    hash = hash * 59 + this.FlowTypes.GetHashCode();

                if (this.CategoryInfo != null)
                    hash = hash * 59 + this.CategoryInfo.GetHashCode();

                if (this.FlowTypesDeprecated != null)
                    hash = hash * 59 + this.FlowTypesDeprecated.GetHashCode();

                if (this.Limits != null)
                    hash = hash * 59 + this.Limits.GetHashCode();

                return hash;
            }
        }
    }

}
