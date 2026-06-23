using Core.Animations;
using Core.Effects;
using Core.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using Core.Debug;

namespace Core.Components
{
    public enum Origin
    {
        BottomCenter,
        Center,
        BottomLeft,
        BottomRight,
        CenterLeft,
        CenterRight,
        TopCenter,
        TopRight,
        TopLeft
    }
    public class Sprite : AffectableByEffects,IComponent, IPosition, ILayerable,ICloneable,IActive
    {
        public string name { get; set; }
        [JsonIgnore]
        public Rectangle spriteRect { get; set; }
        public Rectangle tilemapLocationRect { get; set; }
        public Vector2 origin { get; private set; } = Vector2.Zero;
        [JsonIgnore]
        public Texture2D texture { get; private set; }
        public Color color { get; set; } = Color.White;
        public string texturePath { get; private set; }
        [JsonIgnore]
        public override float layer { get; set; }
        public Vector2 tilemapPosition { get; set; }
        public SpriteEffects spriteEffects { get; set; }
        public List<Animation> animations { get;private set; } = new List<Animation> ();
        public bool isActive { get; set; } = true;

        public Sprite(Vector2 position, Vector2 size, Vector2 tilemapPosition, string texturePath, string name = "", float layer = 0f)
        {
            this.name = name;
            this.position = position;
            this.size = size;
            this.texturePath = texturePath;
            this.layer = layer;

            this.spriteRect = new Rectangle();
            tilemapLocationRect = new Rectangle((int)tilemapPosition.X, (int)tilemapPosition.Y, (int)this.size.X, (int)this.size.Y);
        }
        [JsonConstructor]
        public Sprite(Vector2 position, Rectangle tilemapLocationRect, string texturePath, string name = "", List<Animation> animations = default, float layer = 0)
        {
            this.name = name;
            this.position = position;
            this.tilemapLocationRect = tilemapLocationRect;
            this.texturePath = texturePath;
            this.layer = layer;
            this.size = new Vector2(this.tilemapLocationRect.Width, this.tilemapLocationRect.Height);
            if (animations != null)
                this.animations = animations.ToList();
            else
                this.animations = new List<Animation>();
        }
        public Sprite(Vector2 position, Rectangle tilemapLocationRect, string texturePath, string name="", float layer=0, params Animation[] animations)
        {
            this.name = name;
            this.position = position;
            this.tilemapLocationRect = tilemapLocationRect;
            this.texturePath = texturePath;
            this.layer = layer;
            this.size = new Vector2(this.tilemapLocationRect.Width, this.tilemapLocationRect.Height);//
            if (animations != null)
                this.animations = animations.ToList();
            else
                this.animations = new List<Animation>();
            this.color = Color.White;
            this.spriteRect = new Rectangle();
        }
        public Sprite(Vector2 position, Texture2D texture, string name = "", float layer = 0, params Animation[] animations)
        {
            this.name = name;
            this.position = position;
            this.texture = LineTool.pointTexture;
            this.tilemapLocationRect =new Rectangle(0,0,this.texture.Width,this.texture.Height) ;
            this.layer = layer;
            this.size = new Vector2(this.tilemapLocationRect.Width, this.tilemapLocationRect.Height);//
            if (animations != null)
                this.animations = animations.ToList();
            else
                this.animations = new List<Animation>();
            this.color = Color.White;
            this.spriteRect = new Rectangle();
        }
        /// <summary>
        /// construcor for particles
        /// </summary>
        /// <param name="texture"></param>
        /// <param name="name"></param>
        /// <param name="layer"></param>
        /// <param name="animations"></param>
        public Sprite(Texture2D texture, string name = "", float layer = 0, params Animation[] animations)
        {
            this.name = name;
            this.position = Vector2.Zero;
            this.texture = LineTool.pointTexture;
            this.tilemapLocationRect = new Rectangle(0, 0, this.texture.Width, this.texture.Height);
            this.layer = layer;
            this.size = new Vector2(this.tilemapLocationRect.Width, this.tilemapLocationRect.Height);//
            if (animations != null)
                this.animations = animations.ToList();
            else
                this.animations = new List<Animation>();
            this.color = Color.White;
            this.spriteRect = new Rectangle();
        }
        public Sprite(Sprite sprite)
        {
            name = sprite.name;
            position = sprite.position;
            size = sprite.size;
            texturePath = sprite.texturePath;
            texture = sprite.texture;
            layer = sprite.layer;
            spriteRect = sprite.spriteRect;
            tilemapLocationRect = sprite.tilemapLocationRect;
            color = sprite.color;
            scale= sprite.scale;
            transparency = sprite.transparency;
            if (sprite.animations.Count > 0)
            {
                foreach (var item in sprite.animations)
                {
                    animations.Add(new Animation(item));
                }
            }
            else
            {
                animations = new List<Animation>();
            }
            effects = new List<IEffect>();

        }
        /// <summary>
        /// Use only for testing/debugging purposes! Dont draw nor update this sprite otherwise the game's gonna crash!
        /// </summary>
        public Sprite()
        {

        }
        /// <summary>
        /// Defines a new texturePath and textureCoordinates for the sprite.Using "default" as path resets the sprite to default.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="tilemapLocationRect"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public Sprite SetNewPathAndLocationRect(string path, Rectangle tilemapLocationRect,ContentManager content)
        {
            if(path == "default")
            {
                this.tilemapLocationRect = new Rectangle(0, 0, 0, 0);
                return this;
            }

            this.tilemapLocationRect = tilemapLocationRect;
            if(texturePath!= path)
            {
                this.texturePath = path;
                LoadContent(content);
            }

            return this;
        }
        public Sprite SetRandomRotation()
        {
            this.rotation = MathHelper.ToRadians( ReferenceHolder.random.Next(1, 360));
            return this;
        }
        public Sprite SetColor(Color color)
        {
            this.color = color;
            return this;
        }
        public Sprite AddEffect(IEffect effectToAdd)
        {
            base.AddEffect(effectToAdd);
            return this;
        }
        public Sprite SetTransparency(float transparency)
        {
            this.transparency = transparency;
            return this;
        }
        public Sprite SetLayer(float layer)
        {
            this.layer = layer;
            return this;
        }
        public bool HasEffectsPlaying()=>effects.Count > 0;
        public Sprite SetOrigin(Vector2 origin)
        {
            this.origin = origin;
            return this;
        }
        public Sprite SetOrigin(Origin origin)
        {
            switch (origin)
            {
                case Origin.BottomCenter:
                    this.origin = new Vector2((int)(size.X / 2), size.Y);
                    break;
                case Origin.Center:
                    this.origin = new Vector2((int)(size.X / 2), (int)(size.Y / 2));
                    break;
                case Origin.BottomLeft:
                    this.origin = new Vector2(size.X, (int)(size.Y));
                    break;
                case Origin.BottomRight:
                    this.origin = new Vector2((int)(size.X ), (int)(size.Y));
                    break;
                case Origin.CenterLeft:
                    this.origin = new Vector2((int)(size.X), (int)(size.Y / 2));
                    break;
                case Origin.CenterRight:
                    this.origin = new Vector2((int)(size.X), (int)(size.Y / 2));
                    break;
                case Origin.TopCenter:
                    this.origin = new Vector2((int)(size.X / 2),0);
                    break;
                case Origin.TopRight:
                    this.origin = new Vector2((int)(size.X ), 0);
                    break;
                case Origin.TopLeft:
                    this.origin = new Vector2(0, 0);
                    break;
                default:
                    break;
            }
            return this;
        }
        public Vector2 getPosition()
        {
            return position - origin;
        }
        public Rectangle GetCollisionRect()
        {
            return new Rectangle((int)position.X-(int)origin.X,(int)position.Y-(int)origin.Y,(int)size.X,(int)size.Y);
        }
        public Sprite setPosition(Vector2 position)
        {
            this.position = position-origin;
            return this;
        }
        public Sprite SetScale(float scale)
        {
            this.scale = scale;
            return this;
        }
        public Sprite SetSpriteEffects(SpriteEffects spriteEffects)
        {
            this.spriteEffects = spriteEffects;
            return this;
        }
        public void SetTexture(Texture2D texture)
        {
            this.texture = texture;
        }
        public override void LoadContent(ContentManager contentManager)
        {
            if(texturePath == null) { return; }

                texture = contentManager.Load<Texture2D>(texturePath);

        }
        public Sprite AddAnimation(Animation animationToAdd)
        {
            if(animations.Any(p=>p.name== animationToAdd.name)) { return this; }
            animations.Add(animationToAdd);
            return this;
        }
        public Sprite PlayAnimation(Animation animationToPlay,bool looping = true)
        {
            animations.Where(p => p == animationToPlay).FirstOrDefault().Play().SetLooping(looping);
            return this;
        }
        public Sprite PlayAnimation(string name,bool looping = true)
        {
            if(animations.Any(p=>p.name == name))
            {
                foreach (var item in animations)
                {
                    if(item.name == name)
                    {
                        item.Play().SetLooping(looping);
                    }
                    else
                    {
                        item.Stop();
                    }
                }
            }
            return this;
        }
        public void StopAllAnimation()
        {
            animations.ForEach(p => p.Stop());
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!isActive) { return; }
            try
            {

                if (animations.Any(p=>p.state == AnimationState.Playing))
                {
                    spriteBatch.Draw(texture, position+posOffset,animations.Where(p=>p.state==AnimationState.Playing).First().GetCurrentFrameRect(), color * transparency, rotation, origin, scale, spriteEffects, layer);
                }
                else
                {
                    spriteBatch.Draw(texture, position+posOffset,tilemapLocationRect, color * transparency, rotation, origin, scale, spriteEffects, layer);
                }
            }catch(Exception e )
            {
                System.Diagnostics.Debug.WriteLine(e);
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
            foreach (var item in animations)
            {
                if(item.state == AnimationState.Playing)
                {
                    item.Update(gameTime);
                }
            }
            base.Update(gameTime);
            spriteRect = new Rectangle((int)(position.X-origin.X), (int)(position.Y-origin.Y), (int)size.X, (int)size.Y);
        }

        public override object Clone()
        {
            return new Sprite(this);
        }

        public IActive SetActive(bool active)
        {
            return this;
        }
    }
}
