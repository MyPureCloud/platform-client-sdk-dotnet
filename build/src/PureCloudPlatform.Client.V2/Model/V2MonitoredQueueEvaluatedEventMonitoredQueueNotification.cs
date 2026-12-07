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
    /// V2MonitoredQueueEvaluatedEventMonitoredQueueNotification
    /// </summary>
    [DataContract]
    public partial class V2MonitoredQueueEvaluatedEventMonitoredQueueNotification :  IEquatable<V2MonitoredQueueEvaluatedEventMonitoredQueueNotification>
    {
        /// <summary>
        /// Gets or Sets Action
        /// </summary>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum ActionEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Unknown for "Unknown"
            /// </summary>
            [EnumMember(Value = "Unknown")]
            Unknown,
            
            /// <summary>
            /// Enum Add for "Add"
            /// </summary>
            [EnumMember(Value = "Add")]
            Add,
            
            /// <summary>
            /// Enum Remove for "Remove"
            /// </summary>
            [EnumMember(Value = "Remove")]
            Remove,
            
            /// <summary>
            /// Enum Evaluate for "Evaluate"
            /// </summary>
            [EnumMember(Value = "Evaluate")]
            Evaluate
        }
        /// <summary>
        /// Gets or Sets Action
        /// </summary>
        [DataMember(Name="action", EmitDefaultValue=false)]
        public ActionEnum? Action { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="V2MonitoredQueueEvaluatedEventMonitoredQueueNotification" /> class.
        /// </summary>
        /// <param name="Id">Id.</param>
        /// <param name="OverallAnomalyScore">OverallAnomalyScore.</param>
        /// <param name="DateLastEvaluated">DateLastEvaluated.</param>
        /// <param name="DateModified">DateModified.</param>
        /// <param name="Action">Action.</param>
        public V2MonitoredQueueEvaluatedEventMonitoredQueueNotification(string Id = null, double? OverallAnomalyScore = null, DateTime? DateLastEvaluated = null, DateTime? DateModified = null, ActionEnum? Action = null)
        {
            this.Id = Id;
            this.OverallAnomalyScore = OverallAnomalyScore;
            this.DateLastEvaluated = DateLastEvaluated;
            this.DateModified = DateModified;
            this.Action = Action;
            
        }
        


        /// <summary>
        /// Gets or Sets Id
        /// </summary>
        [DataMember(Name="id", EmitDefaultValue=false)]
        public string Id { get; set; }



        /// <summary>
        /// Gets or Sets OverallAnomalyScore
        /// </summary>
        [DataMember(Name="overallAnomalyScore", EmitDefaultValue=false)]
        public double? OverallAnomalyScore { get; set; }



        /// <summary>
        /// Gets or Sets DateLastEvaluated
        /// </summary>
        [DataMember(Name="dateLastEvaluated", EmitDefaultValue=false)]
        public DateTime? DateLastEvaluated { get; set; }



        /// <summary>
        /// Gets or Sets DateModified
        /// </summary>
        [DataMember(Name="dateModified", EmitDefaultValue=false)]
        public DateTime? DateModified { get; set; }




        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class V2MonitoredQueueEvaluatedEventMonitoredQueueNotification {\n");

            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  OverallAnomalyScore: ").Append(OverallAnomalyScore).Append("\n");
            sb.Append("  DateLastEvaluated: ").Append(DateLastEvaluated).Append("\n");
            sb.Append("  DateModified: ").Append(DateModified).Append("\n");
            sb.Append("  Action: ").Append(Action).Append("\n");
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
            return this.Equals(obj as V2MonitoredQueueEvaluatedEventMonitoredQueueNotification);
        }

        /// <summary>
        /// Returns true if V2MonitoredQueueEvaluatedEventMonitoredQueueNotification instances are equal
        /// </summary>
        /// <param name="other">Instance of V2MonitoredQueueEvaluatedEventMonitoredQueueNotification to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(V2MonitoredQueueEvaluatedEventMonitoredQueueNotification other)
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
                    this.OverallAnomalyScore == other.OverallAnomalyScore ||
                    this.OverallAnomalyScore != null &&
                    this.OverallAnomalyScore.Equals(other.OverallAnomalyScore)
                ) &&
                (
                    this.DateLastEvaluated == other.DateLastEvaluated ||
                    this.DateLastEvaluated != null &&
                    this.DateLastEvaluated.Equals(other.DateLastEvaluated)
                ) &&
                (
                    this.DateModified == other.DateModified ||
                    this.DateModified != null &&
                    this.DateModified.Equals(other.DateModified)
                ) &&
                (
                    this.Action == other.Action ||
                    this.Action != null &&
                    this.Action.Equals(other.Action)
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

                if (this.OverallAnomalyScore != null)
                    hash = hash * 59 + this.OverallAnomalyScore.GetHashCode();

                if (this.DateLastEvaluated != null)
                    hash = hash * 59 + this.DateLastEvaluated.GetHashCode();

                if (this.DateModified != null)
                    hash = hash * 59 + this.DateModified.GetHashCode();

                if (this.Action != null)
                    hash = hash * 59 + this.Action.GetHashCode();

                return hash;
            }
        }
    }

}
