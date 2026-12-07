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
    /// GenerateEntryRequest
    /// </summary>
    [DataContract]
    public partial class GenerateEntryRequest :  IEquatable<GenerateEntryRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateEntryRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected GenerateEntryRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateEntryRequest" /> class.
        /// </summary>
        /// <param name="RfcName">The name of the RFC (Reason For Contact). (required).</param>
        public GenerateEntryRequest(string RfcName = null)
        {
            this.RfcName = RfcName;
            
        }
        


        /// <summary>
        /// The name of the RFC (Reason For Contact).
        /// </summary>
        /// <value>The name of the RFC (Reason For Contact).</value>
        [DataMember(Name="rfcName", EmitDefaultValue=false)]
        public string RfcName { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class GenerateEntryRequest {\n");

            sb.Append("  RfcName: ").Append(RfcName).Append("\n");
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
            return this.Equals(obj as GenerateEntryRequest);
        }

        /// <summary>
        /// Returns true if GenerateEntryRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of GenerateEntryRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(GenerateEntryRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.RfcName == other.RfcName ||
                    this.RfcName != null &&
                    this.RfcName.Equals(other.RfcName)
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
                if (this.RfcName != null)
                    hash = hash * 59 + this.RfcName.GetHashCode();

                return hash;
            }
        }
    }

}
