using Core.Components;
using Core.Debug;
using Newtonsoft.Json;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Converters;

namespace Fishing.Scripts.Restaurant.Customers
{
    public enum Part
    {
        Head,
        Torso,
        Hair,
        Accessory
    }
    internal struct BodyPart
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public Part bodyPart { get; private set; }
        public string name { get; private set; }
        [JsonRequired]
        private string texturePath;
        [JsonRequired]
        private Rectangle spriteRect;
        private Color[] colorVariations;

        [JsonConstructor]
        public BodyPart(Part bodyPart,string name,Rectangle spriteRect,string texturePath, Color[] colorVariations)
        {
            this.bodyPart = bodyPart;
            this.name = name;
            this.spriteRect = spriteRect;
            this.texturePath = texturePath;
            this.colorVariations = colorVariations;
        }

        public Sprite GetSprite() => new Sprite(Vector2.Zero, spriteRect, texturePath);
        ///TODO: return random color
        public Color GetColor() => colorVariations[0];
    }
}
