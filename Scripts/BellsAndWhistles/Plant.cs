using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Components;
using Core.Effects;
using Core.Particles;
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
        private ParticleEmmiter onClickParticles;
        public Plant(Vector2 position,float layer,PlantType plantType)
        {
            this.plantType = plantType;
            this.plantSprite = new Sprite(position, GetPlantBounds(this.plantType), "Art/UI/UI", layer: layer);
            Particle particleTemplate = new Particle(new Sprite(Vector2.Zero, new Rectangle(0,0,3,3), "Art/Props/enviroment", layer: layer - .00001f));
            switch (this.plantType)
            {
                case PlantType.Cactus:
                    particleTemplate.sprite.tilemapLocationRect = new Rectangle(27, 74, 3, 3);
                    break;
                case PlantType.PottedPlantTall:
                    particleTemplate.sprite.tilemapLocationRect = new Rectangle(30, 74, 3, 3);
                    break;
            }
            particleTemplate.AddEffect(new Move(Vector2.Zero, .15f, particleTemplate.sprite, 45, goBackToOriginalState: false, randomDirection: true));
            particleTemplate.AddEffect(new Fade(.12f, particleTemplate.sprite, goBackToOriginalState: false));
            onClickParticles = new ParticleEmmiter(particleTemplate, Helper.GetRectFromVector2(position, plantSprite.size / 2), Game1.contentManager, 0, ParticleSpawnMode.Burst,6, false);
            LoadContent(Game1.contentManager);

            InputManager.OnMouseClickEvent += OnMouseCLick;
        }
        private void OnMouseCLick(Object o,MouseInputEventArgs e)
        {
            if (InputManager.GetMouseRect().Intersects(plantSprite.GetCollisionRect()))
            {
                onClickParticles.PlayOnce();
            }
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
            onClickParticles.Draw(spriteBatch);
        }

        public void LoadContent(ContentManager contentManager)
        {
            plantSprite.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            onClickParticles.Update(gameTime);
            plantSprite.Update(gameTime);
        }
    }
}
