using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Core.Components
{
    [Flags]
    public enum Tags
    {
        None = 0,
        AddableToMenu = 1 << 0,
        DisplayableOnCounter = 1 << 1,
        Cuttable = 1 << 2,
        Friable = 1<<3,
        Craftable=1<<4,
        Cephalopods= 1<<5,
        Fish = 1<<6,
        Bakeable = 1<<7
    }
    public interface ITaggable
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public Tags tags { get; set; }
    }
    public static class TagsHelper
    {
        public static bool HasTag(this Tags tags, Tags tagToCheckFor)
        {
            return (tags & tagToCheckFor) == tagToCheckFor;
        }
    }
}
