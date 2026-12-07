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
    /// AnomalyDetectionMonitoringQueueOperation
    /// </summary>
    [DataContract]
    public partial class AnomalyDetectionMonitoringQueueOperation :  IEquatable<AnomalyDetectionMonitoringQueueOperation>
    {
        /// <summary>
        /// Operation to perform on the specified queues
        /// </summary>
        /// <value>Operation to perform on the specified queues</value>
        [JsonConverter(typeof(UpgradeSdkEnumConverter))]
        public enum OperationEnum
        {
            /// <summary>
            /// Your SDK version is out of date and an unknown enum value was encountered. 
            /// Please upgrade the SDK using the command "Upgrade-Package PureCloudApiSdk" 
            /// in the Package Manager Console
            /// </summary>
            [EnumMember(Value = "OUTDATED_SDK_VERSION")]
            OutdatedSdkVersion,
            
            /// <summary>
            /// Enum Add for "Add"
            /// </summary>
            [EnumMember(Value = "Add")]
            Add,
            
            /// <summary>
            /// Enum Remove for "Remove"
            /// </summary>
            [EnumMember(Value = "Remove")]
            Remove
        }
        /// <summary>
        /// Operation to perform on the specified queues
        /// </summary>
        /// <value>Operation to perform on the specified queues</value>
        [DataMember(Name="operation", EmitDefaultValue=false)]
        public OperationEnum? Operation { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoringQueueOperation" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected AnomalyDetectionMonitoringQueueOperation() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="AnomalyDetectionMonitoringQueueOperation" /> class.
        /// </summary>
        /// <param name="Operation">Operation to perform on the specified queues (required).</param>
        /// <param name="QueueIds">The IDs of the queues to which the operation will be applied (required).</param>
        public AnomalyDetectionMonitoringQueueOperation(OperationEnum? Operation = null, List<string> QueueIds = null)
        {
            this.Operation = Operation;
            this.QueueIds = QueueIds;
            
        }
        




        /// <summary>
        /// The IDs of the queues to which the operation will be applied
        /// </summary>
        /// <value>The IDs of the queues to which the operation will be applied</value>
        [DataMember(Name="queueIds", EmitDefaultValue=false)]
        public List<string> QueueIds { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class AnomalyDetectionMonitoringQueueOperation {\n");

            sb.Append("  Operation: ").Append(Operation).Append("\n");
            sb.Append("  QueueIds: ").Append(QueueIds).Append("\n");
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
            return this.Equals(obj as AnomalyDetectionMonitoringQueueOperation);
        }

        /// <summary>
        /// Returns true if AnomalyDetectionMonitoringQueueOperation instances are equal
        /// </summary>
        /// <param name="other">Instance of AnomalyDetectionMonitoringQueueOperation to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(AnomalyDetectionMonitoringQueueOperation other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.Operation == other.Operation ||
                    this.Operation != null &&
                    this.Operation.Equals(other.Operation)
                ) &&
                (
                    this.QueueIds == other.QueueIds ||
                    this.QueueIds != null &&
                    this.QueueIds.SequenceEqual(other.QueueIds)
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
                if (this.Operation != null)
                    hash = hash * 59 + this.Operation.GetHashCode();

                if (this.QueueIds != null)
                    hash = hash * 59 + this.QueueIds.GetHashCode();

                return hash;
            }
        }
    }

}
