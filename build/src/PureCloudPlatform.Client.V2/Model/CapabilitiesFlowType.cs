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
    /// CapabilitiesFlowType
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFlowType :  IEquatable<CapabilitiesFlowType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFlowType" /> class.
        /// </summary>
        /// <param name="IsAvailable">IsAvailable.</param>
        /// <param name="UnavailableReason">UnavailableReason.</param>
        /// <param name="Components">Components.</param>
        /// <param name="IsSecure">IsSecure.</param>
        /// <param name="SupportsLanguages">SupportsLanguages.</param>
        /// <param name="UserCreatable">UserCreatable.</param>
        /// <param name="MaxSize">MaxSize.</param>
        public CapabilitiesFlowType(bool? IsAvailable = null, CapabilitiesUnavailableReason UnavailableReason = null, Dictionary<string, CapabilitiesFlowComponent> Components = null, bool? IsSecure = null, CapabilitiesFlowTypeLanguageSupport SupportsLanguages = null, CapabilitiesAvailability UserCreatable = null, int? MaxSize = null)
        {
            this.IsAvailable = IsAvailable;
            this.UnavailableReason = UnavailableReason;
            this.Components = Components;
            this.IsSecure = IsSecure;
            this.SupportsLanguages = SupportsLanguages;
            this.UserCreatable = UserCreatable;
            this.MaxSize = MaxSize;
            
        }
        


        /// <summary>
        /// Gets or Sets IsAvailable
        /// </summary>
        [DataMember(Name="isAvailable", EmitDefaultValue=false)]
        public bool? IsAvailable { get; set; }



        /// <summary>
        /// Gets or Sets UnavailableReason
        /// </summary>
        [DataMember(Name="unavailableReason", EmitDefaultValue=false)]
        public CapabilitiesUnavailableReason UnavailableReason { get; set; }



        /// <summary>
        /// Gets or Sets Components
        /// </summary>
        [DataMember(Name="components", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFlowComponent> Components { get; set; }



        /// <summary>
        /// Gets or Sets IsSecure
        /// </summary>
        [DataMember(Name="isSecure", EmitDefaultValue=false)]
        public bool? IsSecure { get; set; }



        /// <summary>
        /// Gets or Sets SupportsLanguages
        /// </summary>
        [DataMember(Name="supportsLanguages", EmitDefaultValue=false)]
        public CapabilitiesFlowTypeLanguageSupport SupportsLanguages { get; set; }



        /// <summary>
        /// Gets or Sets UserCreatable
        /// </summary>
        [DataMember(Name="userCreatable", EmitDefaultValue=false)]
        public CapabilitiesAvailability UserCreatable { get; set; }



        /// <summary>
        /// Gets or Sets MaxSize
        /// </summary>
        [DataMember(Name="maxSize", EmitDefaultValue=false)]
        public int? MaxSize { get; set; }



        /// <summary>
        /// Flow type user variable limits
        /// </summary>
        /// <value>Flow type user variable limits</value>
        [DataMember(Name="userVariableLimits", EmitDefaultValue=false)]
        public CapabilitiesFlowTypeUserVariableLimits UserVariableLimits { get; private set; }



        /// <summary>
        /// Limit information for this flow type
        /// </summary>
        /// <value>Limit information for this flow type</value>
        [DataMember(Name="limits", EmitDefaultValue=false)]
        public CapabilitiesFlowTypeLimitInfo Limits { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFlowType {\n");

            sb.Append("  IsAvailable: ").Append(IsAvailable).Append("\n");
            sb.Append("  UnavailableReason: ").Append(UnavailableReason).Append("\n");
            sb.Append("  Components: ").Append(Components).Append("\n");
            sb.Append("  IsSecure: ").Append(IsSecure).Append("\n");
            sb.Append("  SupportsLanguages: ").Append(SupportsLanguages).Append("\n");
            sb.Append("  UserCreatable: ").Append(UserCreatable).Append("\n");
            sb.Append("  MaxSize: ").Append(MaxSize).Append("\n");
            sb.Append("  UserVariableLimits: ").Append(UserVariableLimits).Append("\n");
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
            return this.Equals(obj as CapabilitiesFlowType);
        }

        /// <summary>
        /// Returns true if CapabilitiesFlowType instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFlowType to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFlowType other)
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
                    this.UnavailableReason == other.UnavailableReason ||
                    this.UnavailableReason != null &&
                    this.UnavailableReason.Equals(other.UnavailableReason)
                ) &&
                (
                    this.Components == other.Components ||
                    this.Components != null &&
                    this.Components.SequenceEqual(other.Components)
                ) &&
                (
                    this.IsSecure == other.IsSecure ||
                    this.IsSecure != null &&
                    this.IsSecure.Equals(other.IsSecure)
                ) &&
                (
                    this.SupportsLanguages == other.SupportsLanguages ||
                    this.SupportsLanguages != null &&
                    this.SupportsLanguages.Equals(other.SupportsLanguages)
                ) &&
                (
                    this.UserCreatable == other.UserCreatable ||
                    this.UserCreatable != null &&
                    this.UserCreatable.Equals(other.UserCreatable)
                ) &&
                (
                    this.MaxSize == other.MaxSize ||
                    this.MaxSize != null &&
                    this.MaxSize.Equals(other.MaxSize)
                ) &&
                (
                    this.UserVariableLimits == other.UserVariableLimits ||
                    this.UserVariableLimits != null &&
                    this.UserVariableLimits.Equals(other.UserVariableLimits)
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
                if (this.IsAvailable != null)
                    hash = hash * 59 + this.IsAvailable.GetHashCode();

                if (this.UnavailableReason != null)
                    hash = hash * 59 + this.UnavailableReason.GetHashCode();

                if (this.Components != null)
                    hash = hash * 59 + this.Components.GetHashCode();

                if (this.IsSecure != null)
                    hash = hash * 59 + this.IsSecure.GetHashCode();

                if (this.SupportsLanguages != null)
                    hash = hash * 59 + this.SupportsLanguages.GetHashCode();

                if (this.UserCreatable != null)
                    hash = hash * 59 + this.UserCreatable.GetHashCode();

                if (this.MaxSize != null)
                    hash = hash * 59 + this.MaxSize.GetHashCode();

                if (this.UserVariableLimits != null)
                    hash = hash * 59 + this.UserVariableLimits.GetHashCode();

                if (this.Limits != null)
                    hash = hash * 59 + this.Limits.GetHashCode();

                return hash;
            }
        }
    }

}
