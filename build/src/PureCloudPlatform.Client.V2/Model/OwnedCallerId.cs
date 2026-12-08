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
    /// The caller ID to show to the remote party. Includes a reference to the owner and its type.
    /// </summary>
    [DataContract]
    public partial class OwnedCallerId :  IEquatable<OwnedCallerId>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="OwnedCallerId" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected OwnedCallerId() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="OwnedCallerId" /> class.
        /// </summary>
        /// <param name="CustomNumber">The custom number to be shown to the remote party (required).</param>
        /// <param name="Owner">A reference to the owner of this Caller ID (required).</param>
        public OwnedCallerId(string CustomNumber = null, CallerIdOwnerDomainEntityRef Owner = null)
        {
            this.CustomNumber = CustomNumber;
            this.Owner = Owner;
            
        }
        


        /// <summary>
        /// The custom number to be shown to the remote party
        /// </summary>
        /// <value>The custom number to be shown to the remote party</value>
        [DataMember(Name="customNumber", EmitDefaultValue=false)]
        public string CustomNumber { get; set; }



        /// <summary>
        /// A reference to the owner of this Caller ID
        /// </summary>
        /// <value>A reference to the owner of this Caller ID</value>
        [DataMember(Name="owner", EmitDefaultValue=false)]
        public CallerIdOwnerDomainEntityRef Owner { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class OwnedCallerId {\n");

            sb.Append("  CustomNumber: ").Append(CustomNumber).Append("\n");
            sb.Append("  Owner: ").Append(Owner).Append("\n");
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
            return this.Equals(obj as OwnedCallerId);
        }

        /// <summary>
        /// Returns true if OwnedCallerId instances are equal
        /// </summary>
        /// <param name="other">Instance of OwnedCallerId to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(OwnedCallerId other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.CustomNumber == other.CustomNumber ||
                    this.CustomNumber != null &&
                    this.CustomNumber.Equals(other.CustomNumber)
                ) &&
                (
                    this.Owner == other.Owner ||
                    this.Owner != null &&
                    this.Owner.Equals(other.Owner)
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
                if (this.CustomNumber != null)
                    hash = hash * 59 + this.CustomNumber.GetHashCode();

                if (this.Owner != null)
                    hash = hash * 59 + this.Owner.GetHashCode();

                return hash;
            }
        }
    }

}
