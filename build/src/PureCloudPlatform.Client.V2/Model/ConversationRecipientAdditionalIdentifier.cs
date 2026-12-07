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
    /// Additional identifiers for describing messaging recipient.
    /// </summary>
    [DataContract]
    public partial class ConversationRecipientAdditionalIdentifier :  IEquatable<ConversationRecipientAdditionalIdentifier>
    {
        /// <summary>
        /// Type of the Identifier
        /// </summary>
        /// <value>Type of the Identifier</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Deployment for "Deployment"
            /// </summary>
            [EnumMember(Value = "Deployment")]
            Deployment,
            
            /// <summary>
            /// Enum Subject for "Subject"
            /// </summary>
            [EnumMember(Value = "Subject")]
            Subject,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown,
            
            /// <summary>
            /// Enum Topic for "Topic"
            /// </summary>
            [EnumMember(Value = "Topic")]
            Topic,
            
            /// <summary>
            /// Enum Ingestionrule for "IngestionRule"
            /// </summary>
            [EnumMember(Value = "IngestionRule")]
            Ingestionrule,
            
            /// <summary>
            /// Enum Ingestionruleversion for "IngestionRuleVersion"
            /// </summary>
            [EnumMember(Value = "IngestionRuleVersion")]
            Ingestionruleversion,
            
            /// <summary>
            /// Enum Phonenumber for "PhoneNumber"
            /// </summary>
            [EnumMember(Value = "PhoneNumber")]
            Phonenumber,
            
            /// <summary>
            /// Enum Bsuid for "Bsuid"
            /// </summary>
            [EnumMember(Value = "Bsuid")]
            Bsuid,
            
            /// <summary>
            /// Enum Parentbsuid for "ParentBsuid"
            /// </summary>
            [EnumMember(Value = "ParentBsuid")]
            Parentbsuid,
            
            /// <summary>
            /// Enum Username for "Username"
            /// </summary>
            [EnumMember(Value = "Username")]
            Username
        }
        /// <summary>
        /// Type of the Identifier
        /// </summary>
        /// <value>Type of the Identifier</value>
        [DataMember(Name="type", EmitDefaultValue=false)]
        public TypeEnum? Type { get; private set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationRecipientAdditionalIdentifier" /> class.
        /// </summary>
        public ConversationRecipientAdditionalIdentifier()
        {
            
        }
        




        /// <summary>
        /// The Identifier value.
        /// </summary>
        /// <value>The Identifier value.</value>
        [DataMember(Name="value", EmitDefaultValue=false)]
        public string Value { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationRecipientAdditionalIdentifier {\n");

            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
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
            return this.Equals(obj as ConversationRecipientAdditionalIdentifier);
        }

        /// <summary>
        /// Returns true if ConversationRecipientAdditionalIdentifier instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationRecipientAdditionalIdentifier to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationRecipientAdditionalIdentifier other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Type == other.Type ||
                    this.Type != null &&
                    this.Type.Equals(other.Type)
                ) &&
                (
                    this.Value == other.Value ||
                    this.Value != null &&
                    this.Value.Equals(other.Value)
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
                if (this.Type != null)
                    hash = hash * 59 + this.Type.GetHashCode();

                if (this.Value != null)
                    hash = hash * 59 + this.Value.GetHashCode();

                return hash;
            }
        }
    }

}
