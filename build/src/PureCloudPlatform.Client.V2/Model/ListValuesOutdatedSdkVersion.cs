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
    /// ListValuesOutdatedSdkVersion
    /// ListValuesOutdatedSdkVersion is a child class of ListValues.
    /// ListValuesOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new child class variant has been added to the ListValues class, in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    [DataContract]
    public partial class ListValuesOutdatedSdkVersion : ListValues,  IEquatable<ListValuesOutdatedSdkVersion>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ListValuesOutdatedSdkVersion" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ListValuesOutdatedSdkVersion() {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListValuesOutdatedSdkVersion" /> class.
        /// </summary>
        /// <param name="Type">Validation type discriminator..</param>
        public ListValuesOutdatedSdkVersion(
            string Type = null
        )
        {
            this.Type = Type;
        }
        
        /// <summary>
        /// Validation type discriminator.
        /// </summary>
        /// <value>Validation type discriminator.</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        [JsonProperty("type")]
        public override string Type { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListValuesOutdatedSdkVersion {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }
  
        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public  new string ToJson()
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
            return this.Equals(obj as ListValuesOutdatedSdkVersion);
        }

        /// <summary>
        /// Returns true if ListValuesOutdatedSdkVersion instances are equal
        /// </summary>
        /// <param name="other">Instance of ListValuesOutdatedSdkVersion to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ListValuesOutdatedSdkVersion other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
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
                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                return hash;
            }
        }
    }

}
