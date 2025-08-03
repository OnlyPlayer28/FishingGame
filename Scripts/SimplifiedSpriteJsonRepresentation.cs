using Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Animations;
using Newtonsoft.Json;

namespace Fishing.Scripts
{

    public struct SimplifiedSpriteJsonRepresentation
    {
        public string path;
        public string spriteName;
        public Rectangle mainSpriteTilemapPosition;
        public Rectangle[] animationFrames;
        public int animationFPS;

        [JsonConstructor]
        public SimplifiedSpriteJsonRepresentation(string path,string spriteName, Rectangle mainSpriteTilemapPosition,int animationFPS=1,params Rectangle[] animationFrames)
        {
            this.path = path;
            this.spriteName = spriteName;
            this.mainSpriteTilemapPosition = mainSpriteTilemapPosition;
            this.animationFrames = animationFrames;
            this.animationFPS = animationFPS;
        }
        public Sprite GetSprite()
        {
            Sprite sprite = new Sprite(Vector2.Zero, mainSpriteTilemapPosition, path,spriteName);
            if(animationFrames.Length>0 )
            {
                sprite.AddAnimation(new Animation("animation", animationFPS, animationFrames.ToArray()));
            }
            return sprite;
        }
    }
}
