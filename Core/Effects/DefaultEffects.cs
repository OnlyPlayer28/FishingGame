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
            fadeIncrement = 1/length;
            originalTransparency = base.itemAffectedByEffectRef.transparency;
        }
        internal override void OnLoop(object o, EventArgs e)
        {
            itemAffectedByEffectRef.transparency = originalTransparency;
        }
        public override void Update(GameTime gameTime)
        {
            if (base.delayTimer == null)
            {
                itemAffectedByEffectRef.transparency -= fadeIncrement * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            base.Update(gameTime);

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
            if (base.delayTimer == null)
            {
                itemAffectedByEffectRef.transparency += fadeIncrement * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            base.Update(gameTime);

        }
    }
    public class Shake : IEffect
    {
        private Random random = new Random();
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

            itemAffectedByEffectRef.posOffset = new Vector2(random.Next(-100,100)/10,random.Next(-100,100)/10)*intensity;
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
    }
    public class Timer : IEffect
    {
        public Timer(float length, AffectableByEffects itemAffectableByEffectRef, float startDelay = 0, bool isLooping = false, bool goBackToOriginalState = true, Func<bool, IActive> setActiveDelegate = null) 
            : base(length, itemAffectableByEffectRef, startDelay, isLooping, goBackToOriginalState, setActiveDelegate)
        {
        }

    }
}
