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
    /// Template carousel object.
    /// </summary>
    [DataContract]
    public partial class ConversationNotificationTemplateCarousel :  IEquatable<ConversationNotificationTemplateCarousel>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationNotificationTemplateCarousel" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ConversationNotificationTemplateCarousel() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationNotificationTemplateCarousel" /> class.
        /// </summary>
        /// <param name="Cards">An array of template card objects. (required).</param>
        public ConversationNotificationTemplateCarousel(List<ConversationNotificationTemplateCard> Cards = null)
        {
            this.Cards = Cards;
            
        }
        


        /// <summary>
        /// An array of template card objects.
        /// </summary>
        /// <value>An array of template card objects.</value>
        [DataMember(Name="cards", EmitDefaultValue=false)]
        public List<ConversationNotificationTemplateCard> Cards { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ConversationNotificationTemplateCarousel {\n");

            sb.Append("  Cards: ").Append(Cards).Append("\n");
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
            return this.Equals(obj as ConversationNotificationTemplateCarousel);
        }

        /// <summary>
        /// Returns true if ConversationNotificationTemplateCarousel instances are equal
        /// </summary>
        /// <param name="other">Instance of ConversationNotificationTemplateCarousel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ConversationNotificationTemplateCarousel other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Cards == other.Cards ||
                    this.Cards != null &&
                    this.Cards.SequenceEqual(other.Cards)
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
                if (this.Cards != null)
                    hash = hash * 59 + this.Cards.GetHashCode();

                return hash;
            }
        }
    }

}
