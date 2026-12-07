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
    /// CapabilitiesDataTypeFacetsLimit
    /// </summary>
    [DataContract]
    public partial class CapabilitiesDataTypeFacetsLimit :  IEquatable<CapabilitiesDataTypeFacetsLimit>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesDataTypeFacetsLimit" /> class.
        /// </summary>
        /// <param name="StringValue">StringValue.</param>
        /// <param name="BooleanValue">BooleanValue.</param>
        /// <param name="IntegerValue">IntegerValue.</param>
        /// <param name="DecimalValue">DecimalValue.</param>
        public CapabilitiesDataTypeFacetsLimit(string StringValue = null, bool? BooleanValue = null, long? IntegerValue = null, double? DecimalValue = null)
        {
            this.StringValue = StringValue;
            this.BooleanValue = BooleanValue;
            this.IntegerValue = IntegerValue;
            this.DecimalValue = DecimalValue;
            
        }
        


        /// <summary>
        /// Gets or Sets StringValue
        /// </summary>
        [DataMember(Name="stringValue", EmitDefaultValue=false)]
        public string StringValue { get; set; }



        /// <summary>
        /// Gets or Sets BooleanValue
        /// </summary>
        [DataMember(Name="booleanValue", EmitDefaultValue=false)]
        public bool? BooleanValue { get; set; }



        /// <summary>
        /// Gets or Sets IntegerValue
        /// </summary>
        [DataMember(Name="integerValue", EmitDefaultValue=false)]
        public long? IntegerValue { get; set; }



        /// <summary>
        /// Gets or Sets DecimalValue
        /// </summary>
        [DataMember(Name="decimalValue", EmitDefaultValue=false)]
        public double? DecimalValue { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesDataTypeFacetsLimit {\n");

            sb.Append("  StringValue: ").Append(StringValue).Append("\n");
            sb.Append("  BooleanValue: ").Append(BooleanValue).Append("\n");
            sb.Append("  IntegerValue: ").Append(IntegerValue).Append("\n");
            sb.Append("  DecimalValue: ").Append(DecimalValue).Append("\n");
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
            return this.Equals(obj as CapabilitiesDataTypeFacetsLimit);
        }

        /// <summary>
        /// Returns true if CapabilitiesDataTypeFacetsLimit instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesDataTypeFacetsLimit to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesDataTypeFacetsLimit other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.StringValue == other.StringValue ||
                    this.StringValue != null &&
                    this.StringValue.Equals(other.StringValue)
                ) &&
                (
                    this.BooleanValue == other.BooleanValue ||
                    this.BooleanValue != null &&
                    this.BooleanValue.Equals(other.BooleanValue)
                ) &&
                (
                    this.IntegerValue == other.IntegerValue ||
                    this.IntegerValue != null &&
                    this.IntegerValue.Equals(other.IntegerValue)
                ) &&
                (
                    this.DecimalValue == other.DecimalValue ||
                    this.DecimalValue != null &&
                    this.DecimalValue.Equals(other.DecimalValue)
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
                if (this.StringValue != null)
                    hash = hash * 59 + this.StringValue.GetHashCode();

                if (this.BooleanValue != null)
                    hash = hash * 59 + this.BooleanValue.GetHashCode();

                if (this.IntegerValue != null)
                    hash = hash * 59 + this.IntegerValue.GetHashCode();

                if (this.DecimalValue != null)
                    hash = hash * 59 + this.DecimalValue.GetHashCode();

                return hash;
            }
        }
    }

}
