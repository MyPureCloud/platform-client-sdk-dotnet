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
    /// ParkedSettings
    /// </summary>
    [DataContract]
    public partial class ParkedSettings :  IEquatable<ParkedSettings>
    {
        /// <summary>
        /// The action taken when the parked timer elapses.
        /// </summary>
        /// <value>The action taken when the parked timer elapses.</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum OnParkedTimerElapsedEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Returntoassignee for "ReturnToAssignee"
            /// </summary>
            [EnumMember(Value = "ReturnToAssignee")]
            Returntoassignee,
            
            /// <summary>
            /// Enum Runworkitemflow for "RunWorkitemFlow"
            /// </summary>
            [EnumMember(Value = "RunWorkitemFlow")]
            Runworkitemflow
        }
        /// <summary>
        /// The action taken when the parked timer elapses.
        /// </summary>
        /// <value>The action taken when the parked timer elapses.</value>
        [DataMember(Name="onParkedTimerElapsed", EmitDefaultValue=false)]
        public OnParkedTimerElapsedEnum? OnParkedTimerElapsed { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ParkedSettings" /> class.
        /// </summary>
        /// <param name="Enabled">Enable the parked timer..</param>
        /// <param name="MaxDurationSeconds">The time in seconds the Workitem will stay parked..</param>
        /// <param name="OnParkedTimerElapsed">The action taken when the parked timer elapses..</param>
        public ParkedSettings(bool? Enabled = null, int? MaxDurationSeconds = null, OnParkedTimerElapsedEnum? OnParkedTimerElapsed = null)
        {
            this.Enabled = Enabled;
            this.MaxDurationSeconds = MaxDurationSeconds;
            this.OnParkedTimerElapsed = OnParkedTimerElapsed;
            
        }
        


        /// <summary>
        /// Enable the parked timer.
        /// </summary>
        /// <value>Enable the parked timer.</value>
        [DataMember(Name="enabled", EmitDefaultValue=false)]
        public bool? Enabled { get; set; }



        /// <summary>
        /// The time in seconds the Workitem will stay parked.
        /// </summary>
        /// <value>The time in seconds the Workitem will stay parked.</value>
        [DataMember(Name="maxDurationSeconds", EmitDefaultValue=false)]
        public int? MaxDurationSeconds { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ParkedSettings {\n");

            sb.Append("  Enabled: ").Append(Enabled).Append("\n");
            sb.Append("  MaxDurationSeconds: ").Append(MaxDurationSeconds).Append("\n");
            sb.Append("  OnParkedTimerElapsed: ").Append(OnParkedTimerElapsed).Append("\n");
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
            return this.Equals(obj as ParkedSettings);
        }

        /// <summary>
        /// Returns true if ParkedSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of ParkedSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ParkedSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Enabled == other.Enabled ||
                    this.Enabled != null &&
                    this.Enabled.Equals(other.Enabled)
                ) &&
                (
                    this.MaxDurationSeconds == other.MaxDurationSeconds ||
                    this.MaxDurationSeconds != null &&
                    this.MaxDurationSeconds.Equals(other.MaxDurationSeconds)
                ) &&
                (
                    this.OnParkedTimerElapsed == other.OnParkedTimerElapsed ||
                    this.OnParkedTimerElapsed != null &&
                    this.OnParkedTimerElapsed.Equals(other.OnParkedTimerElapsed)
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
                if (this.Enabled != null)
                    hash = hash * 59 + this.Enabled.GetHashCode();

                if (this.MaxDurationSeconds != null)
                    hash = hash * 59 + this.MaxDurationSeconds.GetHashCode();

                if (this.OnParkedTimerElapsed != null)
                    hash = hash * 59 + this.OnParkedTimerElapsed.GetHashCode();

                return hash;
            }
        }
    }

}
