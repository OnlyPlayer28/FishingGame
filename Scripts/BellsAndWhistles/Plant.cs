using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Fishing.Scripts.BellsAndWhistles
{
    public enum PlantType
    {
        Cactus,
        PottedPlantTall
    }
    class Plant : IComponent
    {
        private Sprite plantSprite;
        private PlantType plantType;
        public Plant(Vector2 position,float layer,PlantType plantType)
        {
            this.plantType = plantType;
            this.plantSprite = new Sprite(position, GetPlantBounds(this.plantType), "Art/UI/UI", layer: layer);
            LoadContent(Game1.contentManager);

        }
        private Rectangle GetPlantBounds(PlantType plantType)
        {
            switch (plantType)
            {
                case PlantType.Cactus:
                    return new Rectangle(20,63, 7, 9);
                case PlantType.PottedPlantTall:
                    return new Rectangle(85,34,13,24);
                default:
                    return new Rectangle();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            plantSprite.Draw(spriteBatch);
        }

        public void LoadContent(ContentManager contentManager)
        {
            plantSprite.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            plantSprite.Update(gameTime);
        }
    }
}
