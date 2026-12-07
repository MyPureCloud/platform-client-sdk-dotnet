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
    /// MeteredAppUsageCreate
    /// </summary>
    [DataContract]
    public partial class MeteredAppUsageCreate :  IEquatable<MeteredAppUsageCreate>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="MeteredAppUsageCreate" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MeteredAppUsageCreate() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MeteredAppUsageCreate" /> class.
        /// </summary>
        /// <param name="Name">Name.</param>
        /// <param name="AppId">The ID of the app. (required).</param>
        /// <param name="UsageQuantity">The quantity of this usage entry. (required).</param>
        /// <param name="DateOccurred">The date when this usage occurred. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z (required).</param>
        public MeteredAppUsageCreate(string Name = null, string AppId = null, double? UsageQuantity = null, DateTime? DateOccurred = null)
        {
            this.Name = Name;
            this.AppId = AppId;
            this.UsageQuantity = UsageQuantity;
            this.DateOccurred = DateOccurred;
            
        }
        


        /// <summary>
        /// The globally unique identifier for the object.
        /// </summary>
        /// <value>The globally unique identifier for the object.</value>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; private set; }



        /// <summary>
        /// Gets or Sets Name
        /// </summary>
        [DataMember(Name="name", EmitDefaultValue=false)]
        public string Name { get; set; }



        /// <summary>
        /// The ID of the app.
        /// </summary>
        /// <value>The ID of the app.</value>
        [DataMember(Name="appId", EmitDefaultValue=false)]
        public string AppId { get; set; }



        /// <summary>
        /// The quantity of this usage entry.
        /// </summary>
        /// <value>The quantity of this usage entry.</value>
        [DataMember(Name="usageQuantity", EmitDefaultValue=false)]
        public double? UsageQuantity { get; set; }



        /// <summary>
        /// The date when this usage occurred. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date when this usage occurred. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateOccurred", EmitDefaultValue=false)]
        public DateTime? DateOccurred { get; set; }



        /// <summary>
        /// A confirmation value assigned to this request for use in debugging or dispute settlement.
        /// </summary>
        /// <value>A confirmation value assigned to this request for use in debugging or dispute settlement.</value>
        [DataMember(Name="confirmation", EmitDefaultValue=false)]
        public string Confirmation { get; private set; }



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
            sb.Append("class MeteredAppUsageCreate {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  AppId: ").Append(AppId).Append("\n");
            sb.Append("  UsageQuantity: ").Append(UsageQuantity).Append("\n");
            sb.Append("  DateOccurred: ").Append(DateOccurred).Append("\n");
            sb.Append("  Confirmation: ").Append(Confirmation).Append("\n");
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
            return this.Equals(obj as MeteredAppUsageCreate);
        }

        /// <summary>
        /// Returns true if MeteredAppUsageCreate instances are equal
        /// </summary>
        /// <param name="other">Instance of MeteredAppUsageCreate to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MeteredAppUsageCreate other)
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
                    this.AppId == other.AppId ||
                    this.AppId != null &&
                    this.AppId.Equals(other.AppId)
                ) &&
                (
                    this.UsageQuantity == other.UsageQuantity ||
                    this.UsageQuantity != null &&
                    this.UsageQuantity.Equals(other.UsageQuantity)
                ) &&
                (
                    this.DateOccurred == other.DateOccurred ||
                    this.DateOccurred != null &&
                    this.DateOccurred.Equals(other.DateOccurred)
                ) &&
                (
                    this.Confirmation == other.Confirmation ||
                    this.Confirmation != null &&
                    this.Confirmation.Equals(other.Confirmation)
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

                if (this.AppId != null)
                    hash = hash * 59 + this.AppId.GetHashCode();

                if (this.UsageQuantity != null)
                    hash = hash * 59 + this.UsageQuantity.GetHashCode();

                if (this.DateOccurred != null)
                    hash = hash * 59 + this.DateOccurred.GetHashCode();

                if (this.Confirmation != null)
                    hash = hash * 59 + this.Confirmation.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
