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
    /// CapabilitiesActionLimitInfo
    /// </summary>
    [DataContract]
    public partial class CapabilitiesActionLimitInfo :  IEquatable<CapabilitiesActionLimitInfo>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesActionLimitInfo" /> class.
        /// </summary>
        public CapabilitiesActionLimitInfo()
        {
            
        }
        


        /// <summary>
        /// The maximum number of file attachments allowed per response
        /// </summary>
        /// <value>The maximum number of file attachments allowed per response</value>
        [DataMember(Name="fileAttachmentsPerResponseMax", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition FileAttachmentsPerResponseMax { get; private set; }



        /// <summary>
        /// The maximum number of times an action can be executed per flow instance
        /// </summary>
        /// <value>The maximum number of times an action can be executed per flow instance</value>
        [DataMember(Name="invocationsPerFlowMax", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition InvocationsPerFlowMax { get; private set; }



        /// <summary>
        /// The maximum number of iterations allowed per loop action instance
        /// </summary>
        /// <value>The maximum number of iterations allowed per loop action instance</value>
        [DataMember(Name="loopCountMax", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition LoopCountMax { get; private set; }



        /// <summary>
        /// The maximum number of times a Send Notification action can be executed per flow instance for chat notifications
        /// </summary>
        /// <value>The maximum number of times a Send Notification action can be executed per flow instance for chat notifications</value>
        [DataMember(Name="notificationTypeChatInvocationsPerFlowMax", EmitDefaultValue=false)]
        public CapabilitiesLimitCondition NotificationTypeChatInvocationsPerFlowMax { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesActionLimitInfo {\n");

            sb.Append("  FileAttachmentsPerResponseMax: ").Append(FileAttachmentsPerResponseMax).Append("\n");
            sb.Append("  InvocationsPerFlowMax: ").Append(InvocationsPerFlowMax).Append("\n");
            sb.Append("  LoopCountMax: ").Append(LoopCountMax).Append("\n");
            sb.Append("  NotificationTypeChatInvocationsPerFlowMax: ").Append(NotificationTypeChatInvocationsPerFlowMax).Append("\n");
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
            return this.Equals(obj as CapabilitiesActionLimitInfo);
        }

        /// <summary>
        /// Returns true if CapabilitiesActionLimitInfo instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesActionLimitInfo to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesActionLimitInfo other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FileAttachmentsPerResponseMax == other.FileAttachmentsPerResponseMax ||
                    this.FileAttachmentsPerResponseMax != null &&
                    this.FileAttachmentsPerResponseMax.Equals(other.FileAttachmentsPerResponseMax)
                ) &&
                (
                    this.InvocationsPerFlowMax == other.InvocationsPerFlowMax ||
                    this.InvocationsPerFlowMax != null &&
                    this.InvocationsPerFlowMax.Equals(other.InvocationsPerFlowMax)
                ) &&
                (
                    this.LoopCountMax == other.LoopCountMax ||
                    this.LoopCountMax != null &&
                    this.LoopCountMax.Equals(other.LoopCountMax)
                ) &&
                (
                    this.NotificationTypeChatInvocationsPerFlowMax == other.NotificationTypeChatInvocationsPerFlowMax ||
                    this.NotificationTypeChatInvocationsPerFlowMax != null &&
                    this.NotificationTypeChatInvocationsPerFlowMax.Equals(other.NotificationTypeChatInvocationsPerFlowMax)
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
                if (this.FileAttachmentsPerResponseMax != null)
                    hash = hash * 59 + this.FileAttachmentsPerResponseMax.GetHashCode();

                if (this.InvocationsPerFlowMax != null)
                    hash = hash * 59 + this.InvocationsPerFlowMax.GetHashCode();

                if (this.LoopCountMax != null)
                    hash = hash * 59 + this.LoopCountMax.GetHashCode();

                if (this.NotificationTypeChatInvocationsPerFlowMax != null)
                    hash = hash * 59 + this.NotificationTypeChatInvocationsPerFlowMax.GetHashCode();

                return hash;
            }
        }
    }

}
