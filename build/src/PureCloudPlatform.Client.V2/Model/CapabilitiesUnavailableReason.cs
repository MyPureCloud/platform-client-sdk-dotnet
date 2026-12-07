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
    /// CapabilitiesUnavailableReason
    /// </summary>
    [DataContract]
    public partial class CapabilitiesUnavailableReason :  IEquatable<CapabilitiesUnavailableReason>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesUnavailableReason" /> class.
        /// </summary>
        /// <param name="CustomCondition">CustomCondition.</param>
        /// <param name="Enabled">Enabled.</param>
        /// <param name="ExceptionEncountered">ExceptionEncountered.</param>
        /// <param name="Feature">The capability isn&#39;t available because a feature is not available.</param>
        /// <param name="FeaturesAllOf">The capability isn&#39;t available because all of a given set of features are not available.</param>
        /// <param name="FeaturesOneOf">The capability isn&#39;t available because a feature isn&#39;t available.</param>
        /// <param name="ProductsAllOf">The capability isn&#39;t available because all of a given set of products are not available.</param>
        /// <param name="ProductsOneOf">The capability isn&#39;t available because a product is not available.</param>
        /// <param name="UnavailableFeature">UnavailableFeature.</param>
        /// <param name="UnavailableProduct">UnavailableProduct.</param>
        public CapabilitiesUnavailableReason(string CustomCondition = null, bool? Enabled = null, bool? ExceptionEncountered = null, string Feature = null, List<string> FeaturesAllOf = null, List<string> FeaturesOneOf = null, List<string> ProductsAllOf = null, List<string> ProductsOneOf = null, string UnavailableFeature = null, string UnavailableProduct = null)
        {
            this.CustomCondition = CustomCondition;
            this.Enabled = Enabled;
            this.ExceptionEncountered = ExceptionEncountered;
            this.Feature = Feature;
            this.FeaturesAllOf = FeaturesAllOf;
            this.FeaturesOneOf = FeaturesOneOf;
            this.ProductsAllOf = ProductsAllOf;
            this.ProductsOneOf = ProductsOneOf;
            this.UnavailableFeature = UnavailableFeature;
            this.UnavailableProduct = UnavailableProduct;
            
        }
        


        /// <summary>
        /// Gets or Sets CustomCondition
        /// </summary>
        [DataMember(Name="customCondition", EmitDefaultValue=false)]
        public string CustomCondition { get; set; }



        /// <summary>
        /// Gets or Sets Enabled
        /// </summary>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// Gets or Sets ExceptionEncountered
        /// </summary>
        [DataMember(Name="exceptionEncountered", EmitDefaultValue=false)]
        public bool? ExceptionEncountered { get; set; }



        /// <summary>
        /// The capability isn&#39;t available because a feature is not available
        /// </summary>
        /// <value>The capability isn&#39;t available because a feature is not available</value>
        [DataMember(Name="feature", EmitDefaultValue=false)]
        public string Feature { get; set; }



        /// <summary>
        /// The capability isn&#39;t available because all of a given set of features are not available
        /// </summary>
        /// <value>The capability isn&#39;t available because all of a given set of features are not available</value>
        [DataMember(Name="featuresAllOf", EmitDefaultValue=false)]
        public List<string> FeaturesAllOf { get; set; }



        /// <summary>
        /// The capability isn&#39;t available because a feature isn&#39;t available
        /// </summary>
        /// <value>The capability isn&#39;t available because a feature isn&#39;t available</value>
        [DataMember(Name="featuresOneOf", EmitDefaultValue=false)]
        public List<string> FeaturesOneOf { get; set; }



        /// <summary>
        /// The capability isn&#39;t available because all of a given set of products are not available
        /// </summary>
        /// <value>The capability isn&#39;t available because all of a given set of products are not available</value>
        [DataMember(Name="productsAllOf", EmitDefaultValue=false)]
        public List<string> ProductsAllOf { get; set; }



        /// <summary>
        /// The capability isn&#39;t available because a product is not available
        /// </summary>
        /// <value>The capability isn&#39;t available because a product is not available</value>
        [DataMember(Name="productsOneOf", EmitDefaultValue=false)]
        public List<string> ProductsOneOf { get; set; }



        /// <summary>
        /// Gets or Sets UnavailableFeature
        /// </summary>
        [DataMember(Name="unavailableFeature", EmitDefaultValue=false)]
        public string UnavailableFeature { get; set; }



        /// <summary>
        /// Gets or Sets UnavailableProduct
        /// </summary>
        [DataMember(Name="unavailableProduct", EmitDefaultValue=false)]
        public string UnavailableProduct { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesUnavailableReason {\n");

            sb.Append("  CustomCondition: ").Append(CustomCondition).Append("\n");
            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  ExceptionEncountered: ").Append(ExceptionEncountered).Append("\n");
            sb.Append("  Feature: ").Append(Feature).Append("\n");
            sb.Append("  FeaturesAllOf: ").Append(FeaturesAllOf).Append("\n");
            sb.Append("  FeaturesOneOf: ").Append(FeaturesOneOf).Append("\n");
            sb.Append("  ProductsAllOf: ").Append(ProductsAllOf).Append("\n");
            sb.Append("  ProductsOneOf: ").Append(ProductsOneOf).Append("\n");
            sb.Append("  UnavailableFeature: ").Append(UnavailableFeature).Append("\n");
            sb.Append("  UnavailableProduct: ").Append(UnavailableProduct).Append("\n");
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
            return this.Equals(obj as CapabilitiesUnavailableReason);
        }

        /// <summary>
        /// Returns true if CapabilitiesUnavailableReason instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesUnavailableReason to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesUnavailableReason other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.CustomCondition == other.CustomCondition ||
                    this.CustomCondition != null &&
                    this.CustomCondition.Equals(other.CustomCondition)
                ) &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
                ) &&
                (
                    this.ExceptionEncountered == other.ExceptionEncountered ||
                    this.ExceptionEncountered != null &&
                    this.ExceptionEncountered.Equals(other.ExceptionEncountered)
                ) &&
                (
                    this.Feature == other.Feature ||
                    this.Feature != null &&
                    this.Feature.Equals(other.Feature)
                ) &&
                (
                    this.FeaturesAllOf == other.FeaturesAllOf ||
                    this.FeaturesAllOf != null &&
                    this.FeaturesAllOf.SequenceEqual(other.FeaturesAllOf)
                ) &&
                (
                    this.FeaturesOneOf == other.FeaturesOneOf ||
                    this.FeaturesOneOf != null &&
                    this.FeaturesOneOf.SequenceEqual(other.FeaturesOneOf)
                ) &&
                (
                    this.ProductsAllOf == other.ProductsAllOf ||
                    this.ProductsAllOf != null &&
                    this.ProductsAllOf.SequenceEqual(other.ProductsAllOf)
                ) &&
                (
                    this.ProductsOneOf == other.ProductsOneOf ||
                    this.ProductsOneOf != null &&
                    this.ProductsOneOf.SequenceEqual(other.ProductsOneOf)
                ) &&
                (
                    this.UnavailableFeature == other.UnavailableFeature ||
                    this.UnavailableFeature != null &&
                    this.UnavailableFeature.Equals(other.UnavailableFeature)
                ) &&
                (
                    this.UnavailableProduct == other.UnavailableProduct ||
                    this.UnavailableProduct != null &&
                    this.UnavailableProduct.Equals(other.UnavailableProduct)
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
                if (this.CustomCondition != null)
                    hash = hash * 59 + this.CustomCondition.GetHashCode();

                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                if (this.ExceptionEncountered != null)
                    hash = hash * 59 + this.ExceptionEncountered.GetHashCode();

                if (this.Feature != null)
                    hash = hash * 59 + this.Feature.GetHashCode();

                if (this.FeaturesAllOf != null)
                    hash = hash * 59 + this.FeaturesAllOf.GetHashCode();

                if (this.FeaturesOneOf != null)
                    hash = hash * 59 + this.FeaturesOneOf.GetHashCode();

                if (this.ProductsAllOf != null)
                    hash = hash * 59 + this.ProductsAllOf.GetHashCode();

                if (this.ProductsOneOf != null)
                    hash = hash * 59 + this.ProductsOneOf.GetHashCode();

                if (this.UnavailableFeature != null)
                    hash = hash * 59 + this.UnavailableFeature.GetHashCode();

                if (this.UnavailableProduct != null)
                    hash = hash * 59 + this.UnavailableProduct.GetHashCode();

                return hash;
            }
        }
    }

}
