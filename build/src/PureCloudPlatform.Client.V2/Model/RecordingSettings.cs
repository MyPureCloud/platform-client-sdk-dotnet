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
    /// RecordingSettings
    /// </summary>
    [DataContract]
    public partial class RecordingSettings :  IEquatable<RecordingSettings>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordingSettings" /> class.
        /// </summary>
        /// <param name="MaxSimultaneousStreams">Maximum number of simultaneous screen recording streams.</param>
        /// <param name="MaxConfigurableScreenRecordingStreams">Upper limit that maxSimultaneousStreams can be configured.</param>
        /// <param name="RegionalRecordingStorageEnabled">Store call recordings in the region where they are intended to be recorded, otherwise in the organization&#39;s home region.</param>
        /// <param name="RecordingPlaybackUrlTtl">The duration in minutes for which the generated URL for recording playback remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes..</param>
        /// <param name="RecordingBatchDownloadUrlTtl">The duration in minutes for which the generated URL for recording batch download remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes..</param>
        /// <param name="StopRecordingWhenOnlyExternalParticipants">Whether to stop recording in conference when only external participants remain.</param>
        /// <param name="HierarchyAccessControlEnabled">Whether hierarchy access control using the Reports To management chain is enabled for the organization.</param>
        public RecordingSettings(int? MaxSimultaneousStreams = null, int? MaxConfigurableScreenRecordingStreams = null, bool? RegionalRecordingStorageEnabled = null, int? RecordingPlaybackUrlTtl = null, int? RecordingBatchDownloadUrlTtl = null, bool? StopRecordingWhenOnlyExternalParticipants = null, bool? HierarchyAccessControlEnabled = null)
        {
            this.MaxSimultaneousStreams = MaxSimultaneousStreams;
            this.MaxConfigurableScreenRecordingStreams = MaxConfigurableScreenRecordingStreams;
            this.RegionalRecordingStorageEnabled = RegionalRecordingStorageEnabled;
            this.RecordingPlaybackUrlTtl = RecordingPlaybackUrlTtl;
            this.RecordingBatchDownloadUrlTtl = RecordingBatchDownloadUrlTtl;
            this.StopRecordingWhenOnlyExternalParticipants = StopRecordingWhenOnlyExternalParticipants;
            this.HierarchyAccessControlEnabled = HierarchyAccessControlEnabled;
            
        }
        


        /// <summary>
        /// Maximum number of simultaneous screen recording streams
        /// </summary>
        /// <value>Maximum number of simultaneous screen recording streams</value>
        [DataMember(Name="maxSimultaneousStreams", EmitDefaultValue=false)]
        public int? MaxSimultaneousStreams { get; set; }



        /// <summary>
        /// Upper limit that maxSimultaneousStreams can be configured
        /// </summary>
        /// <value>Upper limit that maxSimultaneousStreams can be configured</value>
        [DataMember(Name="maxConfigurableScreenRecordingStreams", EmitDefaultValue=false)]
        public int? MaxConfigurableScreenRecordingStreams { get; set; }



        /// <summary>
        /// Store call recordings in the region where they are intended to be recorded, otherwise in the organization&#39;s home region
        /// </summary>
        /// <value>Store call recordings in the region where they are intended to be recorded, otherwise in the organization&#39;s home region</value>
        [DataMember(Name="regionalRecordingStorageEnabled", EmitDefaultValue=false)]
        public bool? RegionalRecordingStorageEnabled { get; set; }



        /// <summary>
        /// The duration in minutes for which the generated URL for recording playback remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes.
        /// </summary>
        /// <value>The duration in minutes for which the generated URL for recording playback remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes.</value>
        [DataMember(Name="recordingPlaybackUrlTtl", EmitDefaultValue=false)]
        public int? RecordingPlaybackUrlTtl { get; set; }



        /// <summary>
        /// The duration in minutes for which the generated URL for recording batch download remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes.
        /// </summary>
        /// <value>The duration in minutes for which the generated URL for recording batch download remains valid.The default duration is set to 60 minutes, with a minimum allowable duration of 2 minutes and a maximum of 60 minutes.</value>
        [DataMember(Name="recordingBatchDownloadUrlTtl", EmitDefaultValue=false)]
        public int? RecordingBatchDownloadUrlTtl { get; set; }



        /// <summary>
        /// Whether to stop recording in conference when only external participants remain
        /// </summary>
        /// <value>Whether to stop recording in conference when only external participants remain</value>
        [DataMember(Name="stopRecordingWhenOnlyExternalParticipants", EmitDefaultValue=false)]
        public bool? StopRecordingWhenOnlyExternalParticipants { get; set; }



        /// <summary>
        /// Whether hierarchy access control using the Reports To management chain is enabled for the organization
        /// </summary>
        /// <value>Whether hierarchy access control using the Reports To management chain is enabled for the organization</value>
        [DataMember(Name="hierarchyAccessControlEnabled", EmitDefaultValue=false)]
        public bool? HierarchyAccessControlEnabled { get; set; }


        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class RecordingSettings {\n");

            sb.Append("  MaxSimultaneousStreams: ").Append(MaxSimultaneousStreams).Append("\n");
            sb.Append("  MaxConfigurableScreenRecordingStreams: ").Append(MaxConfigurableScreenRecordingStreams).Append("\n");
            sb.Append("  RegionalRecordingStorageEnabled: ").Append(RegionalRecordingStorageEnabled).Append("\n");
            sb.Append("  RecordingPlaybackUrlTtl: ").Append(RecordingPlaybackUrlTtl).Append("\n");
            sb.Append("  RecordingBatchDownloadUrlTtl: ").Append(RecordingBatchDownloadUrlTtl).Append("\n");
            sb.Append("  StopRecordingWhenOnlyExternalParticipants: ").Append(StopRecordingWhenOnlyExternalParticipants).Append("\n");
            sb.Append("  HierarchyAccessControlEnabled: ").Append(HierarchyAccessControlEnabled).Append("\n");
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
            return this.Equals(obj as RecordingSettings);
        }

        /// <summary>
        /// Returns true if RecordingSettings instances are equal
        /// </summary>
        /// <param name="other">Instance of RecordingSettings to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RecordingSettings other)
        {
            // credit: http://stackoverflow.com/a/10454552/677735
            if (other == null)
                return false;

            return true &&
                (
                    this.MaxSimultaneousStreams == other.MaxSimultaneousStreams ||
                    this.MaxSimultaneousStreams != null &&
                    this.MaxSimultaneousStreams.Equals(other.MaxSimultaneousStreams)
                ) &&
                (
                    this.MaxConfigurableScreenRecordingStreams == other.MaxConfigurableScreenRecordingStreams ||
                    this.MaxConfigurableScreenRecordingStreams != null &&
                    this.MaxConfigurableScreenRecordingStreams.Equals(other.MaxConfigurableScreenRecordingStreams)
                ) &&
                (
                    this.RegionalRecordingStorageEnabled == other.RegionalRecordingStorageEnabled ||
                    this.RegionalRecordingStorageEnabled != null &&
                    this.RegionalRecordingStorageEnabled.Equals(other.RegionalRecordingStorageEnabled)
                ) &&
                (
                    this.RecordingPlaybackUrlTtl == other.RecordingPlaybackUrlTtl ||
                    this.RecordingPlaybackUrlTtl != null &&
                    this.RecordingPlaybackUrlTtl.Equals(other.RecordingPlaybackUrlTtl)
                ) &&
                (
                    this.RecordingBatchDownloadUrlTtl == other.RecordingBatchDownloadUrlTtl ||
                    this.RecordingBatchDownloadUrlTtl != null &&
                    this.RecordingBatchDownloadUrlTtl.Equals(other.RecordingBatchDownloadUrlTtl)
                ) &&
                (
                    this.StopRecordingWhenOnlyExternalParticipants == other.StopRecordingWhenOnlyExternalParticipants ||
                    this.StopRecordingWhenOnlyExternalParticipants != null &&
                    this.StopRecordingWhenOnlyExternalParticipants.Equals(other.StopRecordingWhenOnlyExternalParticipants)
                ) &&
                (
                    this.HierarchyAccessControlEnabled == other.HierarchyAccessControlEnabled ||
                    this.HierarchyAccessControlEnabled != null &&
                    this.HierarchyAccessControlEnabled.Equals(other.HierarchyAccessControlEnabled)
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
                if (this.MaxSimultaneousStreams != null)
                    hash = hash * 59 + this.MaxSimultaneousStreams.GetHashCode();

                if (this.MaxConfigurableScreenRecordingStreams != null)
                    hash = hash * 59 + this.MaxConfigurableScreenRecordingStreams.GetHashCode();

                if (this.RegionalRecordingStorageEnabled != null)
                    hash = hash * 59 + this.RegionalRecordingStorageEnabled.GetHashCode();

                if (this.RecordingPlaybackUrlTtl != null)
                    hash = hash * 59 + this.RecordingPlaybackUrlTtl.GetHashCode();

                if (this.RecordingBatchDownloadUrlTtl != null)
                    hash = hash * 59 + this.RecordingBatchDownloadUrlTtl.GetHashCode();

                if (this.StopRecordingWhenOnlyExternalParticipants != null)
                    hash = hash * 59 + this.StopRecordingWhenOnlyExternalParticipants.GetHashCode();

                if (this.HierarchyAccessControlEnabled != null)
                    hash = hash * 59 + this.HierarchyAccessControlEnabled.GetHashCode();

                return hash;
            }
        }
    }

}
