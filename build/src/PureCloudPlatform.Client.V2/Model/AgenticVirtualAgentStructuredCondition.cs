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
    /// A structured input validation condition.
    /// AgenticVirtualAgentStructuredCondition is an interface (abstract class). It is one of the following class variants, which implement this interface: AgenticVirtualAgentStructuredRule, AgenticVirtualAgentStructuredConditionGroup, or AgenticVirtualAgentStructuredConditionOutdatedSdkVersion.
    /// AgenticVirtualAgentStructuredConditionOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    public interface AgenticVirtualAgentStructuredCondition
    {
    }

    public class AgenticVirtualAgentStructuredConditionConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AgenticVirtualAgentStructuredCondition);
        }

        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            JObject jsonObject = JObject.Load(reader);

            int countMatch = 0;

            bool isAgenticVirtualAgentStructuredRuleMatch = AgenticVirtualAgentStructuredRule.matchesJsonData(jsonObject);
            if (isAgenticVirtualAgentStructuredRuleMatch) countMatch++;
            bool isAgenticVirtualAgentStructuredConditionGroupMatch = AgenticVirtualAgentStructuredConditionGroup.matchesJsonData(jsonObject);
            if (isAgenticVirtualAgentStructuredConditionGroupMatch) countMatch++;

            // Defaults to default
            // countMatch == 0 - Value does not match any oneOf alternative
            // countMatch > 1 - Value matches more than one oneOf alternative

            if (countMatch == 0) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredConditionOutdatedSdkVersion>(serializer);
            }

            if (countMatch > 1) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredConditionOutdatedSdkVersion>(serializer);
            }

            if (isAgenticVirtualAgentStructuredRuleMatch) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredRule>(serializer);
            }
            if (isAgenticVirtualAgentStructuredConditionGroupMatch) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredConditionGroup>(serializer);
            }

            return jsonObject.ToObject<AgenticVirtualAgentStructuredConditionOutdatedSdkVersion>(serializer);
        }

        public override bool CanWrite => false;

        public override void WriteJson(
            JsonWriter writer,
            object value,
            JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }


}
