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
    /// CapabilitiesFeatureSupport
    /// </summary>
    [DataContract]
    public partial class CapabilitiesFeatureSupport :  IEquatable<CapabilitiesFeatureSupport>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilitiesFeatureSupport" /> class.
        /// </summary>
        /// <param name="TextToSpeech">Architect features metadata text to speech.</param>
        /// <param name="SpeechToText">Architect features metadata speech to text.</param>
        /// <param name="NaturalLanguageUnderstanding">Architect features metadata natural language understanding.</param>
        /// <param name="Grammars">Architect features metadata grammars.</param>
        /// <param name="Workitems">Architect features metadata workitems.</param>
        /// <param name="Navigator">Architect features metadata navigator.</param>
        public CapabilitiesFeatureSupport(CapabilitiesTTSConfiguration TextToSpeech = null, CapabilitiesSTTConfiguration SpeechToText = null, CapabilitiesNluSupport NaturalLanguageUnderstanding = null, CapabilitiesGrammarsSupport Grammars = null, CapabilitiesWorkitemsSupport Workitems = null, CapabilitiesNavigatorSupport Navigator = null)
        {
            this.TextToSpeech = TextToSpeech;
            this.SpeechToText = SpeechToText;
            this.NaturalLanguageUnderstanding = NaturalLanguageUnderstanding;
            this.Grammars = Grammars;
            this.Workitems = Workitems;
            this.Navigator = Navigator;
            
        }
        


        /// <summary>
        /// Architect features metadata text to speech
        /// </summary>
        /// <value>Architect features metadata text to speech</value>
        [DataMember(Name="textToSpeech", EmitDefaultValue=false)]
        public CapabilitiesTTSConfiguration TextToSpeech { get; set; }



        /// <summary>
        /// Architect features metadata speech to text
        /// </summary>
        /// <value>Architect features metadata speech to text</value>
        [DataMember(Name="speechToText", EmitDefaultValue=false)]
        public CapabilitiesSTTConfiguration SpeechToText { get; set; }



        /// <summary>
        /// Architect features metadata natural language understanding
        /// </summary>
        /// <value>Architect features metadata natural language understanding</value>
        [DataMember(Name="naturalLanguageUnderstanding", EmitDefaultValue=false)]
        public CapabilitiesNluSupport NaturalLanguageUnderstanding { get; set; }



        /// <summary>
        /// Architect features metadata grammars
        /// </summary>
        /// <value>Architect features metadata grammars</value>
        [DataMember(Name="grammars", EmitDefaultValue=false)]
        public CapabilitiesGrammarsSupport Grammars { get; set; }



        /// <summary>
        /// Architect features metadata workitems
        /// </summary>
        /// <value>Architect features metadata workitems</value>
        [DataMember(Name="workitems", EmitDefaultValue=false)]
        public CapabilitiesWorkitemsSupport Workitems { get; set; }



        /// <summary>
        /// Architect features metadata navigator
        /// </summary>
        /// <value>Architect features metadata navigator</value>
        [DataMember(Name="navigator", EmitDefaultValue=false)]
        public CapabilitiesNavigatorSupport Navigator { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CapabilitiesFeatureSupport {\n");

            sb.Append("  TextToSpeech: ").Append(TextToSpeech).Append("\n");
            sb.Append("  SpeechToText: ").Append(SpeechToText).Append("\n");
            sb.Append("  NaturalLanguageUnderstanding: ").Append(NaturalLanguageUnderstanding).Append("\n");
            sb.Append("  Grammars: ").Append(Grammars).Append("\n");
            sb.Append("  Workitems: ").Append(Workitems).Append("\n");
            sb.Append("  Navigator: ").Append(Navigator).Append("\n");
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
            return this.Equals(obj as CapabilitiesFeatureSupport);
        }

        /// <summary>
        /// Returns true if CapabilitiesFeatureSupport instances are equal
        /// </summary>
        /// <param name="other">Instance of CapabilitiesFeatureSupport to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CapabilitiesFeatureSupport other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.TextToSpeech == other.TextToSpeech ||
                    this.TextToSpeech != null &&
                    this.TextToSpeech.Equals(other.TextToSpeech)
                ) &&
                (
                    this.SpeechToText == other.SpeechToText ||
                    this.SpeechToText != null &&
                    this.SpeechToText.Equals(other.SpeechToText)
                ) &&
                (
                    this.NaturalLanguageUnderstanding == other.NaturalLanguageUnderstanding ||
                    this.NaturalLanguageUnderstanding != null &&
                    this.NaturalLanguageUnderstanding.Equals(other.NaturalLanguageUnderstanding)
                ) &&
                (
                    this.Grammars == other.Grammars ||
                    this.Grammars != null &&
                    this.Grammars.Equals(other.Grammars)
                ) &&
                (
                    this.Workitems == other.Workitems ||
                    this.Workitems != null &&
                    this.Workitems.Equals(other.Workitems)
                ) &&
                (
                    this.Navigator == other.Navigator ||
                    this.Navigator != null &&
                    this.Navigator.Equals(other.Navigator)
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
                if (this.TextToSpeech != null)
                    hash = hash * 59 + this.TextToSpeech.GetHashCode();

                if (this.SpeechToText != null)
                    hash = hash * 59 + this.SpeechToText.GetHashCode();

                if (this.NaturalLanguageUnderstanding != null)
                    hash = hash * 59 + this.NaturalLanguageUnderstanding.GetHashCode();

                if (this.Grammars != null)
                    hash = hash * 59 + this.Grammars.GetHashCode();

                if (this.Workitems != null)
                    hash = hash * 59 + this.Workitems.GetHashCode();

                if (this.Navigator != null)
                    hash = hash * 59 + this.Navigator.GetHashCode();

                return hash;
            }
        }
    }

}
