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
    /// RfcMetadata
    /// </summary>
    [DataContract]
    public partial class RfcMetadata :  IEquatable<RfcMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RfcMetadata" /> class.
        /// </summary>
        /// <param name="RfcName">The reason for contact name..</param>
        /// <param name="ConversationCount">The number of conversations..</param>
        public RfcMetadata(string RfcName = null, int? ConversationCount = null)
        {
            this.RfcName = RfcName;
            this.ConversationCount = ConversationCount;
            
        }
        


        /// <summary>
        /// The reason for contact name.
        /// </summary>
        /// <value>The reason for contact name.</value>
        [DataMember(Name="rfcName", EmitDefaultValue=false)]
        public string RfcName { get; set; }



        /// <summary>
        /// The number of conversations.
        /// </summary>
        /// <value>The number of conversations.</value>
        [DataMember(Name="conversationCount", EmitDefaultValue=false)]
        public int? ConversationCount { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class RfcMetadata {\n");

            sb.Append("  RfcName: ").Append(RfcName).Append("\n");
            sb.Append("  ConversationCount: ").Append(ConversationCount).Append("\n");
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
            return this.Equals(obj as RfcMetadata);
        }

        /// <summary>
        /// Returns true if RfcMetadata instances are equal
        /// </summary>
        /// <param name="other">Instance of RfcMetadata to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RfcMetadata other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.RfcName == other.RfcName ||
                    this.RfcName != null &&
                    this.RfcName.Equals(other.RfcName)
                ) &&
                (
                    this.ConversationCount == other.ConversationCount ||
                    this.ConversationCount != null &&
                    this.ConversationCount.Equals(other.ConversationCount)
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

                if (this.ConversationCount != null)
                    hash = hash * 59 + this.ConversationCount.GetHashCode();

                return hash;
            }
        }
    }

}
