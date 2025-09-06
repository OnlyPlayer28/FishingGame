using Core.Components;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Effects
{
    public abstract class IEffect
    {
        public EventHandler OnDestroyEvent { get; set; }

        internal EventHandler OnLoopEvent { get; set; }

        internal float startDelay = 0f;
        internal float length = 1f;

        internal float timer = 0;
        internal float? delayTimer = 0f;
        internal bool isLooping = false;
#nullable enable
        internal Func< bool, IActive>? setActiveDelegate = null;
#nullable disable
        internal AffectableByEffects itemAffectedByEffectRef {  get; set; }
        internal AffectableByEffects originalItemState { get; private set; }
        internal bool goBackToOriginalState { get;private set; }

        public IEffect(float length,AffectableByEffects itemAffectableByEffectRef = default, float startDelay = 0f,bool isLooping= false,bool goBackToOriginalState=true,Func<bool,IActive> setActiveDelegate = null) 
        {
            this.goBackToOriginalState = goBackToOriginalState;
            this.length = length;
            this.startDelay = startDelay;
            this.isLooping = isLooping;
            this.setActiveDelegate = setActiveDelegate;
            delayTimer = this.startDelay;
            this.itemAffectedByEffectRef = itemAffectableByEffectRef;
            OnDestroyEvent+= this.OnDestroy;
            OnLoopEvent += OnLoop;
            timer = this.length;

            originalItemState =  (AffectableByEffects)this.itemAffectedByEffectRef.Clone();

        }
        public  IEffect SetItemAffectedByEffects(AffectableByEffects itemAffectableByEffectRef)
        {
            this.itemAffectedByEffectRef = itemAffectableByEffectRef;
            originalItemState = (AffectableByEffects)this.itemAffectedByEffectRef.Clone();
            return this;
        }
        internal virtual void OnDestroy(Object o,EventArgs e)
        {
            if (setActiveDelegate != null) { setActiveDelegate?.Invoke(false); }
            if(goBackToOriginalState) { itemAffectedByEffectRef=originalItemState; }
        }

        internal virtual void OnLoop(Object o,EventArgs e)
        {

        }
        public virtual void Update(GameTime gameTime)
        {
            if(delayTimer != null&&delayTimer >= 0) 
            {  
                delayTimer-= (float)gameTime.ElapsedGameTime.TotalSeconds;
                return; 
            }
            else 
            { 
                 delayTimer = null;
            }

            if (timer > 0)
            {
                timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            else
            {
                if (isLooping)
                {
                    OnLoopEvent?.Invoke(this, EventArgs.Empty);
                    timer = length;
                }else
                {

                    OnDestroyEvent?.Invoke(this,EventArgs.Empty);
                }
            }
        }

        public abstract IEffect CloneWithNewBaseObject(AffectableByEffects affectableByEffects);

    }
}
