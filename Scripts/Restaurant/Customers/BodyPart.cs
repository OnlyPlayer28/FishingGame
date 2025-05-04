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
using Core;

namespace Fishing.Scripts.Restaurant.Customers
{
    public enum Part
    {
        Head,
        Torso,
        Hair,
        Accessory
    }
    internal  struct BodyPart
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public  Part bodyPart { get ; private set; }
        public string name { get; private set; }
        [JsonRequired]
        private  string texturePath;
        [JsonRequired]
        private  Rectangle spriteRect;
        [JsonRequired]
        private  Color[] colorVariations;
        [JsonRequired]
        private  Vector2 origin;

        [JsonConstructor]
        public BodyPart(Part bodyPart,string name,Rectangle spriteRect,string texturePath, Color[] colorVariations,Vector2 origin)
        {
            this.bodyPart = bodyPart;
            this.name = name;
            this.spriteRect = spriteRect;
            this.texturePath = texturePath;
            this.colorVariations = colorVariations;
            this.origin = origin;
        }

        public Sprite GetSprite() => new Sprite(Vector2.Zero, spriteRect, texturePath).setPosition(origin);
        public Color GetColor() => colorVariations[ReferenceHolder.random.Next(0,colorVariations.Length)];
    }
}
