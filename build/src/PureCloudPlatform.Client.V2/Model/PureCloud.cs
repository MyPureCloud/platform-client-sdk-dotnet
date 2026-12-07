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
    /// PureCloud
    /// </summary>
    [DataContract]
    public partial class PureCloud :  IEquatable<PureCloud>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PureCloud" /> class.
        /// </summary>
        /// <param name="Name">Name.</param>
        /// <param name="Disabled">Disabled.</param>
        /// <param name="NativeLoginExceptionsEnabled">NativeLoginExceptionsEnabled.</param>
        /// <param name="NativeLoginExceptionGroupIds">NativeLoginExceptionGroupIds.</param>
        public PureCloud(string Name = null, bool? Disabled = null, bool? NativeLoginExceptionsEnabled = null, List<string> NativeLoginExceptionGroupIds = null)
        {
            this.Name = Name;
            this.Disabled = Disabled;
            this.NativeLoginExceptionsEnabled = NativeLoginExceptionsEnabled;
            this.NativeLoginExceptionGroupIds = NativeLoginExceptionGroupIds;
            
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
        /// Gets or Sets Disabled
        /// </summary>
        [DataMember(Name="disabled", EmitDefaultValue=false)]
        public bool? Disabled { get; set; }



        /// <summary>
        /// Gets or Sets NativeLoginExceptionsEnabled
        /// </summary>
        [DataMember(Name="nativeLoginExceptionsEnabled", EmitDefaultValue=false)]
        public bool? NativeLoginExceptionsEnabled { get; set; }



        /// <summary>
        /// Gets or Sets NativeLoginExceptionGroupIds
        /// </summary>
        [DataMember(Name="nativeLoginExceptionGroupIds", EmitDefaultValue=false)]
        public List<string> NativeLoginExceptionGroupIds { get; set; }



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
            sb.Append("class PureCloud {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Disabled: ").Append(Disabled).Append("\n");
            sb.Append("  NativeLoginExceptionsEnabled: ").Append(NativeLoginExceptionsEnabled).Append("\n");
            sb.Append("  NativeLoginExceptionGroupIds: ").Append(NativeLoginExceptionGroupIds).Append("\n");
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
            return this.Equals(obj as PureCloud);
        }

        /// <summary>
        /// Returns true if PureCloud instances are equal
        /// </summary>
        /// <param name="other">Instance of PureCloud to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(PureCloud other)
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
                    this.Disabled == other.Disabled ||
                    this.Disabled != null &&
                    this.Disabled.Equals(other.Disabled)
                ) &&
                (
                    this.NativeLoginExceptionsEnabled == other.NativeLoginExceptionsEnabled ||
                    this.NativeLoginExceptionsEnabled != null &&
                    this.NativeLoginExceptionsEnabled.Equals(other.NativeLoginExceptionsEnabled)
                ) &&
                (
                    this.NativeLoginExceptionGroupIds == other.NativeLoginExceptionGroupIds ||
                    this.NativeLoginExceptionGroupIds != null &&
                    this.NativeLoginExceptionGroupIds.SequenceEqual(other.NativeLoginExceptionGroupIds)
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

                if (this.Disabled != null)
                    hash = hash * 59 + this.Disabled.GetHashCode();

                if (this.NativeLoginExceptionsEnabled != null)
                    hash = hash * 59 + this.NativeLoginExceptionsEnabled.GetHashCode();

                if (this.NativeLoginExceptionGroupIds != null)
                    hash = hash * 59 + this.NativeLoginExceptionGroupIds.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                return hash;
            }
        }
    }

}
