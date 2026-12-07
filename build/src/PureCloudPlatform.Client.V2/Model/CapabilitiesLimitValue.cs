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
    /// CapabilitiesLimitValue
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLimitValue :  IEquatable<CapabilitiesLimitValue>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLimitValue" /> class.
        /// </summary>
        public CapabilitiesLimitValue()
        {
            
        }
        


        /// <summary>
        /// The resolved integer limit value for the organization
        /// </summary>
        /// <value>The resolved integer limit value for the organization</value>
        [DataMember(Name="integerValue", EmitDefaultValue=false)]
        public int? IntegerValue { get; private set; }



        /// <summary>
        /// The resolved string limit value for the organization
        /// </summary>
        /// <value>The resolved string limit value for the organization</value>
        [DataMember(Name="stringValue", EmitDefaultValue=false)]
        public string StringValue { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLimitValue {\n");

            sb.Append("  IntegerValue: ").Append(IntegerValue).Append("\n");
            sb.Append("  StringValue: ").Append(StringValue).Append("\n");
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
            return this.Equals(obj as CapabilitiesLimitValue);
        }

        /// <summary>
        /// Returns true if CapabilitiesLimitValue instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLimitValue to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLimitValue other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IntegerValue == other.IntegerValue ||
                    this.IntegerValue != null &&
                    this.IntegerValue.Equals(other.IntegerValue)
                ) &&
                (
                    this.StringValue == other.StringValue ||
                    this.StringValue != null &&
                    this.StringValue.Equals(other.StringValue)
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
                if (this.IntegerValue != null)
                    hash = hash * 59 + this.IntegerValue.GetHashCode();

                if (this.StringValue != null)
                    hash = hash * 59 + this.StringValue.GetHashCode();

                return hash;
            }
        }
    }

}
