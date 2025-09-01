using Core.Animations;
using Core.Components;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.BellsAndWhistles
{
    public struct SeaplantSpawnPoint
    {
        public Vector2 spawnPoint { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public SeaPlantType seaplantType { get; set;}
        public SeaplantSpawnPoint(Vector2 spawnPoint,SeaPlantType seaPlantType)
        {
            this.spawnPoint = spawnPoint;
            this.seaplantType = seaPlantType;
        }
    }
    public enum SeaPlantType
    {
        Seaweed,
        SeaGrasses,
        CoralShort,
        CoralTall

    }
    internal struct SeaPlant
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public SeaPlantType plantType { get; set; }
        [JsonRequired]
        private Rectangle[] spriteRect;
        [JsonRequired]
        private string texturePath;
        [JsonRequired]
        private int animationFPS;
        public SeaPlant(SeaPlantType type, Rectangle[] spriteRect,string path,int animationFPS)
        {
            this.plantType = type;
            this.spriteRect = spriteRect;
            this.texturePath = path;
            this.animationFPS = animationFPS;
        }
        private Rectangle[] GenerateAnimationFrames()
        {
            if(spriteRect.Length <= 2) { return spriteRect; }

            Rectangle[] rectToReturn = new Rectangle[(2*spriteRect.Count())-2];
            for(int i = 0; i < spriteRect.Length; i++)
            {
                rectToReturn[i] = spriteRect[i];
                if (i != 0&&i!= spriteRect.Length-1) 
                {
                    rectToReturn[i] = spriteRect[spriteRect.Length-1-i];
                }
            }
            return rectToReturn;
        }
        public Sprite GetSprite(Vector2 position, float layer)=> new Sprite(position, spriteRect[0], texturePath, "", layer).AddAnimation(new Animation("move", animationFPS, GenerateAnimationFrames()));
  
    }
}
