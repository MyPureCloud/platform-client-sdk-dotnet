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
    /// CapabilitiesLanguageFeatures
    /// </summary>
    [DataContract]
    public partial class CapabilitiesLanguageFeatures :  IEquatable<CapabilitiesLanguageFeatures>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesLanguageFeatures" /> class.
        /// </summary>
        /// <param name="CollectInput">CollectInput.</param>
        /// <param name="Copilot">Copilot.</param>
        /// <param name="EstimatedWaitTime">EstimatedWaitTime.</param>
        /// <param name="KnowledgeBase">KnowledgeBase.</param>
        /// <param name="PositionInQueue">PositionInQueue.</param>
        /// <param name="RuntimeDataPlayback">RuntimeDataPlayback.</param>
        /// <param name="SpeechRec">SpeechRec.</param>
        /// <param name="TextToSpeech">TextToSpeech.</param>
        /// <param name="Transcription">Transcription.</param>
        /// <param name="Voicemail">Voicemail.</param>
        public CapabilitiesLanguageFeatures(CapabilitiesFlowTypesAvailability CollectInput = null, CapabilitiesCopilot Copilot = null, CapabilitiesFlowTypesAvailability EstimatedWaitTime = null, CapabilitiesKnowledgeBase KnowledgeBase = null, CapabilitiesFlowTypesAvailability PositionInQueue = null, CapabilitiesFlowTypesAvailability RuntimeDataPlayback = null, CapabilitiesFlowTypesAvailability SpeechRec = null, CapabilitiesLanguageTTS TextToSpeech = null, CapabilitiesFlowTypesAvailability Transcription = null, Dictionary<string, CapabilitiesFlowTypesAvailability> Voicemail = null)
        {
            this.CollectInput = CollectInput;
            this.Copilot = Copilot;
            this.EstimatedWaitTime = EstimatedWaitTime;
            this.KnowledgeBase = KnowledgeBase;
            this.PositionInQueue = PositionInQueue;
            this.RuntimeDataPlayback = RuntimeDataPlayback;
            this.SpeechRec = SpeechRec;
            this.TextToSpeech = TextToSpeech;
            this.Transcription = Transcription;
            this.Voicemail = Voicemail;
            
        }
        


        /// <summary>
        /// Gets or Sets CollectInput
        /// </summary>
        [DataMember(Name="collectInput", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability CollectInput { get; set; }



        /// <summary>
        /// Gets or Sets Copilot
        /// </summary>
        [DataMember(Name="copilot", EmitDefaultValue=false)]
        public CapabilitiesCopilot Copilot { get; set; }



        /// <summary>
        /// Gets or Sets EstimatedWaitTime
        /// </summary>
        [DataMember(Name="estimatedWaitTime", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability EstimatedWaitTime { get; set; }



        /// <summary>
        /// Gets or Sets KnowledgeBase
        /// </summary>
        [DataMember(Name="knowledgeBase", EmitDefaultValue=false)]
        public CapabilitiesKnowledgeBase KnowledgeBase { get; set; }



        /// <summary>
        /// Gets or Sets PositionInQueue
        /// </summary>
        [DataMember(Name="positionInQueue", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability PositionInQueue { get; set; }



        /// <summary>
        /// Gets or Sets RuntimeDataPlayback
        /// </summary>
        [DataMember(Name="runtimeDataPlayback", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability RuntimeDataPlayback { get; set; }



        /// <summary>
        /// Gets or Sets SpeechRec
        /// </summary>
        [DataMember(Name="speechRec", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability SpeechRec { get; set; }



        /// <summary>
        /// Gets or Sets TextToSpeech
        /// </summary>
        [DataMember(Name="textToSpeech", EmitDefaultValue=false)]
        public CapabilitiesLanguageTTS TextToSpeech { get; set; }



        /// <summary>
        /// Gets or Sets Transcription
        /// </summary>
        [DataMember(Name="transcription", EmitDefaultValue=false)]
        public CapabilitiesFlowTypesAvailability Transcription { get; set; }



        /// <summary>
        /// Gets or Sets Voicemail
        /// </summary>
        [DataMember(Name="voicemail", EmitDefaultValue=false)]
        public Dictionary<string, CapabilitiesFlowTypesAvailability> Voicemail { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesLanguageFeatures {\n");

            sb.Append("  CollectInput: ").Append(CollectInput).Append("\n");
            sb.Append("  Copilot: ").Append(Copilot).Append("\n");
            sb.Append("  EstimatedWaitTime: ").Append(EstimatedWaitTime).Append("\n");
            sb.Append("  KnowledgeBase: ").Append(KnowledgeBase).Append("\n");
            sb.Append("  PositionInQueue: ").Append(PositionInQueue).Append("\n");
            sb.Append("  RuntimeDataPlayback: ").Append(RuntimeDataPlayback).Append("\n");
            sb.Append("  SpeechRec: ").Append(SpeechRec).Append("\n");
            sb.Append("  TextToSpeech: ").Append(TextToSpeech).Append("\n");
            sb.Append("  Transcription: ").Append(Transcription).Append("\n");
            sb.Append("  Voicemail: ").Append(Voicemail).Append("\n");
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
            return this.Equals(obj as CapabilitiesLanguageFeatures);
        }

        /// <summary>
        /// Returns true if CapabilitiesLanguageFeatures instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesLanguageFeatures to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesLanguageFeatures other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.CollectInput == other.CollectInput ||
                    this.CollectInput != null &&
                    this.CollectInput.Equals(other.CollectInput)
                ) &&
                (
                    this.Copilot == other.Copilot ||
                    this.Copilot != null &&
                    this.Copilot.Equals(other.Copilot)
                ) &&
                (
                    this.EstimatedWaitTime == other.EstimatedWaitTime ||
                    this.EstimatedWaitTime != null &&
                    this.EstimatedWaitTime.Equals(other.EstimatedWaitTime)
                ) &&
                (
                    this.KnowledgeBase == other.KnowledgeBase ||
                    this.KnowledgeBase != null &&
                    this.KnowledgeBase.Equals(other.KnowledgeBase)
                ) &&
                (
                    this.PositionInQueue == other.PositionInQueue ||
                    this.PositionInQueue != null &&
                    this.PositionInQueue.Equals(other.PositionInQueue)
                ) &&
                (
                    this.RuntimeDataPlayback == other.RuntimeDataPlayback ||
                    this.RuntimeDataPlayback != null &&
                    this.RuntimeDataPlayback.Equals(other.RuntimeDataPlayback)
                ) &&
                (
                    this.SpeechRec == other.SpeechRec ||
                    this.SpeechRec != null &&
                    this.SpeechRec.Equals(other.SpeechRec)
                ) &&
                (
                    this.TextToSpeech == other.TextToSpeech ||
                    this.TextToSpeech != null &&
                    this.TextToSpeech.Equals(other.TextToSpeech)
                ) &&
                (
                    this.Transcription == other.Transcription ||
                    this.Transcription != null &&
                    this.Transcription.Equals(other.Transcription)
                ) &&
                (
                    this.Voicemail == other.Voicemail ||
                    this.Voicemail != null &&
                    this.Voicemail.SequenceEqual(other.Voicemail)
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
                if (this.CollectInput != null)
                    hash = hash * 59 + this.CollectInput.GetHashCode();

                if (this.Copilot != null)
                    hash = hash * 59 + this.Copilot.GetHashCode();

                if (this.EstimatedWaitTime != null)
                    hash = hash * 59 + this.EstimatedWaitTime.GetHashCode();

                if (this.KnowledgeBase != null)
                    hash = hash * 59 + this.KnowledgeBase.GetHashCode();

                if (this.PositionInQueue != null)
                    hash = hash * 59 + this.PositionInQueue.GetHashCode();

                if (this.RuntimeDataPlayback != null)
                    hash = hash * 59 + this.RuntimeDataPlayback.GetHashCode();

                if (this.SpeechRec != null)
                    hash = hash * 59 + this.SpeechRec.GetHashCode();

                if (this.TextToSpeech != null)
                    hash = hash * 59 + this.TextToSpeech.GetHashCode();

                if (this.Transcription != null)
                    hash = hash * 59 + this.Transcription.GetHashCode();

                if (this.Voicemail != null)
                    hash = hash * 59 + this.Voicemail.GetHashCode();

                return hash;
            }
        }
    }

}
