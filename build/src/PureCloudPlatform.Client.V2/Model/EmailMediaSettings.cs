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
    /// EmailMediaSettings
    /// </summary>
    [DataContract]
    public partial class EmailMediaSettings :  IEquatable<EmailMediaSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailMediaSettings" /> class.
        /// </summary>
        /// <param name="EnableAutoAnswer">Indicates if auto-answer is enabled for the given media type or subtype (default is false).  Subtype settings take precedence over media type settings..</param>
        /// <param name="AlertingTimeoutSeconds">The alerting timeout for the media type, in seconds.</param>
        /// <param name="ServiceLevel">The targeted service level for the media type.</param>
        /// <param name="AutoAnswerAlertToneSeconds">How long to play the alerting tone for an auto-answer interaction.</param>
        /// <param name="ManualAnswerAlertToneSeconds">How long to play the alerting tone for a manual-answer interaction.</param>
        /// <param name="AllOutboundEmailAddresses">The list of email addresses that are assigned to the queue and can be used by agents as an outbound email address..</param>
        public EmailMediaSettings(bool? EnableAutoAnswer = null, int? AlertingTimeoutSeconds = null, ServiceLevel ServiceLevel = null, double? AutoAnswerAlertToneSeconds = null, double? ManualAnswerAlertToneSeconds = null, List<QueueEmailAddress> AllOutboundEmailAddresses = null)
        {
            this.EnableAutoAnswer = EnableAutoAnswer;
            this.AlertingTimeoutSeconds = AlertingTimeoutSeconds;
            this.ServiceLevel = ServiceLevel;
            this.AutoAnswerAlertToneSeconds = AutoAnswerAlertToneSeconds;
            this.ManualAnswerAlertToneSeconds = ManualAnswerAlertToneSeconds;
            this.AllOutboundEmailAddresses = AllOutboundEmailAddresses;
            
        }
        


        /// <summary>
        /// Indicates if auto-answer is enabled for the given media type or subtype (default is false).  Subtype settings take precedence over media type settings.
        /// </summary>
        /// <value>Indicates if auto-answer is enabled for the given media type or subtype (default is false).  Subtype settings take precedence over media type settings.</value>
        [DataMember(Name="enableAutoAnswer", EmitDefaultValue=false)]
        public bool? EnableAutoAnswer { get; set; }



        /// <summary>
        /// The alerting timeout for the media type, in seconds
        /// </summary>
        /// <value>The alerting timeout for the media type, in seconds</value>
        [DataMember(Name="alertingTimeoutSeconds", EmitDefaultValue=false)]
        public int? AlertingTimeoutSeconds { get; set; }



        /// <summary>
        /// The targeted service level for the media type
        /// </summary>
        /// <value>The targeted service level for the media type</value>
        [DataMember(Name="serviceLevel", EmitDefaultValue=false)]
        public ServiceLevel ServiceLevel { get; set; }



        /// <summary>
        /// How long to play the alerting tone for an auto-answer interaction
        /// </summary>
        /// <value>How long to play the alerting tone for an auto-answer interaction</value>
        [DataMember(Name="autoAnswerAlertToneSeconds", EmitDefaultValue=false)]
        public double? AutoAnswerAlertToneSeconds { get; set; }



        /// <summary>
        /// How long to play the alerting tone for a manual-answer interaction
        /// </summary>
        /// <value>How long to play the alerting tone for a manual-answer interaction</value>
        [DataMember(Name="manualAnswerAlertToneSeconds", EmitDefaultValue=false)]
        public double? ManualAnswerAlertToneSeconds { get; set; }



        /// <summary>
        /// The list of email addresses that are assigned to the queue and can be used by agents as an outbound email address.
        /// </summary>
        /// <value>The list of email addresses that are assigned to the queue and can be used by agents as an outbound email address.</value>
        [DataMember(Name="allOutboundEmailAddresses", EmitDefaultValue=false)]
        public List<QueueEmailAddress> AllOutboundEmailAddresses { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EmailMediaSettings {\n");

            sb.Append("  EnableAutoAnswer: ").Append(EnableAutoAnswer).Append("\n");
            sb.Append("  AlertingTimeoutSeconds: ").Append(AlertingTimeoutSeconds).Append("\n");
            sb.Append("  ServiceLevel: ").Append(ServiceLevel).Append("\n");
            sb.Append("  AutoAnswerAlertToneSeconds: ").Append(AutoAnswerAlertToneSeconds).Append("\n");
            sb.Append("  ManualAnswerAlertToneSeconds: ").Append(ManualAnswerAlertToneSeconds).Append("\n");
            sb.Append("  AllOutboundEmailAddresses: ").Append(AllOutboundEmailAddresses).Append("\n");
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
            return this.Equals(obj as EmailMediaSettings);
        }

        /// <summary>
        /// Returns true if EmailMediaSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of EmailMediaSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EmailMediaSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.EnableAutoAnswer == other.EnableAutoAnswer ||
                    this.EnableAutoAnswer != null &&
                    this.EnableAutoAnswer.Equals(other.EnableAutoAnswer)
                ) &&
                (
                    this.AlertingTimeoutSeconds == other.AlertingTimeoutSeconds ||
                    this.AlertingTimeoutSeconds != null &&
                    this.AlertingTimeoutSeconds.Equals(other.AlertingTimeoutSeconds)
                ) &&
                (
                    this.ServiceLevel == other.ServiceLevel ||
                    this.ServiceLevel != null &&
                    this.ServiceLevel.Equals(other.ServiceLevel)
                ) &&
                (
                    this.AutoAnswerAlertToneSeconds == other.AutoAnswerAlertToneSeconds ||
                    this.AutoAnswerAlertToneSeconds != null &&
                    this.AutoAnswerAlertToneSeconds.Equals(other.AutoAnswerAlertToneSeconds)
                ) &&
                (
                    this.ManualAnswerAlertToneSeconds == other.ManualAnswerAlertToneSeconds ||
                    this.ManualAnswerAlertToneSeconds != null &&
                    this.ManualAnswerAlertToneSeconds.Equals(other.ManualAnswerAlertToneSeconds)
                ) &&
                (
                    this.AllOutboundEmailAddresses == other.AllOutboundEmailAddresses ||
                    this.AllOutboundEmailAddresses != null &&
                    this.AllOutboundEmailAddresses.SequenceEqual(other.AllOutboundEmailAddresses)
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
                if (this.EnableAutoAnswer != null)
                    hash = hash * 59 + this.EnableAutoAnswer.GetHashCode();

                if (this.AlertingTimeoutSeconds != null)
                    hash = hash * 59 + this.AlertingTimeoutSeconds.GetHashCode();

                if (this.ServiceLevel != null)
                    hash = hash * 59 + this.ServiceLevel.GetHashCode();

                if (this.AutoAnswerAlertToneSeconds != null)
                    hash = hash * 59 + this.AutoAnswerAlertToneSeconds.GetHashCode();

                if (this.ManualAnswerAlertToneSeconds != null)
                    hash = hash * 59 + this.ManualAnswerAlertToneSeconds.GetHashCode();

                if (this.AllOutboundEmailAddresses != null)
                    hash = hash * 59 + this.AllOutboundEmailAddresses.GetHashCode();

                return hash;
            }
        }
    }

}
