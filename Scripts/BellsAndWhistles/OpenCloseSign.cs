using Core;
using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.BellsAndWhistles
{
    class OpenCloseSign : IComponent
    {
        private Sprite baseSpriteOff;
        private Sprite baseSpriteOn;
        private Sprite neonOverlay;
        private bool drawTurnedOffNeon = true;
        private float flickerDuration = .065f;
        private int minTimeBetweenFlickers = 10;

        private float flickerTimer;

        public OpenCloseSign(Vector2 position)
        {
            baseSpriteOff = new Sprite(position, new Rectangle(100, 56, 19, 9), "Art/UI/UI", layer: Layer.Entity);
            baseSpriteOn = new Sprite(position, new Rectangle(100, 65, 19, 9), "Art/UI/UI", layer: Layer.Entity);
            neonOverlay = new Sprite(position-Vector2.One, new Rectangle(99, 74, 21, 9), "Art/UI/UI", layer: Layer.EntityOverlay).SetTransparency(.2f);

            Game1.player.restaurantManager.OnRestarantCloseEvent += OnRestaurantClosed;
            Game1.player.restaurantManager.OnRestaurantOpenEvent += OnRestaurantOpen;


            flickerTimer = 12.5f;
        }
        public void OnRestaurantOpen(Object o,EventArgs e)
        {
            drawTurnedOffNeon = false;
        }
        public void OnRestaurantClosed(Object o,EventArgs e)
        {
            drawTurnedOffNeon = true;
        }
        private float GenerateTimeUntilNextFlicker() => ReferenceHolder.random.Next(minTimeBetweenFlickers, minTimeBetweenFlickers*2);
        public void Draw(SpriteBatch spriteBatch)
        {
            if (drawTurnedOffNeon)
            {
                baseSpriteOff.Draw(spriteBatch);
            }
            else
            {
                baseSpriteOn.Draw(spriteBatch);
                neonOverlay.Draw(spriteBatch);
            }
        }

        public void LoadContent(ContentManager contentManager)
        {
            baseSpriteOn.LoadContent(contentManager);
            baseSpriteOff.LoadContent(contentManager);
            neonOverlay.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        { 

            if (Game1.player.restaurantManager.isOpen) {

                flickerTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (flickerTimer <= 0)
                {
                    if (flickerTimer >= -flickerDuration) { drawTurnedOffNeon = true; }
                    else { drawTurnedOffNeon = false; flickerTimer = GenerateTimeUntilNextFlicker(); }
                }
            }
            else
            {
                drawTurnedOffNeon = true;
            }
        }
    }
}
