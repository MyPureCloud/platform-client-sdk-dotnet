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
    /// AuthzDefaultSearchRequest
    /// </summary>
    [DataContract]
    public partial class AuthzDefaultSearchRequest :  IEquatable<AuthzDefaultSearchRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthzDefaultSearchRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AuthzDefaultSearchRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthzDefaultSearchRequest" /> class.
        /// </summary>
        /// <param name="SchemaName">The schema name for the custom user attribute (required).</param>
        /// <param name="AttributeName">The attribute name for the custom user attribute (required).</param>
        public AuthzDefaultSearchRequest(string SchemaName = null, string AttributeName = null)
        {
            this.SchemaName = SchemaName;
            this.AttributeName = AttributeName;
            
        }
        


        /// <summary>
        /// The schema name for the custom user attribute
        /// </summary>
        /// <value>The schema name for the custom user attribute</value>
        [DataMember(Name="schemaName", EmitDefaultValue=false)]
        public string SchemaName { get; set; }



        /// <summary>
        /// The attribute name for the custom user attribute
        /// </summary>
        /// <value>The attribute name for the custom user attribute</value>
        [DataMember(Name="attributeName", EmitDefaultValue=false)]
        public string AttributeName { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AuthzDefaultSearchRequest {\n");

            sb.Append("  SchemaName: ").Append(SchemaName).Append("\n");
            sb.Append("  AttributeName: ").Append(AttributeName).Append("\n");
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
            return this.Equals(obj as AuthzDefaultSearchRequest);
        }

        /// <summary>
        /// Returns true if AuthzDefaultSearchRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of AuthzDefaultSearchRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AuthzDefaultSearchRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SchemaName == other.SchemaName ||
                    this.SchemaName != null &&
                    this.SchemaName.Equals(other.SchemaName)
                ) &&
                (
                    this.AttributeName == other.AttributeName ||
                    this.AttributeName != null &&
                    this.AttributeName.Equals(other.AttributeName)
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
                if (this.SchemaName != null)
                    hash = hash * 59 + this.SchemaName.GetHashCode();

                if (this.AttributeName != null)
                    hash = hash * 59 + this.AttributeName.GetHashCode();

                return hash;
            }
        }
    }

}
