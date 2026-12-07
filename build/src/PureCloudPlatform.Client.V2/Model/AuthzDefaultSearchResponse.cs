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
    /// AuthzDefaultSearchResponse
    /// </summary>
    [DataContract]
    public partial class AuthzDefaultSearchResponse :  IEquatable<AuthzDefaultSearchResponse>
    {
        /// <summary>
        /// The itemType for default search criteria.
        /// </summary>
        /// <value>The itemType for default search criteria.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ItemTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Conversation for "Conversation"
            /// </summary>
            [EnumMember(Value = "Conversation")]
            Conversation,
            
            /// <summary>
            /// Enum Transcript for "Transcript"
            /// </summary>
            [EnumMember(Value = "Transcript")]
            Transcript,
            
            /// <summary>
            /// Enum Evaluation for "Evaluation"
            /// </summary>
            [EnumMember(Value = "Evaluation")]
            Evaluation,
            
            /// <summary>
            /// Enum Workitem for "Workitem"
            /// </summary>
            [EnumMember(Value = "Workitem")]
            Workitem
        }
        /// <summary>
        /// The itemType for default search criteria.
        /// </summary>
        /// <value>The itemType for default search criteria.</value>
        [DataMember(Name="itemType", EmitDefaultValue=false)]
        public ItemTypeEnum? ItemType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthzDefaultSearchResponse" /> class.
        /// </summary>
        /// <param name="Schema">The schema for default search criteria..</param>
        /// <param name="ItemType">The itemType for default search criteria..</param>
        /// <param name="AttributeName">The attributeName for default search criteria..</param>
        public AuthzDefaultSearchResponse(DomainEntityRef Schema = null, ItemTypeEnum? ItemType = null, string AttributeName = null)
        {
            this.Schema = Schema;
            this.ItemType = ItemType;
            this.AttributeName = AttributeName;
            
        }
        


        /// <summary>
        /// The schema for default search criteria.
        /// </summary>
        /// <value>The schema for default search criteria.</value>
        [DataMember(Name="schema", EmitDefaultValue=false)]
        public DomainEntityRef Schema { get; set; }





        /// <summary>
        /// The attributeName for default search criteria.
        /// </summary>
        /// <value>The attributeName for default search criteria.</value>
        [DataMember(Name="attributeName", EmitDefaultValue=false)]
        public string AttributeName { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AuthzDefaultSearchResponse {\n");

            sb.Append("  Schema: ").Append(Schema).Append("\n");
            sb.Append("  ItemType: ").Append(ItemType).Append("\n");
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
            return this.Equals(obj as AuthzDefaultSearchResponse);
        }

        /// <summary>
        /// Returns true if AuthzDefaultSearchResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of AuthzDefaultSearchResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AuthzDefaultSearchResponse other)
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
                    this.ItemType == other.ItemType ||
                    this.ItemType != null &&
                    this.ItemType.Equals(other.ItemType)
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
                if (this.Schema != null)
                    hash = hash * 59 + this.Schema.GetHashCode();

                if (this.ItemType != null)
                    hash = hash * 59 + this.ItemType.GetHashCode();

                if (this.AttributeName != null)
                    hash = hash * 59 + this.AttributeName.GetHashCode();

                return hash;
            }
        }
    }

}
