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
    /// AgentScheduleBidScheduleSetResponse
    /// </summary>
    [DataContract]
    public partial class AgentScheduleBidScheduleSetResponse :  IEquatable<AgentScheduleBidScheduleSetResponse>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentScheduleBidScheduleSetResponse" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AgentScheduleBidScheduleSetResponse() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgentScheduleBidScheduleSetResponse" /> class.
        /// </summary>
        /// <param name="DownloadUrl">The download URL to fetch the schedule set of the bid group to which the agent belongs (required).</param>
        /// <param name="DownloadTemplate">Schedule sets always come through downloadUrl, the schema included here is just for documentation.</param>
        public AgentScheduleBidScheduleSetResponse(string DownloadUrl = null, BidGroupScheduleSet DownloadTemplate = null)
        {
            this.DownloadUrl = DownloadUrl;
            this.DownloadTemplate = DownloadTemplate;
            
        }
        


        /// <summary>
        /// The download URL to fetch the schedule set of the bid group to which the agent belongs
        /// </summary>
        /// <value>The download URL to fetch the schedule set of the bid group to which the agent belongs</value>
        [DataMember(Name="downloadUrl", EmitDefaultValue=false)]
        public string DownloadUrl { get; set; }



        /// <summary>
        /// Schedule sets always come through downloadUrl, the schema included here is just for documentation
        /// </summary>
        /// <value>Schedule sets always come through downloadUrl, the schema included here is just for documentation</value>
        [DataMember(Name="downloadTemplate", EmitDefaultValue=false)]
        public BidGroupScheduleSet DownloadTemplate { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgentScheduleBidScheduleSetResponse {\n");

            sb.Append("  DownloadUrl: ").Append(DownloadUrl).Append("\n");
            sb.Append("  DownloadTemplate: ").Append(DownloadTemplate).Append("\n");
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
            return this.Equals(obj as AgentScheduleBidScheduleSetResponse);
        }

        /// <summary>
        /// Returns true if AgentScheduleBidScheduleSetResponse instances are equal
        /// </summary>
        /// <param name="other">Instance of AgentScheduleBidScheduleSetResponse to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgentScheduleBidScheduleSetResponse other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.DownloadUrl == other.DownloadUrl ||
                    this.DownloadUrl != null &&
                    this.DownloadUrl.Equals(other.DownloadUrl)
                ) &&
                (
                    this.DownloadTemplate == other.DownloadTemplate ||
                    this.DownloadTemplate != null &&
                    this.DownloadTemplate.Equals(other.DownloadTemplate)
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
                if (this.DownloadUrl != null)
                    hash = hash * 59 + this.DownloadUrl.GetHashCode();

                if (this.DownloadTemplate != null)
                    hash = hash * 59 + this.DownloadTemplate.GetHashCode();

                return hash;
            }
        }
    }

}
