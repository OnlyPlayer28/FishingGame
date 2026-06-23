using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Audio;
using Core.Cameras;
using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Fishing.Scripts.BellsAndWhistles
{
    enum Direction
    {
        Left=-1,
        Right=1,
        Random = 0
    }
    internal class BackgroundMovingObject : IComponent
    {
        [JsonRequired]
        private SimplifiedSpriteJsonRepresentation spriteData;
        [JsonIgnore]
        public Sprite movingSprite;
        [JsonRequired]
        [JsonConverter(typeof(StringEnumConverter))]
        private Direction movementDirection;
#nullable enable
        [JsonRequired]
        private string? soundToMake;
#nullable disable
        [JsonRequired]
        private float soundGeneratingInterval;
        [JsonRequired]
        private float soundGeneratingIntervalVariance;
        [JsonRequired]
        private float movementSpeed;
        [JsonIgnore]
        public EventHandler OnDestroyEvent {  get; set; }
        [JsonRequired]
        private float spawnChance { get; set; }

        public Vector2 minAndMaxYSpawnPos { get; set; }

        private float timer;
        private float soundTimer;
        private int movementBoundary;
        

        [JsonConstructor]
        public BackgroundMovingObject(SimplifiedSpriteJsonRepresentation spriteData, Direction movementDirection, string soundToMake, float soundGeneratingInterval, float movementSpeed,float soundGeneratingIntervalVariance, float spawnChance,Vector2 minAndMaxYSpawnPos)
        {
            this.spriteData = spriteData;
            this.movingSprite = this.spriteData.GetSprite();
            this.movementDirection = movementDirection;
            this.soundToMake = soundToMake;
            this.soundGeneratingInterval = soundGeneratingInterval;
            this.movementSpeed = movementSpeed;
            this.soundGeneratingIntervalVariance = soundGeneratingIntervalVariance;
            this.spawnChance = spawnChance;
            this.minAndMaxYSpawnPos = minAndMaxYSpawnPos;
            this.timer = this.soundGeneratingInterval;
            soundTimer = this.soundGeneratingInterval;
            if (this.movementDirection == Direction.Random)
            {
                if (ReferenceHolder.random.NextDouble() >= .5)
                    this.movementDirection = Direction.Left;
                else
                    this.movementDirection = Direction.Right;
            }
            movementBoundary = this.movementDirection == Direction.Left ? -(int)this.movingSprite.size.X : (int)this.movingSprite.size.X + (int)(Game1.resolution.X / CameraManager.GetCurrentCamera().zoom);
        }

        public BackgroundMovingObject(Sprite movingSprite, Direction movementDirection, string soundToMake=null, float soundGeneratingInterval=2f)
        {
            this.movingSprite = movingSprite;
            this.movementDirection = movementDirection;
            this.soundToMake = soundToMake;
            this.soundGeneratingInterval = soundGeneratingInterval;
            if (this.movementDirection == Direction.Random) 
            {
                if(ReferenceHolder.random.NextDouble()>=.5)
                    this.movementDirection = Direction.Left;
                else
                    this.movementDirection = Direction.Right;
            }
            movementBoundary = this.movementDirection == Direction.Left ? -(int)this.movingSprite.size.X : (int)this.movingSprite.size.X + (int)(Game1.resolution.X / CameraManager.GetCurrentCamera().zoom);
            timer = this.soundGeneratingInterval;
            soundTimer = this.soundGeneratingInterval;

        }
        public void PrepareObject()
        {
            this.movingSprite.setPosition(new Vector2(movingSprite.position.X, ReferenceHolder.random.Next((int)minAndMaxYSpawnPos.X, (int)minAndMaxYSpawnPos.Y + 1)));
            StartAnimation();
        }
        private BackgroundMovingObject StartAnimation()
        {
            if (this.movingSprite.animations.Count > 0)
            {
                movingSprite.PlayAnimation(movingSprite.animations.First());
            }
            return this;
        }
        public BackgroundMovingObject GetCopy()
        {
            return new BackgroundMovingObject(this.spriteData,this.movementDirection,this.soundToMake,this.soundGeneratingInterval,this.movementSpeed,this.soundGeneratingIntervalVariance,this.spawnChance,this.minAndMaxYSpawnPos);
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
