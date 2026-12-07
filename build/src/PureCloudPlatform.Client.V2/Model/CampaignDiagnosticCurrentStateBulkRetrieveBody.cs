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
    /// CampaignDiagnosticCurrentStateBulkRetrieveBody
    /// </summary>
    [DataContract]
    public partial class CampaignDiagnosticCurrentStateBulkRetrieveBody :  IEquatable<CampaignDiagnosticCurrentStateBulkRetrieveBody>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignDiagnosticCurrentStateBulkRetrieveBody" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CampaignDiagnosticCurrentStateBulkRetrieveBody() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignDiagnosticCurrentStateBulkRetrieveBody" /> class.
        /// </summary>
        /// <param name="CampaignIds">The IDs of the Campaigns to retrieve diagnostic state for. (required).</param>
        /// <param name="DivisionIds">DivisionIds.</param>
        public CampaignDiagnosticCurrentStateBulkRetrieveBody(List<string> CampaignIds = null, List<string> DivisionIds = null)
        {
            this.CampaignIds = CampaignIds;
            this.DivisionIds = DivisionIds;
            
        }
        


        /// <summary>
        /// The IDs of the Campaigns to retrieve diagnostic state for.
        /// </summary>
        /// <value>The IDs of the Campaigns to retrieve diagnostic state for.</value>
        [DataMember(Name="campaignIds", EmitDefaultValue=false)]
        public List<string> CampaignIds { get; set; }



        /// <summary>
        /// Gets or Sets DivisionIds
        /// </summary>
        [DataMember(Name="divisionIds", EmitDefaultValue=false)]
        public List<string> DivisionIds { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CampaignDiagnosticCurrentStateBulkRetrieveBody {\n");

            sb.Append("  CampaignIds: ").Append(CampaignIds).Append("\n");
            sb.Append("  DivisionIds: ").Append(DivisionIds).Append("\n");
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
            return this.Equals(obj as CampaignDiagnosticCurrentStateBulkRetrieveBody);
        }

        /// <summary>
        /// Returns true if CampaignDiagnosticCurrentStateBulkRetrieveBody instances are equal
        /// </summary>
        /// <param name="other">Instance of CampaignDiagnosticCurrentStateBulkRetrieveBody to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CampaignDiagnosticCurrentStateBulkRetrieveBody other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.CampaignIds == other.CampaignIds ||
                    this.CampaignIds != null &&
                    this.CampaignIds.SequenceEqual(other.CampaignIds)
                ) &&
                (
                    this.DivisionIds == other.DivisionIds ||
                    this.DivisionIds != null &&
                    this.DivisionIds.SequenceEqual(other.DivisionIds)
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
                if (this.CampaignIds != null)
                    hash = hash * 59 + this.CampaignIds.GetHashCode();

                if (this.DivisionIds != null)
                    hash = hash * 59 + this.DivisionIds.GetHashCode();

                return hash;
            }
        }
    }

}
