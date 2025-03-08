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
        AddableToMenu = 1 << 1,
        DisplayableOnCounter = 1 << 2,
        Cuttable = 1 << 3,
        Friable = 1<<4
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
