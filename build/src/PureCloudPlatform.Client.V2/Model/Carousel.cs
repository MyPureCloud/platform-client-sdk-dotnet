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
    /// A WhatsApp Carousel messaging template definition
    /// </summary>
    [DataContract]
    public partial class Carousel :  IEquatable<Carousel>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="Carousel" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Carousel() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Carousel" /> class.
        /// </summary>
        /// <param name="Cards">List of cards in a carousels template. (required).</param>
        public Carousel(List<CarouselCard> Cards = null)
        {
            this.Cards = Cards;
            
        }
        


        /// <summary>
        /// List of cards in a carousels template.
        /// </summary>
        /// <value>List of cards in a carousels template.</value>
        [DataMember(Name="cards", EmitDefaultValue=false)]
        public List<CarouselCard> Cards { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Carousel {\n");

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
            return this.Equals(obj as Carousel);
        }

        /// <summary>
        /// Returns true if Carousel instances are equal
        /// </summary>
        /// <param name="other">Instance of Carousel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Carousel other)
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
