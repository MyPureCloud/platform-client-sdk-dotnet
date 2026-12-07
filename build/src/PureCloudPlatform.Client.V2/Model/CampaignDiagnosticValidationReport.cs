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
    /// CampaignDiagnosticValidationReport
    /// </summary>
    [DataContract]
    public partial class CampaignDiagnosticValidationReport :  IEquatable<CampaignDiagnosticValidationReport>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignDiagnosticValidationReport" /> class.
        /// </summary>
        /// <param name="InfoMessageItems">Informational validation messages.</param>
        /// <param name="OperationalAlertItems">Validation entries that contribute to operational alerts.</param>
        /// <param name="ConfigurationAlertItems">Validation entries that contribute to configuration alerts.</param>
        public CampaignDiagnosticValidationReport(List<CampaignDiagnosticValidationReportItem> InfoMessageItems = null, List<CampaignDiagnosticValidationReportItem> OperationalAlertItems = null, List<CampaignDiagnosticValidationReportItem> ConfigurationAlertItems = null)
        {
            this.InfoMessageItems = InfoMessageItems;
            this.OperationalAlertItems = OperationalAlertItems;
            this.ConfigurationAlertItems = ConfigurationAlertItems;
            
        }
        


        /// <summary>
        /// Informational validation messages
        /// </summary>
        /// <value>Informational validation messages</value>
        [DataMember(Name="infoMessageItems", EmitDefaultValue=false)]
        public List<CampaignDiagnosticValidationReportItem> InfoMessageItems { get; set; }



        /// <summary>
        /// Validation entries that contribute to operational alerts
        /// </summary>
        /// <value>Validation entries that contribute to operational alerts</value>
        [DataMember(Name="operationalAlertItems", EmitDefaultValue=false)]
        public List<CampaignDiagnosticValidationReportItem> OperationalAlertItems { get; set; }



        /// <summary>
        /// Validation entries that contribute to configuration alerts
        /// </summary>
        /// <value>Validation entries that contribute to configuration alerts</value>
        [DataMember(Name="configurationAlertItems", EmitDefaultValue=false)]
        public List<CampaignDiagnosticValidationReportItem> ConfigurationAlertItems { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CampaignDiagnosticValidationReport {\n");

            sb.Append("  InfoMessageItems: ").Append(InfoMessageItems).Append("\n");
            sb.Append("  OperationalAlertItems: ").Append(OperationalAlertItems).Append("\n");
            sb.Append("  ConfigurationAlertItems: ").Append(ConfigurationAlertItems).Append("\n");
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
            return this.Equals(obj as CampaignDiagnosticValidationReport);
        }

        /// <summary>
        /// Returns true if CampaignDiagnosticValidationReport instances are equal
        /// </summary>
        /// <param name="other">Instance of CampaignDiagnosticValidationReport to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CampaignDiagnosticValidationReport other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.InfoMessageItems == other.InfoMessageItems ||
                    this.InfoMessageItems != null &&
                    this.InfoMessageItems.SequenceEqual(other.InfoMessageItems)
                ) &&
                (
                    this.OperationalAlertItems == other.OperationalAlertItems ||
                    this.OperationalAlertItems != null &&
                    this.OperationalAlertItems.SequenceEqual(other.OperationalAlertItems)
                ) &&
                (
                    this.ConfigurationAlertItems == other.ConfigurationAlertItems ||
                    this.ConfigurationAlertItems != null &&
                    this.ConfigurationAlertItems.SequenceEqual(other.ConfigurationAlertItems)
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
                if (this.InfoMessageItems != null)
                    hash = hash * 59 + this.InfoMessageItems.GetHashCode();

                if (this.OperationalAlertItems != null)
                    hash = hash * 59 + this.OperationalAlertItems.GetHashCode();

                if (this.ConfigurationAlertItems != null)
                    hash = hash * 59 + this.ConfigurationAlertItems.GetHashCode();

                return hash;
            }
        }
    }

}
