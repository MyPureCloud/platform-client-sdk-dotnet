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
    /// CampaignRuleCampaignRunTimeSettings
    /// </summary>
    [DataContract]
    public partial class CampaignRuleCampaignRunTimeSettings :  IEquatable<CampaignRuleCampaignRunTimeSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignRuleCampaignRunTimeSettings" /> class.
        /// </summary>
        /// <param name="IncludeWaitingTime">When true counts all campaign running time, otherwise only running time that a campaign was not waiting. Default: true.</param>
        public CampaignRuleCampaignRunTimeSettings(bool? IncludeWaitingTime = null)
        {
            this.IncludeWaitingTime = IncludeWaitingTime;
            
        }
        


        /// <summary>
        /// When true counts all campaign running time, otherwise only running time that a campaign was not waiting. Default: true
        /// </summary>
        /// <value>When true counts all campaign running time, otherwise only running time that a campaign was not waiting. Default: true</value>
        [DataMember(Name="includeWaitingTime", EmitDefaultValue=false)]
        public bool? IncludeWaitingTime { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CampaignRuleCampaignRunTimeSettings {\n");

            sb.Append("  IncludeWaitingTime: ").Append(IncludeWaitingTime).Append("\n");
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
            return this.Equals(obj as CampaignRuleCampaignRunTimeSettings);
        }

        /// <summary>
        /// Returns true if CampaignRuleCampaignRunTimeSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of CampaignRuleCampaignRunTimeSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CampaignRuleCampaignRunTimeSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.IncludeWaitingTime == other.IncludeWaitingTime ||
                    this.IncludeWaitingTime != null &&
                    this.IncludeWaitingTime.Equals(other.IncludeWaitingTime)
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
                if (this.IncludeWaitingTime != null)
                    hash = hash * 59 + this.IncludeWaitingTime.GetHashCode();

                return hash;
            }
        }
    }

}
