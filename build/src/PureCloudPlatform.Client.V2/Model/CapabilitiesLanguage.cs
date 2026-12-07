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
    /// CapabilitiesLanguage
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguage :  IEquatable<CapabilitiesLanguage>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguage" /> class.
        /// </summary>
        /// <param name="IsAvailable">IsAvailable.</param>
        /// <param name="UnavailableReason">UnavailableReason.</param>
        /// <param name="Contexts">Contexts.</param>
        /// <param name="Fallback">Fallback.</param>
        /// <param name="Features">Features.</param>
        /// <param name="Functions">Functions.</param>
        /// <param name="IsDefault">IsDefault.</param>
        public CapabilitiesLanguage(bool? IsAvailable = null, CapabilitiesUnavailableReason UnavailableReason = null, CapabilitiesLanguageContextsModel Contexts = null, string Fallback = null, CapabilitiesLanguageFeatures Features = null, Dictionary<string, CapabilitiesFunction> Functions = null, bool? IsDefault = null)
        {
            this.IsAvailable = IsAvailable;
            this.UnavailableReason = UnavailableReason;
            this.Contexts = Contexts;
            this.Fallback = Fallback;
            this.Features = Features;
            this.Functions = Functions;
            this.IsDefault = IsDefault;
            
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
        /// Gets or Sets Contexts
        /// </summary>
        [DataMember(Name="contexts", EmitDefaultValue=false)]
        public CapabilitiesLanguageContextsModel Contexts { get; set; }



        /// <summary>
        /// Gets or Sets Fallback
        /// </summary>
        [DataMember(Name="fallback", EmitDefaultValue=false)]
        public string Fallback { get; set; }



        /// <summary>
        /// Gets or Sets Features
        /// </summary>
        [DataMember(Name="features", EmitDefaultValue=false)]
        public CapabilitiesLanguageFeatures Features { get; set; }



        /// <summary>
        /// Gets or Sets Functions
        /// </summary>
        [DataMember(Name="functions", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFunction> Functions { get; set; }



        /// <summary>
        /// Gets or Sets IsDefault
        /// </summary>
        [DataMember(Name="isDefault", EmitDefaultValue=false)]
        public bool? IsDefault { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguage {\n");

            sb.Append("  IsAvailable: ").Append(IsAvailable).Append("\n");
            sb.Append("  UnavailableReason: ").Append(UnavailableReason).Append("\n");
            sb.Append("  Contexts: ").Append(Contexts).Append("\n");
            sb.Append("  Fallback: ").Append(Fallback).Append("\n");
            sb.Append("  Features: ").Append(Features).Append("\n");
            sb.Append("  Functions: ").Append(Functions).Append("\n");
            sb.Append("  IsDefault: ").Append(IsDefault).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguage);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguage instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguage to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguage other)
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
                    this.Contexts == other.Contexts ||
                    this.Contexts != null &&
                    this.Contexts.Equals(other.Contexts)
                ) &&
                (
                    this.Fallback == other.Fallback ||
                    this.Fallback != null &&
                    this.Fallback.Equals(other.Fallback)
                ) &&
                (
                    this.Features == other.Features ||
                    this.Features != null &&
                    this.Features.Equals(other.Features)
                ) &&
                (
                    this.Functions == other.Functions ||
                    this.Functions != null &&
                    this.Functions.SequenceEqual(other.Functions)
                ) &&
                (
                    this.IsDefault == other.IsDefault ||
                    this.IsDefault != null &&
                    this.IsDefault.Equals(other.IsDefault)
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

                if (this.Contexts != null)
                    hash = hash * 59 + this.Contexts.GetHashCode();

                if (this.Fallback != null)
                    hash = hash * 59 + this.Fallback.GetHashCode();

                if (this.Features != null)
                    hash = hash * 59 + this.Features.GetHashCode();

                if (this.Functions != null)
                    hash = hash * 59 + this.Functions.GetHashCode();

                if (this.IsDefault != null)
                    hash = hash * 59 + this.IsDefault.GetHashCode();

                return hash;
            }
        }
    }

}
