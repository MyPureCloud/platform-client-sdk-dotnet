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
    /// Survey invite content directing the customer to a Quality Management survey.
    /// </summary>
    [DataContract]
    public partial class ConversationContentSurvey :  IEquatable<ConversationContentSurvey>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationContentSurvey" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ConversationContentSurvey() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationContentSurvey" /> class.
        /// </summary>
        /// <param name="SurveyId">Unique identifier of the survey instance created by Quality Management. (required).</param>
        /// <param name="SurveyFormId">Identifier of the published survey form version pinned to this survey, used to fetch the form from Composer. (required).</param>
        /// <param name="DateExpires">Time at which the survey closes. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z (required).</param>
        /// <param name="InvitationTitle">Invitation headline, mapped to the native card title. (required).</param>
        /// <param name="InvitationButtonText">Call-to-action label for the survey button. (required).</param>
        /// <param name="InvitationMedia">Invitation header image, where the channel supports one..</param>
        public ConversationContentSurvey(string SurveyId = null, string SurveyFormId = null, DateTime? DateExpires = null, string InvitationTitle = null, string InvitationButtonText = null, ConversationContentAttachment InvitationMedia = null)
        {
            this.SurveyId = SurveyId;
            this.SurveyFormId = SurveyFormId;
            this.DateExpires = DateExpires;
            this.InvitationTitle = InvitationTitle;
            this.InvitationButtonText = InvitationButtonText;
            this.InvitationMedia = InvitationMedia;
            
        }
        


        /// <summary>
        /// Unique identifier of the survey instance created by Quality Management.
        /// </summary>
        /// <value>Unique identifier of the survey instance created by Quality Management.</value>
        [DataMember(Name="surveyId", EmitDefaultValue=false)]
        public string SurveyId { get; set; }



        /// <summary>
        /// Identifier of the published survey form version pinned to this survey, used to fetch the form from Composer.
        /// </summary>
        /// <value>Identifier of the published survey form version pinned to this survey, used to fetch the form from Composer.</value>
        [DataMember(Name="surveyFormId", EmitDefaultValue=false)]
        public string SurveyFormId { get; set; }



        /// <summary>
        /// Time at which the survey closes. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>Time at which the survey closes. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateExpires", EmitDefaultValue=false)]
        public DateTime? DateExpires { get; set; }



        /// <summary>
        /// Invitation headline, mapped to the native card title.
        /// </summary>
        /// <value>Invitation headline, mapped to the native card title.</value>
        [DataMember(Name="invitationTitle", EmitDefaultValue=false)]
        public string InvitationTitle { get; set; }



        /// <summary>
        /// Call-to-action label for the survey button.
        /// </summary>
        /// <value>Call-to-action label for the survey button.</value>
        [DataMember(Name="invitationButtonText", EmitDefaultValue=false)]
        public string InvitationButtonText { get; set; }



        /// <summary>
        /// Invitation header image, where the channel supports one.
        /// </summary>
        /// <value>Invitation header image, where the channel supports one.</value>
        [DataMember(Name="invitationMedia", EmitDefaultValue=false)]
        public ConversationContentAttachment InvitationMedia { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationContentSurvey {\n");

            sb.Append("  SurveyId: ").Append(SurveyId).Append("\n");
            sb.Append("  SurveyFormId: ").Append(SurveyFormId).Append("\n");
            sb.Append("  DateExpires: ").Append(DateExpires).Append("\n");
            sb.Append("  InvitationTitle: ").Append(InvitationTitle).Append("\n");
            sb.Append("  InvitationButtonText: ").Append(InvitationButtonText).Append("\n");
            sb.Append("  InvitationMedia: ").Append(InvitationMedia).Append("\n");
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
            return this.Equals(obj as ConversationContentSurvey);
        }

        /// <summary>
        /// Returns true if ConversationContentSurvey instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationContentSurvey to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationContentSurvey other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.SurveyId == other.SurveyId ||
                    this.SurveyId != null &&
                    this.SurveyId.Equals(other.SurveyId)
                ) &&
                (
                    this.SurveyFormId == other.SurveyFormId ||
                    this.SurveyFormId != null &&
                    this.SurveyFormId.Equals(other.SurveyFormId)
                ) &&
                (
                    this.DateExpires == other.DateExpires ||
                    this.DateExpires != null &&
                    this.DateExpires.Equals(other.DateExpires)
                ) &&
                (
                    this.InvitationTitle == other.InvitationTitle ||
                    this.InvitationTitle != null &&
                    this.InvitationTitle.Equals(other.InvitationTitle)
                ) &&
                (
                    this.InvitationButtonText == other.InvitationButtonText ||
                    this.InvitationButtonText != null &&
                    this.InvitationButtonText.Equals(other.InvitationButtonText)
                ) &&
                (
                    this.InvitationMedia == other.InvitationMedia ||
                    this.InvitationMedia != null &&
                    this.InvitationMedia.Equals(other.InvitationMedia)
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
                if (this.SurveyId != null)
                    hash = hash * 59 + this.SurveyId.GetHashCode();

                if (this.SurveyFormId != null)
                    hash = hash * 59 + this.SurveyFormId.GetHashCode();

                if (this.DateExpires != null)
                    hash = hash * 59 + this.DateExpires.GetHashCode();

                if (this.InvitationTitle != null)
                    hash = hash * 59 + this.InvitationTitle.GetHashCode();

                if (this.InvitationButtonText != null)
                    hash = hash * 59 + this.InvitationButtonText.GetHashCode();

                if (this.InvitationMedia != null)
                    hash = hash * 59 + this.InvitationMedia.GetHashCode();

                return hash;
            }
        }
    }

}
