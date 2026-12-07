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
    /// WhatsAppEmbeddedSignupIntegrationRequest
    /// </summary>
    [DataContract]
    public partial class WhatsAppEmbeddedSignupIntegrationRequest :  IEquatable<WhatsAppEmbeddedSignupIntegrationRequest>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppEmbeddedSignupIntegrationRequest" /> class.
        /// </summary>
        /// <param name="Name">The name of the WhatsApp Integration. Required for Embedded Signup v2; optional for v4 (set later via PATCH)..</param>
        /// <param name="SupportedContent">Defines the SupportedContent profile configured for an integration.</param>
        /// <param name="MessagingSetting">Defines the message settings to be applied for this integration.</param>
        /// <param name="EmbeddedSignupAccessToken">The access token returned from the embedded signup flow. Not required for versions v4 or later..</param>
        /// <param name="EmbeddedSignupTokenCode">The token exchange code returned from embedded signup (v4 or later)..</param>
        /// <param name="WhatsAppBusinessAccountId">The WhatsApp Business Account Id returned from embedded signup (v4 or later)..</param>
        /// <param name="PhoneNumberId">The Phone Number Id returned from embedded signup (v4 or later)..</param>
        /// <param name="BusinessPortfolioId">The Business Portfolio Id returned from embedded signup (v4 or later)..</param>
        public WhatsAppEmbeddedSignupIntegrationRequest(string Name = null, SupportedContentReference SupportedContent = null, MessagingSettingRequestReference MessagingSetting = null, string EmbeddedSignupAccessToken = null, string EmbeddedSignupTokenCode = null, string WhatsAppBusinessAccountId = null, string PhoneNumberId = null, string BusinessPortfolioId = null)
        {
            this.Name = Name;
            this.SupportedContent = SupportedContent;
            this.MessagingSetting = MessagingSetting;
            this.EmbeddedSignupAccessToken = EmbeddedSignupAccessToken;
            this.EmbeddedSignupTokenCode = EmbeddedSignupTokenCode;
            this.WhatsAppBusinessAccountId = WhatsAppBusinessAccountId;
            this.PhoneNumberId = PhoneNumberId;
            this.BusinessPortfolioId = BusinessPortfolioId;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; private set; }



        /// <summary>
        /// The name of the WhatsApp Integration. Required for Embedded Signup v2; optional for v4 (set later via PATCH).
        /// </summary>
        /// <value>The name of the WhatsApp Integration. Required for Embedded Signup v2; optional for v4 (set later via PATCH).</value>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// Defines the SupportedContent profile configured for an integration
        /// </summary>
        /// <value>Defines the SupportedContent profile configured for an integration</value>
        [DataMember(Name="supportedContent", EmitDefaultValue=false)]
        public SupportedContentReference SupportedContent { get; set; }



        /// <summary>
        /// Defines the message settings to be applied for this integration
        /// </summary>
        /// <value>Defines the message settings to be applied for this integration</value>
        [DataMember(Name="messagingSetting", EmitDefaultValue=false)]
        public MessagingSettingRequestReference MessagingSetting { get; set; }



        /// <summary>
        /// The access token returned from the embedded signup flow. Not required for versions v4 or later.
        /// </summary>
        /// <value>The access token returned from the embedded signup flow. Not required for versions v4 or later.</value>
        [DataMember(Name="embeddedSignupAccessToken", EmitDefaultValue=false)]
        public string EmbeddedSignupAccessToken { get; set; }



        /// <summary>
        /// The token exchange code returned from embedded signup (v4 or later).
        /// </summary>
        /// <value>The token exchange code returned from embedded signup (v4 or later).</value>
        [DataMember(Name="embeddedSignupTokenCode", EmitDefaultValue=false)]
        public string EmbeddedSignupTokenCode { get; set; }



        /// <summary>
        /// The WhatsApp Business Account Id returned from embedded signup (v4 or later).
        /// </summary>
        /// <value>The WhatsApp Business Account Id returned from embedded signup (v4 or later).</value>
        [DataMember(Name="whatsAppBusinessAccountId", EmitDefaultValue=false)]
        public string WhatsAppBusinessAccountId { get; set; }



        /// <summary>
        /// The Phone Number Id returned from embedded signup (v4 or later).
        /// </summary>
        /// <value>The Phone Number Id returned from embedded signup (v4 or later).</value>
        [DataMember(Name="phoneNumberId", EmitDefaultValue=false)]
        public string PhoneNumberId { get; set; }



        /// <summary>
        /// The Business Portfolio Id returned from embedded signup (v4 or later).
        /// </summary>
        /// <value>The Business Portfolio Id returned from embedded signup (v4 or later).</value>
        [DataMember(Name="businessPortfolioId", EmitDefaultValue=false)]
        public string BusinessPortfolioId { get; set; }



        /// <summary>
        /// The URI for this object
        /// </summary>
        /// <value>The URI for this object</value>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; private set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WhatsAppEmbeddedSignupIntegrationRequest {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  SupportedContent: ").Append(SupportedContent).Append("\n");
            sb.Append("  MessagingSetting: ").Append(MessagingSetting).Append("\n");
            sb.Append("  EmbeddedSignupAccessToken: ").Append(EmbeddedSignupAccessToken).Append("\n");
            sb.Append("  EmbeddedSignupTokenCode: ").Append(EmbeddedSignupTokenCode).Append("\n");
            sb.Append("  WhatsAppBusinessAccountId: ").Append(WhatsAppBusinessAccountId).Append("\n");
            sb.Append("  PhoneNumberId: ").Append(PhoneNumberId).Append("\n");
            sb.Append("  BusinessPortfolioId: ").Append(BusinessPortfolioId).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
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
            return this.Equals(obj as WhatsAppEmbeddedSignupIntegrationRequest);
        }

        /// <summary>
        /// Returns true if WhatsAppEmbeddedSignupIntegrationRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of WhatsAppEmbeddedSignupIntegrationRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(WhatsAppEmbeddedSignupIntegrationRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Id == other.Id ||
                    this.Id != null &&
                    this.Id.Equals(other.Id)
                ) &&
                (
                    this.Name == other.Name ||
                    this.Name != null &&
                    this.Name.Equals(other.Name)
                ) &&
                (
                    this.SupportedContent == other.SupportedContent ||
                    this.SupportedContent != null &&
                    this.SupportedContent.Equals(other.SupportedContent)
                ) &&
                (
                    this.MessagingSetting == other.MessagingSetting ||
                    this.MessagingSetting != null &&
                    this.MessagingSetting.Equals(other.MessagingSetting)
                ) &&
                (
                    this.EmbeddedSignupAccessToken == other.EmbeddedSignupAccessToken ||
                    this.EmbeddedSignupAccessToken != null &&
                    this.EmbeddedSignupAccessToken.Equals(other.EmbeddedSignupAccessToken)
                ) &&
                (
                    this.EmbeddedSignupTokenCode == other.EmbeddedSignupTokenCode ||
                    this.EmbeddedSignupTokenCode != null &&
                    this.EmbeddedSignupTokenCode.Equals(other.EmbeddedSignupTokenCode)
                ) &&
                (
                    this.WhatsAppBusinessAccountId == other.WhatsAppBusinessAccountId ||
                    this.WhatsAppBusinessAccountId != null &&
                    this.WhatsAppBusinessAccountId.Equals(other.WhatsAppBusinessAccountId)
                ) &&
                (
                    this.PhoneNumberId == other.PhoneNumberId ||
                    this.PhoneNumberId != null &&
                    this.PhoneNumberId.Equals(other.PhoneNumberId)
                ) &&
                (
                    this.BusinessPortfolioId == other.BusinessPortfolioId ||
                    this.BusinessPortfolioId != null &&
                    this.BusinessPortfolioId.Equals(other.BusinessPortfolioId)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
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
                if (this.Id != null)
                    hash = hash * 59 + this.Id.GetHashCode();

                if (this.Name != null)
                    hash = hash * 59 + this.Name.GetHashCode();

                if (this.SupportedContent != null)
                    hash = hash * 59 + this.SupportedContent.GetHashCode();

                if (this.MessagingSetting != null)
                    hash = hash * 59 + this.MessagingSetting.GetHashCode();

                if (this.EmbeddedSignupAccessToken != null)
                    hash = hash * 59 + this.EmbeddedSignupAccessToken.GetHashCode();

                if (this.EmbeddedSignupTokenCode != null)
                    hash = hash * 59 + this.EmbeddedSignupTokenCode.GetHashCode();

                if (this.WhatsAppBusinessAccountId != null)
                    hash = hash * 59 + this.WhatsAppBusinessAccountId.GetHashCode();

                if (this.PhoneNumberId != null)
                    hash = hash * 59 + this.PhoneNumberId.GetHashCode();

                if (this.BusinessPortfolioId != null)
                    hash = hash * 59 + this.BusinessPortfolioId.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
