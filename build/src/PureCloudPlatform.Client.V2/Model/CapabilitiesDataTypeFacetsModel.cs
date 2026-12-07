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
    /// CapabilitiesDataTypeFacetsModel
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeFacetsModel :  IEquatable<CapabilitiesDataTypeFacetsModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeFacetsModel" /> class.
        /// </summary>
        /// <param name="MaxItems">MaxItems.</param>
        /// <param name="MinItems">MinItems.</param>
        /// <param name="Minimum">Minimum.</param>
        /// <param name="MinimumExclusive">MinimumExclusive.</param>
        /// <param name="Maximum">Maximum.</param>
        /// <param name="MaximumExclusive">MaximumExclusive.</param>
        /// <param name="MinLength">MinLength.</param>
        /// <param name="MaxLength">MaxLength.</param>
        public CapabilitiesDataTypeFacetsModel(int? MaxItems = null, int? MinItems = null, CapabilitiesDataTypeFacetsLimit Minimum = null, bool? MinimumExclusive = null, CapabilitiesDataTypeFacetsLimit Maximum = null, bool? MaximumExclusive = null, int? MinLength = null, int? MaxLength = null)
        {
            this.MaxItems = MaxItems;
            this.MinItems = MinItems;
            this.Minimum = Minimum;
            this.MinimumExclusive = MinimumExclusive;
            this.Maximum = Maximum;
            this.MaximumExclusive = MaximumExclusive;
            this.MinLength = MinLength;
            this.MaxLength = MaxLength;
            
        }
        


        /// <summary>
        /// Gets or Sets MaxItems
        /// </summary>
        [DataMember(Name="maxItems", EmitDefaultValue=false)]
        public int? MaxItems { get; set; }



        /// <summary>
        /// Gets or Sets MinItems
        /// </summary>
        [DataMember(Name="minItems", EmitDefaultValue=false)]
        public int? MinItems { get; set; }



        /// <summary>
        /// Gets or Sets Minimum
        /// </summary>
        [DataMember(Name="minimum", EmitDefaultValue=false)]
        public CapabilitiesDataTypeFacetsLimit Minimum { get; set; }



        /// <summary>
        /// Gets or Sets MinimumExclusive
        /// </summary>
        [DataMember(Name="minimumExclusive", EmitDefaultValue=false)]
        public bool? MinimumExclusive { get; set; }



        /// <summary>
        /// Gets or Sets Maximum
        /// </summary>
        [DataMember(Name="maximum", EmitDefaultValue=false)]
        public CapabilitiesDataTypeFacetsLimit Maximum { get; set; }



        /// <summary>
        /// Gets or Sets MaximumExclusive
        /// </summary>
        [DataMember(Name="maximumExclusive", EmitDefaultValue=false)]
        public bool? MaximumExclusive { get; set; }



        /// <summary>
        /// Gets or Sets MinLength
        /// </summary>
        [DataMember(Name="minLength", EmitDefaultValue=false)]
        public int? MinLength { get; set; }



        /// <summary>
        /// Gets or Sets MaxLength
        /// </summary>
        [DataMember(Name="maxLength", EmitDefaultValue=false)]
        public int? MaxLength { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeFacetsModel {\n");

            sb.Append("  MaxItems: ").Append(MaxItems).Append("\n");
            sb.Append("  MinItems: ").Append(MinItems).Append("\n");
            sb.Append("  Minimum: ").Append(Minimum).Append("\n");
            sb.Append("  MinimumExclusive: ").Append(MinimumExclusive).Append("\n");
            sb.Append("  Maximum: ").Append(Maximum).Append("\n");
            sb.Append("  MaximumExclusive: ").Append(MaximumExclusive).Append("\n");
            sb.Append("  MinLength: ").Append(MinLength).Append("\n");
            sb.Append("  MaxLength: ").Append(MaxLength).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeFacetsModel);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeFacetsModel instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeFacetsModel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeFacetsModel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.MaxItems == other.MaxItems ||
                    this.MaxItems != null &&
                    this.MaxItems.Equals(other.MaxItems)
                ) &&
                (
                    this.MinItems == other.MinItems ||
                    this.MinItems != null &&
                    this.MinItems.Equals(other.MinItems)
                ) &&
                (
                    this.Minimum == other.Minimum ||
                    this.Minimum != null &&
                    this.Minimum.Equals(other.Minimum)
                ) &&
                (
                    this.MinimumExclusive == other.MinimumExclusive ||
                    this.MinimumExclusive != null &&
                    this.MinimumExclusive.Equals(other.MinimumExclusive)
                ) &&
                (
                    this.Maximum == other.Maximum ||
                    this.Maximum != null &&
                    this.Maximum.Equals(other.Maximum)
                ) &&
                (
                    this.MaximumExclusive == other.MaximumExclusive ||
                    this.MaximumExclusive != null &&
                    this.MaximumExclusive.Equals(other.MaximumExclusive)
                ) &&
                (
                    this.MinLength == other.MinLength ||
                    this.MinLength != null &&
                    this.MinLength.Equals(other.MinLength)
                ) &&
                (
                    this.MaxLength == other.MaxLength ||
                    this.MaxLength != null &&
                    this.MaxLength.Equals(other.MaxLength)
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
                if (this.MaxItems != null)
                    hash = hash * 59 + this.MaxItems.GetHashCode();

                if (this.MinItems != null)
                    hash = hash * 59 + this.MinItems.GetHashCode();

                if (this.Minimum != null)
                    hash = hash * 59 + this.Minimum.GetHashCode();

                if (this.MinimumExclusive != null)
                    hash = hash * 59 + this.MinimumExclusive.GetHashCode();

                if (this.Maximum != null)
                    hash = hash * 59 + this.Maximum.GetHashCode();

                if (this.MaximumExclusive != null)
                    hash = hash * 59 + this.MaximumExclusive.GetHashCode();

                if (this.MinLength != null)
                    hash = hash * 59 + this.MinLength.GetHashCode();

                if (this.MaxLength != null)
                    hash = hash * 59 + this.MaxLength.GetHashCode();

                return hash;
            }
        }
    }

}
