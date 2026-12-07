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
    /// AgenticVirtualAgentVersion
    /// </summary>
    [DataContract]
    public partial class AgenticVirtualAgentVersion :  IEquatable<AgenticVirtualAgentVersion>
    {
        /// <summary>
        /// The current status of the virtual agent version.
        /// </summary>
        /// <value>The current status of the virtual agent version.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum StatusEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Draft for "Draft"
            /// </summary>
            [EnumMember(Value = "Draft")]
            Draft,
            
            /// <summary>
            /// Enum Testready for "TestReady"
            /// </summary>
            [EnumMember(Value = "TestReady")]
            Testready,
            
            /// <summary>
            /// Enum Productionready for "ProductionReady"
            /// </summary>
            [EnumMember(Value = "ProductionReady")]
            Productionready
        }
        /// <summary>
        /// The current status of the virtual agent version.
        /// </summary>
        /// <value>The current status of the virtual agent version.</value>
        [DataMember(Name="status", EmitDefaultValue=false)]
        public StatusEnum? Status { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AgenticVirtualAgentVersion" /> class.
        /// </summary>
        /// <param name="SelfUri">SelfUri.</param>
        /// <param name="Status">The current status of the virtual agent version..</param>
        /// <param name="Definition">The definition of the virtual agent..</param>
        public AgenticVirtualAgentVersion(string SelfUri = null, StatusEnum? Status = null, AgenticVirtualAgentVersionDefinition Definition = null)
        {
            this.SelfUri = SelfUri;
            this.Status = Status;
            this.Definition = Definition;
            
        }
        


        /// <summary>
        /// The virtual agent version.
        /// </summary>
        /// <value>The virtual agent version.</value>
        [DataMember(Name="version", EmitDefaultValue=false)]
        public string Version { get; private set; }



        /// <summary>
        /// Gets or Sets SelfUri
        /// </summary>
        [DataMember(Name="selfUri", EmitDefaultValue=false)]
        public string SelfUri { get; set; }



        /// <summary>
        /// The virtual agent this version belongs to.
        /// </summary>
        /// <value>The virtual agent this version belongs to.</value>
        [DataMember(Name="virtualAgent", EmitDefaultValue=false)]
        public AddressableEntityRef VirtualAgent { get; private set; }





        /// <summary>
        /// The date and time the virtual agent version was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date and time the virtual agent version was created. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateCreated", EmitDefaultValue=false)]
        public DateTime? DateCreated { get; private set; }



        /// <summary>
        /// The date and time the virtual agent version was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z
        /// </summary>
        /// <value>The date and time the virtual agent version was last modified. Date time is represented as an ISO-8601 string. For example: yyyy-MM-ddTHH:mm:ss[.mmm]Z</value>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; private set; }



        /// <summary>
        /// The definition of the virtual agent.
        /// </summary>
        /// <value>The definition of the virtual agent.</value>
        [DataMember(Name="definition", EmitDefaultValue=false)]
        public AgenticVirtualAgentVersionDefinition Definition { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AgenticVirtualAgentVersion {\n");

            sb.Append("  Version: ").Append(Version).Append("\n");
            sb.Append("  SelfUri: ").Append(SelfUri).Append("\n");
            sb.Append("  VirtualAgent: ").Append(VirtualAgent).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  DateCreated: ").Append(DateCreated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  Definition: ").Append(Definition).Append("\n");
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
            return this.Equals(obj as AgenticVirtualAgentVersion);
        }

        /// <summary>
        /// Returns true if AgenticVirtualAgentVersion instances are equal
        /// </summary>
        /// <param name="other">Instance of AgenticVirtualAgentVersion to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AgenticVirtualAgentVersion other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Version == other.Version ||
                    this.Version != null &&
                    this.Version.Equals(other.Version)
                ) &&
                (
                    this.SelfUri == other.SelfUri ||
                    this.SelfUri != null &&
                    this.SelfUri.Equals(other.SelfUri)
                ) &&
                (
                    this.VirtualAgent == other.VirtualAgent ||
                    this.VirtualAgent != null &&
                    this.VirtualAgent.Equals(other.VirtualAgent)
                ) &&
                (
                    this.Status == other.Status ||
                    this.Status != null &&
                    this.Status.Equals(other.Status)
                ) &&
                (
                    this.DateCreated == other.DateCreated ||
                    this.DateCreated != null &&
                    this.DateCreated.Equals(other.DateCreated)
                ) &&
                (
                    this.DateModified == other.DateModified ||
                    this.DateModified != null &&
                    this.DateModified.Equals(other.DateModified)
                ) &&
                (
                    this.Definition == other.Definition ||
                    this.Definition != null &&
                    this.Definition.Equals(other.Definition)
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
                if (this.Version != null)
                    hash = hash * 59 + this.Version.GetHashCode();

                if (this.SelfUri != null)
                    hash = hash * 59 + this.SelfUri.GetHashCode();

                if (this.VirtualAgent != null)
                    hash = hash * 59 + this.VirtualAgent.GetHashCode();

                if (this.Status != null)
                    hash = hash * 59 + this.Status.GetHashCode();

                if (this.DateCreated != null)
                    hash = hash * 59 + this.DateCreated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.Definition != null)
                    hash = hash * 59 + this.Definition.GetHashCode();

                return hash;
            }
        }
    }

}
