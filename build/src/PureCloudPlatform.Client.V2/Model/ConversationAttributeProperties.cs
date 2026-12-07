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
    /// ConversationAttributeProperties
    /// </summary>
    [DataContract]
    public partial class ConversationAttributeProperties :  IEquatable<ConversationAttributeProperties>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationAttributeProperties" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ConversationAttributeProperties() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationAttributeProperties" /> class.
        /// </summary>
        /// <param name="Schema">Schema that defines attributes. (required).</param>
        /// <param name="Name">Attribute name. (required).</param>
        public ConversationAttributeProperties(ConversationSchemaReference Schema = null, string Name = null)
        {
            this.Schema = Schema;
            this.Name = Name;
            
        }
        


        /// <summary>
        /// Schema that defines attributes.
        /// </summary>
        /// <value>Schema that defines attributes.</value>
        [DataMember(Name="schema", EmitDefaultValue=false)]
        public ConversationSchemaReference Schema { get; set; }



        /// <summary>
        /// Attribute name.
        /// </summary>
        /// <value>Attribute name.</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationAttributeProperties {\n");

            sb.Append("  Schema: ").Append(Schema).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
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
            return this.Equals(obj as ConversationAttributeProperties);
        }

        /// <summary>
        /// Returns true if ConversationAttributeProperties instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationAttributeProperties to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationAttributeProperties other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Schema == other.Schema ||
                    this.Schema != null &&
                    this.Schema.Equals(other.Schema)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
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
                if (this.Schema != null)
                    hash = hash * 59 + this.Schema.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                return hash;
            }
        }
    }

}
