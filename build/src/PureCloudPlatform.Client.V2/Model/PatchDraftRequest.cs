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
    /// PatchDraftRequest
    /// </summary>
    [DataContract]
    public partial class PatchDraftRequest :  IEquatable<PatchDraftRequest>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDraftRequest" /> class.
        /// </summary>
        /// <param name="Subject">The subject of the email draft. Replaces the existing subject..</param>
        /// <param name="To">The To recipients of the email draft. Replaces the entire To list..</param>
        /// <param name="Cc">The CC recipients of the email draft. Replaces the entire CC list..</param>
        /// <param name="Bcc">The BCC recipients of the email draft. Replaces the entire BCC list..</param>
        /// <param name="OverrideHeaders">Custom headers to set on the outbound email. Replaces the entire override headers list. Header keys are case-sensitive: keys differing only in case (e.g. MSIP and msip) are kept as distinct headers, while exact duplicate keys result in a 400 Bad Request..</param>
        /// <param name="HistoryIncluded">Whether to include message history in the draft. Once set to true, cannot be reverted to false..</param>
        /// <param name="Translation">A set of definitions to translate email attributes and correctly display date and time, for a given language. Used when historyIncluded is set to true..</param>
        public PatchDraftRequest(string Subject = null, List<EmailAddress> To = null, List<EmailAddress> Cc = null, List<EmailAddress> Bcc = null, List<HeaderEntry> OverrideHeaders = null, bool? HistoryIncluded = null, HistoryHeadersTranslation Translation = null)
        {
            this.Subject = Subject;
            this.To = To;
            this.Cc = Cc;
            this.Bcc = Bcc;
            this.OverrideHeaders = OverrideHeaders;
            this.HistoryIncluded = HistoryIncluded;
            this.Translation = Translation;
            
        }
        


        /// <summary>
        /// The subject of the email draft. Replaces the existing subject.
        /// </summary>
        /// <value>The subject of the email draft. Replaces the existing subject.</value>
        [DataMember(Name="subject", EmitDefaultValue=false)]
        public string Subject { get; set; }



        /// <summary>
        /// The To recipients of the email draft. Replaces the entire To list.
        /// </summary>
        /// <value>The To recipients of the email draft. Replaces the entire To list.</value>
        [DataMember(Name="to", EmitDefaultValue=false)]
        public List<EmailAddress> To { get; set; }



        /// <summary>
        /// The CC recipients of the email draft. Replaces the entire CC list.
        /// </summary>
        /// <value>The CC recipients of the email draft. Replaces the entire CC list.</value>
        [DataMember(Name="cc", EmitDefaultValue=false)]
        public List<EmailAddress> Cc { get; set; }



        /// <summary>
        /// The BCC recipients of the email draft. Replaces the entire BCC list.
        /// </summary>
        /// <value>The BCC recipients of the email draft. Replaces the entire BCC list.</value>
        [DataMember(Name="bcc", EmitDefaultValue=false)]
        public List<EmailAddress> Bcc { get; set; }



        /// <summary>
        /// Custom headers to set on the outbound email. Replaces the entire override headers list. Header keys are case-sensitive: keys differing only in case (e.g. MSIP and msip) are kept as distinct headers, while exact duplicate keys result in a 400 Bad Request.
        /// </summary>
        /// <value>Custom headers to set on the outbound email. Replaces the entire override headers list. Header keys are case-sensitive: keys differing only in case (e.g. MSIP and msip) are kept as distinct headers, while exact duplicate keys result in a 400 Bad Request.</value>
        [DataMember(Name="overrideHeaders", EmitDefaultValue=false)]
        public List<HeaderEntry> OverrideHeaders { get; set; }



        /// <summary>
        /// Whether to include message history in the draft. Once set to true, cannot be reverted to false.
        /// </summary>
        /// <value>Whether to include message history in the draft. Once set to true, cannot be reverted to false.</value>
        [DataMember(Name="historyIncluded", EmitDefaultValue=false)]
        public bool? HistoryIncluded { get; set; }



        /// <summary>
        /// A set of definitions to translate email attributes and correctly display date and time, for a given language. Used when historyIncluded is set to true.
        /// </summary>
        /// <value>A set of definitions to translate email attributes and correctly display date and time, for a given language. Used when historyIncluded is set to true.</value>
        [DataMember(Name="translation", EmitDefaultValue=false)]
        public HistoryHeadersTranslation Translation { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PatchDraftRequest {\n");

            sb.Append("  Subject: ").Append(Subject).Append("\n");
            sb.Append("  To: ").Append(To).Append("\n");
            sb.Append("  Cc: ").Append(Cc).Append("\n");
            sb.Append("  Bcc: ").Append(Bcc).Append("\n");
            sb.Append("  OverrideHeaders: ").Append(OverrideHeaders).Append("\n");
            sb.Append("  HistoryIncluded: ").Append(HistoryIncluded).Append("\n");
            sb.Append("  Translation: ").Append(Translation).Append("\n");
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
            return this.Equals(obj as PatchDraftRequest);
        }

        /// <summary>
        /// Returns true if PatchDraftRequest instances are equal
        /// </summary>
        /// <param name="other">Instance of PatchDraftRequest to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PatchDraftRequest other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Subject == other.Subject ||
                    this.Subject != null &&
                    this.Subject.Equals(other.Subject)
                ) &&
                (
                    this.To == other.To ||
                    this.To != null &&
                    this.To.SequenceEqual(other.To)
                ) &&
                (
                    this.Cc == other.Cc ||
                    this.Cc != null &&
                    this.Cc.SequenceEqual(other.Cc)
                ) &&
                (
                    this.Bcc == other.Bcc ||
                    this.Bcc != null &&
                    this.Bcc.SequenceEqual(other.Bcc)
                ) &&
                (
                    this.OverrideHeaders == other.OverrideHeaders ||
                    this.OverrideHeaders != null &&
                    this.OverrideHeaders.SequenceEqual(other.OverrideHeaders)
                ) &&
                (
                    this.HistoryIncluded == other.HistoryIncluded ||
                    this.HistoryIncluded != null &&
                    this.HistoryIncluded.Equals(other.HistoryIncluded)
                ) &&
                (
                    this.Translation == other.Translation ||
                    this.Translation != null &&
                    this.Translation.Equals(other.Translation)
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
                if (this.Subject != null)
                    hash = hash * 59 + this.Subject.GetHashCode();

                if (this.To != null)
                    hash = hash * 59 + this.To.GetHashCode();

                if (this.Cc != null)
                    hash = hash * 59 + this.Cc.GetHashCode();

                if (this.Bcc != null)
                    hash = hash * 59 + this.Bcc.GetHashCode();

                if (this.OverrideHeaders != null)
                    hash = hash * 59 + this.OverrideHeaders.GetHashCode();

                if (this.HistoryIncluded != null)
                    hash = hash * 59 + this.HistoryIncluded.GetHashCode();

                if (this.Translation != null)
                    hash = hash * 59 + this.Translation.GetHashCode();

                return hash;
            }
        }
    }

}
