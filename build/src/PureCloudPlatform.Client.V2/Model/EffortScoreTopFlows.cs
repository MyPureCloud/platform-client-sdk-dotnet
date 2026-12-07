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
    /// Top flows for the filtered window, grouped by panel
    /// </summary>
    [DataContract]
    public partial class EffortScoreTopFlows :  IEquatable<EffortScoreTopFlows>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EffortScoreTopFlows" /> class.
        /// </summary>
        /// <param name="Digital">Top digital flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel.</param>
        /// <param name="Voice">Top voice flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel.</param>
        /// <param name="DigitalBot">Top digital bot flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel.</param>
        /// <param name="Meta">Limits applied to this ranking. Not a panel - do not iterate it as one.</param>
        public EffortScoreTopFlows(List<EffortScoreFlow> Digital = null, List<EffortScoreFlow> Voice = null, List<EffortScoreFlow> DigitalBot = null, EffortScoreTopFlowsMeta Meta = null)
        {
            this.Digital = Digital;
            this.Voice = Voice;
            this.DigitalBot = DigitalBot;
            this.Meta = Meta;
            
        }
        


        /// <summary>
        /// Top digital flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel
        /// </summary>
        /// <value>Top digital flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel</value>
        [DataMember(Name="digital", EmitDefaultValue=false)]
        public List<EffortScoreFlow> Digital { get; set; }



        /// <summary>
        /// Top voice flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel
        /// </summary>
        /// <value>Top voice flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel</value>
        [DataMember(Name="voice", EmitDefaultValue=false)]
        public List<EffortScoreFlow> Voice { get; set; }



        /// <summary>
        /// Top digital bot flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel
        /// </summary>
        /// <value>Top digital bot flows, ordered by descending count. Empty when the panel has no qualifying flows; null only if the backend omitted the panel</value>
        [DataMember(Name="digitalBot", EmitDefaultValue=false)]
        public List<EffortScoreFlow> DigitalBot { get; set; }



        /// <summary>
        /// Limits applied to this ranking. Not a panel - do not iterate it as one
        /// </summary>
        /// <value>Limits applied to this ranking. Not a panel - do not iterate it as one</value>
        [DataMember(Name="meta", EmitDefaultValue=false)]
        public EffortScoreTopFlowsMeta Meta { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EffortScoreTopFlows {\n");

            sb.Append("  Digital: ").Append(Digital).Append("\n");
            sb.Append("  Voice: ").Append(Voice).Append("\n");
            sb.Append("  DigitalBot: ").Append(DigitalBot).Append("\n");
            sb.Append("  Meta: ").Append(Meta).Append("\n");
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
            return this.Equals(obj as EffortScoreTopFlows);
        }

        /// <summary>
        /// Returns true if EffortScoreTopFlows instances are equal
        /// </summary>
        /// <param name="other">Instance of EffortScoreTopFlows to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EffortScoreTopFlows other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Digital == other.Digital ||
                    this.Digital != null &&
                    this.Digital.SequenceEqual(other.Digital)
                ) &&
                (
                    this.Voice == other.Voice ||
                    this.Voice != null &&
                    this.Voice.SequenceEqual(other.Voice)
                ) &&
                (
                    this.DigitalBot == other.DigitalBot ||
                    this.DigitalBot != null &&
                    this.DigitalBot.SequenceEqual(other.DigitalBot)
                ) &&
                (
                    this.Meta == other.Meta ||
                    this.Meta != null &&
                    this.Meta.Equals(other.Meta)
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
                if (this.Digital != null)
                    hash = hash * 59 + this.Digital.GetHashCode();

                if (this.Voice != null)
                    hash = hash * 59 + this.Voice.GetHashCode();

                if (this.DigitalBot != null)
                    hash = hash * 59 + this.DigitalBot.GetHashCode();

                if (this.Meta != null)
                    hash = hash * 59 + this.Meta.GetHashCode();

                return hash;
            }
        }
    }

}
