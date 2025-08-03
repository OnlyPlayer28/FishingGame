using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Audio;
using Core.Cameras;
using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Fishing.Scripts.BellsAndWhistles
{
    enum Direction
    {
        Left=-1,
        Right=1
    }
    internal class BackgroundMovingObject : IComponent
    {
        public Sprite movingSprite;
        private Direction movementDirection;
#nullable enable
        private string? soundToMake;
#nullable disable
        private float soundGeneratingInterval;
        private float movementSpeed=15f;
        public EventHandler OnDestroyEvent {  get; set; }

        private float timer;
        private float soundTimer;
        private int movementBoundary;

        public BackgroundMovingObject(Sprite movingSprite, Direction movementDirection, string soundToMake=null, float soundGeneratingInterval=2f)
        {
            this.movingSprite = movingSprite;
            this.movementDirection = movementDirection;
            this.soundToMake = soundToMake;
            this.soundGeneratingInterval = soundGeneratingInterval;

            movementBoundary = this.movementDirection == Direction.Left ? -(int)this.movingSprite.size.X : (int)this.movingSprite.size.X + (int)(Game1.resolution.X / CameraManager.GetCurrentCamera().zoom);
            timer = this.soundGeneratingInterval;
            soundTimer = this.soundGeneratingInterval;

            if (this.movingSprite.animations.Count > 0)
            {
                movingSprite.PlayAnimation(movingSprite.animations.First());
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            movingSprite.Draw(spriteBatch);
        }

        public void LoadContent(ContentManager contentManager)
        {
            movingSprite.LoadContent(contentManager);
        }

        public void Update(GameTime gameTime)
        {
            timer -=(float)gameTime.ElapsedGameTime.TotalSeconds;
            if(soundToMake != null)
            {
                soundTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (soundTimer <= 0)
                {
                    AudioManager.PlayCue(soundToMake);
                    soundTimer = soundGeneratingInterval+ReferenceHolder.random.Next(0,3);
                }
            }

            movingSprite.position += new Vector2((int)movementDirection, 0) * movementSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            if ((movementDirection == Direction.Right && movingSprite.position.X > movementBoundary) || (movementDirection == Direction.Left && movingSprite.position.X < movementBoundary))
            {
                OnDestroyEvent?.Invoke(this, EventArgs.Empty);
            }
            movingSprite.Update(gameTime);
        }
    }
}
