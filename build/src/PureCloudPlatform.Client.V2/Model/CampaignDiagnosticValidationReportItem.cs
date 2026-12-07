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
    /// CampaignDiagnosticValidationReportItem
    /// </summary>
    [DataContract]
    public partial class CampaignDiagnosticValidationReportItem :  IEquatable<CampaignDiagnosticValidationReportItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignDiagnosticValidationReportItem" /> class.
        /// </summary>
        /// <param name="ErrorCode">Identifier of the validation rule that fired.</param>
        /// <param name="UserParams">Templating parameters associated with this validation entry.</param>
        public CampaignDiagnosticValidationReportItem(string ErrorCode = null, List<CampaignDiagnosticUserParam> UserParams = null)
        {
            this.ErrorCode = ErrorCode;
            this.UserParams = UserParams;
            
        }
        


        /// <summary>
        /// Identifier of the validation rule that fired
        /// </summary>
        /// <value>Identifier of the validation rule that fired</value>
        [DataMember(Name="errorCode", EmitDefaultValue=false)]
        public string ErrorCode { get; set; }



        /// <summary>
        /// Templating parameters associated with this validation entry
        /// </summary>
        /// <value>Templating parameters associated with this validation entry</value>
        [DataMember(Name="userParams", EmitDefaultValue=false)]
        public List<CampaignDiagnosticUserParam> UserParams { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CampaignDiagnosticValidationReportItem {\n");

            sb.Append("  ErrorCode: ").Append(ErrorCode).Append("\n");
            sb.Append("  UserParams: ").Append(UserParams).Append("\n");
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
            return this.Equals(obj as CampaignDiagnosticValidationReportItem);
        }

        /// <summary>
        /// Returns true if CampaignDiagnosticValidationReportItem instances are equal
        /// </summary>
        /// <param name="other">Instance of CampaignDiagnosticValidationReportItem to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CampaignDiagnosticValidationReportItem other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.ErrorCode == other.ErrorCode ||
                    this.ErrorCode != null &&
                    this.ErrorCode.Equals(other.ErrorCode)
                ) &&
                (
                    this.UserParams == other.UserParams ||
                    this.UserParams != null &&
                    this.UserParams.SequenceEqual(other.UserParams)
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
                if (this.ErrorCode != null)
                    hash = hash * 59 + this.ErrorCode.GetHashCode();

                if (this.UserParams != null)
                    hash = hash * 59 + this.UserParams.GetHashCode();

                return hash;
            }
        }
    }

}
