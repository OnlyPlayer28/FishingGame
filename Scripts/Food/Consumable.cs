using Core.Components;
using Core.InventoryManagement;
using Fishing.Core.Components;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Food
{
    public enum FoodState
    {
        Raw,
        Grilled,
        Fried,
        Cooked
    }
    public class Consumable : IAddableToInventory, ISellable
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public FoodState foodState { get; set; }
        [JsonRequired]
        private Rectangle spriteBounds;
        [JsonRequired]
        private string texturePath;
        [JsonConstructor]
        public Consumable(int id, string name, Rectangle spriteBounds,string texturePath, float rarity,FoodState foodState,int price,Tags tags)
            : base(id, name, new Sprite(Vector2.Zero, spriteBounds, texturePath, name), rarity,tags)
        {
            this.foodState = foodState;
                this.price = price;
        }
        public Consumable(int id, string name, Sprite sprite, float rarity, FoodState foodState, int price, Tags tags)
         : base(id, name,sprite, rarity, tags)
        {
            this.foodState = foodState;
            this.price = price;
        }
        public Consumable(Consumable consumable,int price)
            : base(consumable.ID, consumable.name, consumable.sprite, consumable.rarity, consumable.tags)
        {
            this.foodState = consumable.foodState;
            this.price = price;
        }


        public override IAddableToInventory Clone()
        {
            return new Consumable(ID,name,sprite,rarity,foodState,price,tags);
        }

        public int price { get ; set; }
    }
}
