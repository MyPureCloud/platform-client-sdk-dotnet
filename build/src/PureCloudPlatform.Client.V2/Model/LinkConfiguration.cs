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
    /// LinkConfiguration
    /// </summary>
    [DataContract]
    public partial class LinkConfiguration :  IEquatable<LinkConfiguration>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkConfiguration" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected LinkConfiguration() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="LinkConfiguration" /> class.
        /// </summary>
        /// <param name="UriTemplate">Should be a valid URL (including the http/https protocol, port, and path [if any]). Leading and trailing whitespace stripped. Max 400 characters. (required).</param>
        public LinkConfiguration(string UriTemplate = null)
        {
            this.UriTemplate = UriTemplate;
            
        }
        


        /// <summary>
        /// Should be a valid URL (including the http/https protocol, port, and path [if any]). Leading and trailing whitespace stripped. Max 400 characters.
        /// </summary>
        /// <value>Should be a valid URL (including the http/https protocol, port, and path [if any]). Leading and trailing whitespace stripped. Max 400 characters.</value>
        [DataMember(Name="uriTemplate", EmitDefaultValue=false)]
        public string UriTemplate { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class LinkConfiguration {\n");

            sb.Append("  UriTemplate: ").Append(UriTemplate).Append("\n");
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
            return this.Equals(obj as LinkConfiguration);
        }

        /// <summary>
        /// Returns true if LinkConfiguration instances are equal
        /// </summary>
        /// <param name="other">Instance of LinkConfiguration to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(LinkConfiguration other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.UriTemplate == other.UriTemplate ||
                    this.UriTemplate != null &&
                    this.UriTemplate.Equals(other.UriTemplate)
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
                if (this.UriTemplate != null)
                    hash = hash * 59 + this.UriTemplate.GetHashCode();

                return hash;
            }
        }
    }

}
