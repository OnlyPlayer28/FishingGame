using Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Effects
{
    public class DefaultEffects
    {
    }

    public   class Fade : IEffect
    {
        private float fadeIncrement = 0f;

        private float originalTransparency;
        public Fade(float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool,IActive> setActiveDelegate = null) 
            : base(length, itemAffectableByEffectRef, startDelay, isLooping,goBackToOriginalState,setActiveDelegate)
        {
            originalTransparency = base.itemAffectedByEffectRef.transparency;
            fadeIncrement = originalTransparency / length;
        }
        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.transparency = originalTransparency;
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (base.delayTimer == null)
            {
                itemAffectedByEffectRef.transparency -= fadeIncrement * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Fade(this.length, affectableByEffects, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }
    }
    public class FadeIn : IEffect
    {
        private float fadeIncrement = 0f;

        private float originalTransparency;
        public FadeIn(float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null)
            : base(length, itemAffectableByEffectRef, startDelay, isLooping,goBackToOriginalState,setActiveDelegate)
        {
            fadeIncrement = 1 / length;
            originalTransparency = base.itemAffectedByEffectRef.transparency;
        }
        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.transparency = originalTransparency;
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (base.delayTimer == null)
            {
                itemAffectedByEffectRef.transparency += fadeIncrement * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new FadeIn( this.length, this.itemAffectedByEffectRef, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }

    }
    public class Shake : IEffect
    {
        private float intensity;

    
        public Shake(float intensity,float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false,bool goBackToOriginalState= true, Func<bool, IActive> setActiveDelegate = null) 
            : base(length, itemAffectableByEffectRef, startDelay, isLooping,goBackToOriginalState,setActiveDelegate)
        {
            this.intensity = intensity;
        }

        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.posOffset = originalItemState.posOffset;
            base.OnLoop(o, e);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            itemAffectedByEffectRef.posOffset = new Vector2(ReferenceHolder.random.Next(-100,100)/10,ReferenceHolder.random.Next(-100,100)/10)*intensity;
        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Shake(this.intensity, this.length, this.itemAffectedByEffectRef, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }
    }
    public class Scale:IEffect
    {
        private float maxScale;
        private float increment;
        private bool reachedPeak = false;
        public Scale(float maxScale, float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null)
            :base(length,itemAffectableByEffectRef,startDelay,isLooping,goBackToOriginalState,setActiveDelegate)
        {
            this.maxScale = maxScale;
            increment = (maxScale-base.itemAffectedByEffectRef.scale) / (base.length / 2);
        }

        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.scale = originalItemState.scale;
            reachedPeak = false ;
        }
        internal override void OnDestroy(object o, EventArgs e)
        {
            itemAffectedByEffectRef.scale = originalItemState.scale;
            base.OnDestroy(o, e);
        }

        public override void Update(GameTime gameTime)
        {
            if (!reachedPeak)
            {
                itemAffectedByEffectRef.scale += increment * (float)gameTime.ElapsedGameTime.TotalSeconds;
                
                if(itemAffectedByEffectRef.scale >= maxScale) { reachedPeak = true; }
            }
            else
            {
                itemAffectedByEffectRef.scale-= increment * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            base.Update(gameTime);
        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Scale(this.maxScale,this.length, affectableByEffects, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }
    }
    public class ScaleUp : IEffect
    {
        private float maxScale;
        private float increment;
        public ScaleUp(float maxScale, float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null)
            : base(length, itemAffectableByEffectRef, startDelay, isLooping, goBackToOriginalState, setActiveDelegate)
        {
            this.maxScale = maxScale;
            increment = (maxScale - base.itemAffectedByEffectRef.scale) / (base.length);
        }

        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.scale = originalItemState.scale;
        }
        internal override void OnDestroy(object o, EventArgs e)
        {
            itemAffectedByEffectRef.scale = originalItemState.scale;
            base.OnDestroy(o, e);
        }

        public override void Update(GameTime gameTime)
        {
            itemAffectedByEffectRef.scale += increment * (float)gameTime.ElapsedGameTime.TotalSeconds;
            base.Update(gameTime);
        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Scale(this.maxScale, this.length, affectableByEffects, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }
    }
    public class Timer : IEffect
    {
        public Timer(float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null) 
            : base(length, itemAffectableByEffectRef, startDelay, isLooping, goBackToOriginalState, setActiveDelegate)
        {
        }
        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Timer( this.length, affectableByEffects, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }

    }
    public class Move : IEffect
    {
        private Vector2 direction;
        private float speed;
        private bool randomDirection;
        public Move(Vector2 direction,float length, AffectableByEffects itemAffectableByEffectRef,float speed =1f, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null,bool randomDirection = false) 
            : base(length, itemAffectableByEffectRef, startDelay, isLooping, goBackToOriginalState, setActiveDelegate)
        {
            this.direction = direction;
            this.speed = speed;
            this.randomDirection = randomDirection;
            if(this.randomDirection ) {this.direction = GenerateRandomDirection(); }
        }
        private Vector2 GenerateRandomDirection() => Vector2.Normalize(new Vector2(ReferenceHolder.random.Next(-1, 2) * (float)ReferenceHolder.random.NextDouble(), ReferenceHolder.random.Next(-1, 2)*(float)ReferenceHolder.random.NextDouble()));
        internal override void OnDestroy(object o, EventArgs e)
        {
           // itemAffectedByEffectRef.position
            base.OnDestroy(o, e);
        }
        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.position = originalItemState.position;
            direction = GenerateRandomDirection();
            base.OnLoop(o, e);
        }
        public override void Update(GameTime gameTime)
        {
            itemAffectedByEffectRef.position += direction * (float)gameTime.ElapsedGameTime.TotalSeconds*speed;
            base.Update(gameTime);
        }

        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Move(this.direction, this.length, affectableByEffects, speed,this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate,randomDirection);
        }
    }
    /*public class BlendColors : IEffect
    {
        private Color startingColor;
        private Color endColor;
        private float speed;
        public BlendColors(Color startingColor,Color endColor, float length, AffectableByEffects itemAffectableByEffectRef, float speed = 1f, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null)
            : base(length, itemAffectableByEffectRef, startDelay, isLooping, goBackToOriginalState, setActiveDelegate)
        {
            this.startingColor = startingColor;
            this.endColor = endColor;
            this.speed = speed;
        }
        internal override void OnDestroy(object o, EventArgs e)
        {
            // itemAffectedByEffectRef.position
            base.OnDestroy(o, e);
        }
        internal override void OnLoop(object o, EventArgs e)
        {
            base.OnLoop(o, e);
        }
        public override void Update(GameTime gameTime)
        {
            itemAffectedByEffectRef.position += direction * (float)gameTime.ElapsedGameTime.TotalSeconds * speed;
            base.Update(gameTime);
        }

        public override IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects)
        {
            return new Move(this.direction, this.length, affectableByEffects, speed, this.startDelay, this.isLooping, this.goBackToOriginalState, this.setActiveDelegate);
        }
    }*/
}
