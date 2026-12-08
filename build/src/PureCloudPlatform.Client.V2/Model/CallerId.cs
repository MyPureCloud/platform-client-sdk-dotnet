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
    /// The caller ID to show to the remote party. The customNumber field must be non-null and non-empty.
    /// </summary>
    [DataContract]
    public partial class CallerId :  IEquatable<CallerId>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="CallerId" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CallerId() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CallerId" /> class.
        /// </summary>
        /// <param name="CustomNumber">The custom number to be shown to the remote party (required).</param>
        public CallerId(string CustomNumber = null)
        {
            this.CustomNumber = CustomNumber;
            
        }
        


        /// <summary>
        /// The custom number to be shown to the remote party
        /// </summary>
        /// <value>The custom number to be shown to the remote party</value>
        [DataMember(Name="customNumber", EmitDefaultValue=false)]
        public string CustomNumber { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CallerId {\n");

            sb.Append("  CustomNumber: ").Append(CustomNumber).Append("\n");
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
            return this.Equals(obj as CallerId);
        }

        /// <summary>
        /// Returns true if CallerId instances are equal
        /// </summary>
        /// <param name="other">Instance of CallerId to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CallerId other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.CustomNumber == other.CustomNumber ||
                    this.CustomNumber != null &&
                    this.CustomNumber.Equals(other.CustomNumber)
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

                return hash;
            }
        }
    }

}
