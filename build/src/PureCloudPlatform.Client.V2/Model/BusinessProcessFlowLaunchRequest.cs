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
    /// Parameters for launching a business process flow.
    /// </summary>
    [DataContract]
    public partial class BusinessProcessFlowLaunchRequest :  IEquatable<BusinessProcessFlowLaunchRequest>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="BusinessProcessFlowLaunchRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected BusinessProcessFlowLaunchRequest() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="BusinessProcessFlowLaunchRequest" /> class.
        /// </summary>
        /// <param name="FlowId">ID of the business process flow to launch. (required).</param>
        /// <param name="FlowVersion">The version of the flow to launch. Omit this value (or supply null/empty) to use the latest published version. Supply &#39;debug&#39; to launch the flow&#39;s current debug version..</param>
        /// <param name="InputData">Input values to the flow. Valid values are defined by a flow&#39;s input JSON schema..</param>
        /// <param name="FlowInstanceName">The execution name to give this flow instance. Execution names can be given when launching workflows and business process flows at the time of launch. The name cannot be longer than 180 characters or contain any of these characters: . { } ?.</param>
        /// <param name="ConversationId">The ID of the conversation this flow execution is related to..</param>
        /// <param name="Language">The language to run the flow in, specified as a language tag, for example en-US. The language tag is matched case-insensitively against the flow&#39;s supported languages. If no match is found, the flow&#39;s configured default language is used at runtime..</param>
        public BusinessProcessFlowLaunchRequest(string FlowId = null, string FlowVersion = null, Dictionary<string, Object> InputData = null, string FlowInstanceName = null, string ConversationId = null, string Language = null)
        {
            this.FlowId = FlowId;
            this.FlowVersion = FlowVersion;
            this.InputData = InputData;
            this.FlowInstanceName = FlowInstanceName;
            this.ConversationId = ConversationId;
            this.Language = Language;
            
        }
        


        /// <summary>
        /// ID of the business process flow to launch.
        /// </summary>
        /// <value>ID of the business process flow to launch.</value>
        [DataMember(Name="flowId", EmitDefaultValue=false)]
        public string FlowId { get; set; }



        /// <summary>
        /// The version of the flow to launch. Omit this value (or supply null/empty) to use the latest published version. Supply &#39;debug&#39; to launch the flow&#39;s current debug version.
        /// </summary>
        /// <value>The version of the flow to launch. Omit this value (or supply null/empty) to use the latest published version. Supply &#39;debug&#39; to launch the flow&#39;s current debug version.</value>
        [DataMember(Name="flowVersion", EmitDefaultValue=false)]
        public string FlowVersion { get; set; }



        /// <summary>
        /// Input values to the flow. Valid values are defined by a flow&#39;s input JSON schema.
        /// </summary>
        /// <value>Input values to the flow. Valid values are defined by a flow&#39;s input JSON schema.</value>
        [DataMember(Name="inputData", EmitDefaultValue=false)]
        public Dictionary<string, Object> InputData { get; set; }



        /// <summary>
        /// The execution name to give this flow instance. Execution names can be given when launching workflows and business process flows at the time of launch. The name cannot be longer than 180 characters or contain any of these characters: . { } ?
        /// </summary>
        /// <value>The execution name to give this flow instance. Execution names can be given when launching workflows and business process flows at the time of launch. The name cannot be longer than 180 characters or contain any of these characters: . { } ?</value>
        [DataMember(Name="flowInstanceName", EmitDefaultValue=false)]
        public string FlowInstanceName { get; set; }



        /// <summary>
        /// The ID of the conversation this flow execution is related to.
        /// </summary>
        /// <value>The ID of the conversation this flow execution is related to.</value>
        [DataMember(Name="conversationId", EmitDefaultValue=false)]
        public string ConversationId { get; set; }



        /// <summary>
        /// The language to run the flow in, specified as a language tag, for example en-US. The language tag is matched case-insensitively against the flow&#39;s supported languages. If no match is found, the flow&#39;s configured default language is used at runtime.
        /// </summary>
        /// <value>The language to run the flow in, specified as a language tag, for example en-US. The language tag is matched case-insensitively against the flow&#39;s supported languages. If no match is found, the flow&#39;s configured default language is used at runtime.</value>
        [DataMember(Name="language", EmitDefaultValue=false)]
        public string Language { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BusinessProcessFlowLaunchRequest {\n");

            sb.Append("  FlowId: ").Append(FlowId).Append("\n");
            sb.Append("  FlowVersion: ").Append(FlowVersion).Append("\n");
            sb.Append("  InputData: ").Append(InputData).Append("\n");
            sb.Append("  FlowInstanceName: ").Append(FlowInstanceName).Append("\n");
            sb.Append("  ConversationId: ").Append(ConversationId).Append("\n");
            sb.Append("  Language: ").Append(Language).Append("\n");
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
            return this.Equals(obj as BusinessProcessFlowLaunchRequest);
        }

        /// <summary>
        /// Returns true if BusinessProcessFlowLaunchRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of BusinessProcessFlowLaunchRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(BusinessProcessFlowLaunchRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.FlowId == other.FlowId ||
                    this.FlowId != null &&
                    this.FlowId.Equals(other.FlowId)
                ) &&
                (
                    this.FlowVersion == other.FlowVersion ||
                    this.FlowVersion != null &&
                    this.FlowVersion.Equals(other.FlowVersion)
                ) &&
                (
                    this.InputData == other.InputData ||
                    this.InputData != null &&
                    this.InputData.SequenceEqual(other.InputData)
                ) &&
                (
                    this.FlowInstanceName == other.FlowInstanceName ||
                    this.FlowInstanceName != null &&
                    this.FlowInstanceName.Equals(other.FlowInstanceName)
                ) &&
                (
                    this.ConversationId == other.ConversationId ||
                    this.ConversationId != null &&
                    this.ConversationId.Equals(other.ConversationId)
                ) &&
                (
                    this.Language == other.Language ||
                    this.Language != null &&
                    this.Language.Equals(other.Language)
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
                if (this.FlowId != null)
                    hash = hash * 59 + this.FlowId.GetHashCode();

                if (this.FlowVersion != null)
                    hash = hash * 59 + this.FlowVersion.GetHashCode();

                if (this.InputData != null)
                    hash = hash * 59 + this.InputData.GetHashCode();

                if (this.FlowInstanceName != null)
                    hash = hash * 59 + this.FlowInstanceName.GetHashCode();

                if (this.ConversationId != null)
                    hash = hash * 59 + this.ConversationId.GetHashCode();

                if (this.Language != null)
                    hash = hash * 59 + this.Language.GetHashCode();

                return hash;
            }
        }
    }

}
