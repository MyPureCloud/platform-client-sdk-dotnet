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
    /// ContactSearchCountResponse
    /// </summary>
    [DataContract]
    public partial class ContactSearchCountResponse :  IEquatable<ContactSearchCountResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactSearchCountResponse" /> class.
        /// </summary>
        /// <param name="FilteredContacts">FilteredContacts.</param>
        public ContactSearchCountResponse(long? FilteredContacts = null)
        {
            this.FilteredContacts = FilteredContacts;
            
        }
        


        /// <summary>
        /// Gets or Sets FilteredContacts
        /// </summary>
        [DataMember(Name="filteredContacts", EmitDefaultValue=false)]
        public long? FilteredContacts { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ContactSearchCountResponse {\n");

            sb.Append("  FilteredContacts: ").Append(FilteredContacts).Append("\n");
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
            return this.Equals(obj as ContactSearchCountResponse);
        }

        /// <summary>
        /// Returns true if ContactSearchCountResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of ContactSearchCountResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ContactSearchCountResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FilteredContacts == other.FilteredContacts ||
                    this.FilteredContacts != null &&
                    this.FilteredContacts.Equals(other.FilteredContacts)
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
                if (this.FilteredContacts != null)
                    hash = hash * 59 + this.FilteredContacts.GetHashCode();

                return hash;
            }
        }
    }

}
