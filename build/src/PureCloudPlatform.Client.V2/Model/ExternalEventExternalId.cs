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
    /// ExternalEventExternalId
    /// </summary>
    [DataContract]
    public partial class ExternalEventExternalId :  IEquatable<ExternalEventExternalId>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalEventExternalId" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ExternalEventExternalId() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalEventExternalId" /> class.
        /// </summary>
        /// <param name="Value">The value of the identifier. (required).</param>
        /// <param name="ExternalSourceId">The id of the external source. (required).</param>
        public ExternalEventExternalId(string Value = null, string ExternalSourceId = null)
        {
            this.Value = Value;
            this.ExternalSourceId = ExternalSourceId;
            
        }
        


        /// <summary>
        /// The value of the identifier.
        /// </summary>
        /// <value>The value of the identifier.</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public string Value { get; set; }



        /// <summary>
        /// The id of the external source.
        /// </summary>
        /// <value>The id of the external source.</value>
        [DataMember(Name="externalSourceId", EmitDefaultValue=false)]
        public string ExternalSourceId { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ExternalEventExternalId {\n");

            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  ExternalSourceId: ").Append(ExternalSourceId).Append("\n");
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
            return this.Equals(obj as ExternalEventExternalId);
        }

        /// <summary>
        /// Returns true if ExternalEventExternalId instances are equal
        /// </summary>
        /// <param name="other">Instance of ExternalEventExternalId to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ExternalEventExternalId other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
                ) &&
                (
                    this.ExternalSourceId == other.ExternalSourceId ||
                    this.ExternalSourceId != null &&
                    this.ExternalSourceId.Equals(other.ExternalSourceId)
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
                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                if (this.ExternalSourceId != null)
                    hash = hash * 59 + this.ExternalSourceId.GetHashCode();

                return hash;
            }
        }
    }

}
