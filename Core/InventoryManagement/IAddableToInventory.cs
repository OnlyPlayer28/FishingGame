using Core.Components;
using Fishing.Core.Components;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Core.InventoryManagement
{
    public class IAddableToInventory : ITaggable
    {
        public  int ID { get; set; }
        public string name { get; set; }
        [JsonIgnore]
        public Sprite sprite { get; set; }
        public float rarity { get; set; }
        public Tags tags { get ; set; }

        public IAddableToInventory(int id, string name, Sprite sprite,float rarity,Tags tags)
        {
            this.name = name;
            this.sprite = new Sprite(sprite);
            this.rarity = rarity;
            this.ID = id;
            this.tags = tags;
        }
       /* [OnDeserialized]
        public void OnDeserialized(StreamingContext context)
        {
            this.sprite = new Sprite(sprite);
        }*/
        public virtual IAddableToInventory Clone() { return this; }

    }
}
