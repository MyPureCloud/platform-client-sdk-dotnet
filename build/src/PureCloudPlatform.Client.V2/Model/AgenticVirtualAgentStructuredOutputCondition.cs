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
    /// A structured tool-output condition.
    /// AgenticVirtualAgentStructuredOutputCondition is an interface (abstract class). It is one of the following class variants, which implement this interface: AgenticVirtualAgentStructuredOutputRule, AgenticVirtualAgentStructuredOutputConditionGroup, or AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion.
    /// AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion is used to prevent deserialization errors - e.g. outdated SDK version: a new class variant has been introduced in the Platform API (compared to the version of the Platform API used to build this version of the SDK).
    /// </summary>
    public interface AgenticVirtualAgentStructuredOutputCondition
    {
    }

    public class AgenticVirtualAgentStructuredOutputConditionConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AgenticVirtualAgentStructuredOutputCondition);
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

            bool isAgenticVirtualAgentStructuredOutputRuleMatch = AgenticVirtualAgentStructuredOutputRule.matchesJsonData(jsonObject);
            if (isAgenticVirtualAgentStructuredOutputRuleMatch) countMatch++;
            bool isAgenticVirtualAgentStructuredOutputConditionGroupMatch = AgenticVirtualAgentStructuredOutputConditionGroup.matchesJsonData(jsonObject);
            if (isAgenticVirtualAgentStructuredOutputConditionGroupMatch) countMatch++;

            // Defaults to default
            // countMatch == 0 - Value does not match any oneOf alternative
            // countMatch > 1 - Value matches more than one oneOf alternative

            if (countMatch == 0) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion>(serializer);
            }

            if (countMatch > 1) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion>(serializer);
            }

            if (isAgenticVirtualAgentStructuredOutputRuleMatch) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredOutputRule>(serializer);
            }
            if (isAgenticVirtualAgentStructuredOutputConditionGroupMatch) {
                return jsonObject.ToObject<AgenticVirtualAgentStructuredOutputConditionGroup>(serializer);
            }

            return jsonObject.ToObject<AgenticVirtualAgentStructuredOutputConditionOutdatedSdkVersion>(serializer);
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
