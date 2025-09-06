using Core.InventoryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Components;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Fishing.Core.Components;
using Newtonsoft.Json.Converters;

namespace Fishing.Scripts.Food
{
    public enum FishSpecies
    {
        Squid,
        Tuna,
        Salmon,
        Octopus,
        Crab,
        Lobster,
        Shrimp,
        Trout,
        Oysters
    }
    public class Fish : IAddableToInventory,ISellable
    {
        public int price { get; set; }
        public Vector2 minAndMaxDepth { get; private set; }

        public float difficulty { get;private set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public WeatherType weatherType { get;private set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public FishSpecies species { get; set; }

        [JsonRequired]
        private Rectangle spriteBounds;
        [JsonRequired]
        private string texturePath;

        [JsonConstructor]
        public Fish(int ID, string name, int price, FishSpecies species,float rarity,float difficulty,Vector2 minAndMaxDepth,Tags tags,WeatherType weatherType, Rectangle spriteBounds, string texturePath)
            :base(ID, name, new Sprite(Vector2.Zero, spriteBounds, texturePath, name), rarity,tags)
        {
            this.price = price;
            this.species = species;
            this.difficulty = difficulty;
            this.minAndMaxDepth = minAndMaxDepth;
            this.texturePath = texturePath;
            this.spriteBounds = spriteBounds;
            this.weatherType = this.weatherType;
        }

        public Fish(Fish fish) 
            : base(fish.ID,fish.name,fish.sprite,fish.rarity,fish.tags)
        {
            this.price = fish.price;
            this.species = fish.species;
            this.difficulty = fish.difficulty;
            this.minAndMaxDepth = fish.minAndMaxDepth;
        }

        public override Fish Clone()
        {
            return new Fish(this);
        }
    }
}
