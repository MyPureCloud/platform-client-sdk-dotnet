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
    /// A flow ranked within an effort score top flows panel
    /// </summary>
    [DataContract]
    public partial class EffortScoreFlow :  IEquatable<EffortScoreFlow>
    {
        /// <summary>
        /// The type of the flow
        /// </summary>
        /// <value>The type of the flow</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum SchemaFlowTypeEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Inboundshortmessage for "InboundShortMessage"
            /// </summary>
            [EnumMember(Value = "InboundShortMessage")]
            Inboundshortmessage,
            
            /// <summary>
            /// Enum Inboundchat for "InboundChat"
            /// </summary>
            [EnumMember(Value = "InboundChat")]
            Inboundchat,
            
            /// <summary>
            /// Enum Inboundemail for "InboundEmail"
            /// </summary>
            [EnumMember(Value = "InboundEmail")]
            Inboundemail,
            
            /// <summary>
            /// Enum Inboundcall for "InboundCall"
            /// </summary>
            [EnumMember(Value = "InboundCall")]
            Inboundcall,
            
            /// <summary>
            /// Enum Outboundcall for "OutboundCall"
            /// </summary>
            [EnumMember(Value = "OutboundCall")]
            Outboundcall,
            
            /// <summary>
            /// Enum Securecall for "SecureCall"
            /// </summary>
            [EnumMember(Value = "SecureCall")]
            Securecall,
            
            /// <summary>
            /// Enum Voice for "Voice"
            /// </summary>
            [EnumMember(Value = "Voice")]
            Voice,
            
            /// <summary>
            /// Enum Digitalbot for "DigitalBot"
            /// </summary>
            [EnumMember(Value = "DigitalBot")]
            Digitalbot,
            
            /// <summary>
            /// Enum Bot for "Bot"
            /// </summary>
            [EnumMember(Value = "Bot")]
            Bot
        }
        /// <summary>
        /// The type of the flow
        /// </summary>
        /// <value>The type of the flow</value>
        [DataMember(Name="schemaFlowType", EmitDefaultValue=false)]
        public SchemaFlowTypeEnum? SchemaFlowType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreFlow" /> class.
        /// </summary>
        /// <param name="Flow">The flow.</param>
        /// <param name="SchemaFlowType">The type of the flow.</param>
        /// <param name="Count">Conversations or customers that used the flow, depending on the containing ranking.</param>
        public EffortScoreFlow(AddressableEntityRef Flow = null, SchemaFlowTypeEnum? SchemaFlowType = null, int? Count = null)
        {
            this.Flow = Flow;
            this.SchemaFlowType = SchemaFlowType;
            this.Count = Count;
            
        }
        


        /// <summary>
        /// The flow
        /// </summary>
        /// <value>The flow</value>
        [DataMember(Name="flow", EmitDefaultValue=false)]
        public AddressableEntityRef Flow { get; set; }





        /// <summary>
        /// Conversations or customers that used the flow, depending on the containing ranking
        /// </summary>
        /// <value>Conversations or customers that used the flow, depending on the containing ranking</value>
        [DataMember(Name="count", EmitDefaultValue=false)]
        public int? Count { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreFlow {\n");

            sb.Append("  Flow: ").Append(Flow).Append("\n");
            sb.Append("  SchemaFlowType: ").Append(SchemaFlowType).Append("\n");
            sb.Append("  Count: ").Append(Count).Append("\n");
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
            return this.Equals(obj as EffortScoreFlow);
        }

        /// <summary>
        /// Returns true if EffortScoreFlow instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreFlow to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreFlow other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Flow == other.Flow ||
                    this.Flow != null &&
                    this.Flow.Equals(other.Flow)
                ) &&
                (
                    this.SchemaFlowType == other.SchemaFlowType ||
                    this.SchemaFlowType != null &&
                    this.SchemaFlowType.Equals(other.SchemaFlowType)
                ) &&
                (
                    this.Count == other.Count ||
                    this.Count != null &&
                    this.Count.Equals(other.Count)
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
                if (this.Flow != null)
                    hash = hash * 59 + this.Flow.GetHashCode();

                if (this.SchemaFlowType != null)
                    hash = hash * 59 + this.SchemaFlowType.GetHashCode();

                if (this.Count != null)
                    hash = hash * 59 + this.Count.GetHashCode();

                return hash;
            }
        }
    }

}
