using Core;
using Core.Audio;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.InventoryManagement;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.Scenes;
using Fishing.Scripts.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Restaurant.Customers
{
    public struct EmotionSpriteContainer
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public Emotion emotionType { get; private set; }
        [JsonRequired]
        private Rectangle bounds;

        private Sprite sprite;

        private string path="Art/UI/bodyParts";

        [JsonConstructor]
        public EmotionSpriteContainer(Emotion emotionType,Rectangle bounds)
        {
            this.bounds = bounds;
            this.emotionType = emotionType;
            sprite = new Sprite(Vector2.Zero, this.bounds, path);
        }
        public Sprite GetSprite() => new Sprite(sprite);
    }
    public enum Emotion
    {
        Normal,
        Content,
        Annoyed,
        Angry,
        None
    }
    public class CustomerReportEventArgs : EventArgs
    {
        public float satisfaction;
        public int foodOrderedID;
    }
    internal class Customer : IComponent
    {
        public float waitTime { get; set; }
        private MenuItem foodWanted { get; set; }

        private CustomerPersonality personality;
        private Emotion currentEmotion = Emotion.None;

        public EventHandler<CustomerReportEventArgs> OnCustomerLeaveEvent { get; set; }

        private bool hasReceivedFood  = false;
        private bool isHoveringOverCharacter = false;
        private bool orderedFromDisplayCounter = false;
        private Sprite thoughtBubble;
        private Sprite thoughtBubbleFoodIcon;
        private Button hitBox;
        private ProgressBar progressBar;
        private Canvas canvas;

        private float satisfactionMultiplier = 1f;

        private Vector2 spawnPosition;

        #region Appearance
        private Sprite head;
        private Sprite torso;
        private Sprite hair;
        private Sprite expression;
        #endregion Appearance

        public Customer(Vector2 customerSpawnPosition,CustomerPersonality personality,RestaurantMenu menuToChooseFrom,DisplayCounterScreen displayCounterToChooseFrom,Canvas canvas)
        {
            this.spawnPosition = customerSpawnPosition;
            foodWanted = new MenuItem();
            AudioManager.PlayCue("bell");

            thoughtBubble = new Sprite(customerSpawnPosition+new Vector2(30,-40), new Rectangle(0, 54, 20, 25), "Art/UI/UI", layer: Layer.EntityOverlay).SetTransparency(0);
            this.personality = personality;

            SetupCustomerAppearance(customerSpawnPosition);
            AddFadeEffect();


            hitBox = new Button(Helper.GetRectFromVector2(new Vector2(torso.getPosition().X, head.getPosition().Y-50), new Vector2(torso.size.X, torso.getPosition().Y + torso.size.Y - head.getPosition().Y)), Color.Transparent, Color.Transparent, Layer.EntityOverlay,onClickSound:"click", isActive: true);
            waitTime = this.personality.maxWaitTimeBeforeLeave;


            LoadContent(Game1.contentManager);
            progressBar = new ProgressBar(customerSpawnPosition + new Vector2(0, -30), new Vector2(20, 6), new Color(185,137,102), new Color(110,59,52), new Color(116,156,86), true, layer: Layer.EntityOverlay)
                .SetMaxAndMinValues(0, waitTime)
                .SetColorGradient(new ColorPerPercentage(new Color(116, 156, 86),1),new ColorPerPercentage(new Color(209, 140, 83),.5f),new ColorPerPercentage(new Color(162,75,58),.2f))
                ;

            this.canvas = canvas;
            this.canvas.AddUIELement(progressBar);
            this.canvas.AddClickableElement(hitBox);

            OnCustomerLeaveEvent += OnLeave;
            hitBox.onButtonClickAction += OnCustomerClick;

            Order(menuToChooseFrom, displayCounterToChooseFrom);
        }
        
        private Sprite GetRandomBodyPartSprite(Part bodyPart)
        {
            var bodyPartsFound = Game1.bodyParts.FindAll(p => p.bodyPart == bodyPart&& personality.clothing.Contains( p.name)).ToArray();
            BodyPart bodyPartFound = bodyPartsFound[ReferenceHolder.random.Next(0, bodyPartsFound.Length)];
            return new Sprite(bodyPartFound.GetSprite()).SetColor(bodyPartFound.GetColor());
        }
        private void AddFadeEffect(bool fadeIn = true)
        {
            if(fadeIn)
            {
                torso.transparency = 0f;
                head.transparency = 0f;
                hair.transparency = 0f;
                if (expression != null) { expression.transparency = 0f; }
                torso.setPosition(torso.position + spawnPosition);
                head.setPosition(head.position + spawnPosition + new Vector2(torso.size.X / 5, -head.size.Y + 1));
                hair.setPosition(hair.position + head.getPosition());
                expression?.setPosition(head.position + new Vector2(0, 50));

                torso.setPosition(torso.position + new Vector2(0, 50));
                head.setPosition(head.position + new Vector2(0, 50));
                hair.setPosition(hair.position + new Vector2(0, 50));

                torso.AddEffect(new Move(new Vector2(0, -1), .4f, torso, 112f, goBackToOriginalState: false)).AddEffect(new FadeIn(.2f,torso,goBackToOriginalState:false));
                head.AddEffect(new Move(new Vector2(0, -1), .4f, head, 112, goBackToOriginalState: false)).AddEffect(new FadeIn(.2f,head,goBackToOriginalState:false));
                hair.AddEffect(new Move(new Vector2(0, -1), .4f, hair, 112f, goBackToOriginalState: false)).AddEffect(new FadeIn(.2f, hair, goBackToOriginalState: false));
                expression?.AddEffect(new Move(new Vector2(0, -1), .4f, expression, 112f, goBackToOriginalState: false)).AddEffect(new FadeIn(.2f, expression, goBackToOriginalState: false));

            }
            else
            {
                torso.AddEffect(new Move(new Vector2(0, 1), .4f, torso, 112f, goBackToOriginalState: false)).AddEffect(new Fade(.4f, torso, goBackToOriginalState: false));
                head.AddEffect(new Move(new Vector2(0, 1), .4f, head, 112, goBackToOriginalState: false)).AddEffect(new Fade(.4f, head, goBackToOriginalState: false));
                hair.AddEffect(new Move(new Vector2(0, 1), .4f, hair, 112f, goBackToOriginalState: false)).AddEffect(new Fade(.4f, hair, goBackToOriginalState: false));
            }
        }
        private void SetupCustomerAppearance(Vector2 spawnPositon)
        {
            torso = GetRandomBodyPartSprite(Part.Torso).SetLayer(Layer.Backdrop - .000021f);
            hair = GetRandomBodyPartSprite(Part.Hair).SetLayer(Layer.Backdrop - .0000212f);
            head = GetRandomBodyPartSprite(Part.Head).SetLayer(Layer.Backdrop - .000021f);
        }
        private void SetEmotion(Emotion emotion)
        {
            currentEmotion = emotion;
            expression = Game1.faceExpressions.First(p => p.emotionType == emotion).GetSprite().setPosition(head.position).SetLayer(Layer.Backdrop - .0000214f);
            expression.LoadContent(Game1.contentManager);
        }
        private void Order(RestaurantMenu menuToChooseFrom,DisplayCounterScreen displayCounterToChooseFrom)
        {
            if (personality.foodPreferences.Length>0&&!displayCounterToChooseFrom.IsEmpty())
            {
                foreach (var item in personality.foodPreferences)
                {
                    if (displayCounterToChooseFrom.CounterContainsItemWithID(item)&&menuToChooseFrom.GetMenuItem(item).price<=(Game1.GetItem(item) as ISellable).price)
                    {
                        foodWanted = new MenuItem(item);
                        orderedFromDisplayCounter = true;
                        break;
                    }
                }

            }
            if (!orderedFromDisplayCounter)
            {
                if (personality.foodPreferences.Length > 0)
                {

                    foreach (var item in personality.foodPreferences)
                    {
                        if (menuToChooseFrom.HasMenuItem(item))
                        {
                            foodWanted = menuToChooseFrom.GetMenuItem(item);
                            break;
                        }
                    }
                    if (foodWanted.ID == -1)
                    {

                        foodWanted = menuToChooseFrom.GetRandomMenuItem();
                        satisfactionMultiplier = .85f;
                    }
                }
                else
                {
                    foodWanted = menuToChooseFrom.GetRandomMenuItem();
                    satisfactionMultiplier = .85f;
                }
            }

            if(!orderedFromDisplayCounter&&menuToChooseFrom.GetMenuItem(foodWanted.ID).price > ((ISellable)Game1.GetItem(foodWanted.ID)).price * Game1.player.restaurantManager.customerManager.maxPriceTolerance)
            {
                satisfactionMultiplier = .2f;
                waitTime /= 2;
            }
            thoughtBubbleFoodIcon = new Sprite(Game1.GetItem(foodWanted.ID).sprite).setPosition(thoughtBubble.position + new Vector2(2)).SetTransparency(0);
            thoughtBubbleFoodIcon.SetScale(Helper.FitSizeIntoBounds(thoughtBubbleFoodIcon.size, new Vector2(16)).X);
            thoughtBubbleFoodIcon.LoadContent(Game1.contentManager);
            
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            torso.Draw(spriteBatch);
            head.Draw(spriteBatch);
            hair.Draw(spriteBatch);
            expression.Draw(spriteBatch);
            if (isHoveringOverCharacter||thoughtBubble.HasEffectsPlaying())
            {
                thoughtBubble.Draw(spriteBatch);
                thoughtBubbleFoodIcon.Draw(spriteBatch);
            }
        }

        public void LoadContent(ContentManager contentManager)
        {
            thoughtBubble.LoadContent(contentManager);
            hair.LoadContent(contentManager);
            torso.LoadContent(contentManager);
            head.LoadContent(contentManager);
            expression?.LoadContent(contentManager);
        }
        private void OnCustomerClick()
        {
            if (orderedFromDisplayCounter) { ReceiveOrderedFood(); }
            else if (Game1.player.inventory.GetItemAmount(foodWanted.ID) >= 1) { ReceiveOrderedFood(); }
            else { }
        }
        private void OnHoverOver()
        {
            if (thoughtBubble.transparency <=.4999999999999999f)
            {
                thoughtBubble.AddEffect(new FadeIn(.1f, thoughtBubble));
                thoughtBubbleFoodIcon.AddEffect(new FadeIn(.1f, thoughtBubbleFoodIcon));
            }
            else
            {
                thoughtBubble.AddEffect(new Fade(.1f, thoughtBubble));
                thoughtBubbleFoodIcon.AddEffect(new Fade(.1f, thoughtBubbleFoodIcon));
            }
        }
        private void ReceiveOrderedFood()
        {
            if (!orderedFromDisplayCounter)
            {
                Game1.player.inventory.AddItem(foodWanted.ID, -1);
            }
            else
            {
                try
                {
                    ((RestaurantScene)Game1.stateManager.GetGameState("restaurantScene")).displayCounterScreen.RemoveItemWithID(foodWanted.ID);
                }
                catch
                {
                    return;
                }
            }
            hasReceivedFood = true;
            Pay();
            OnCustomerLeaveEvent?.Invoke(this, new CustomerReportEventArgs() { satisfaction = CalculateSatisfaction(),foodOrderedID = foodWanted.ID});


        }
        private float CalculateSatisfaction() => (waitTime / personality.maxWaitTimeBeforeLeave)*satisfactionMultiplier;
        private void OnLeave(object o,CustomerReportEventArgs e)
        {
            AddFadeEffect(false);
            RemoveCustomerUI();
        }
        public void RemoveCustomerUI()
        {
            canvas.RemoveElement(progressBar);
            canvas.RemoveElement(hitBox);
        }
        private void Pay()
        {
            Game1.player.GiveMoney(foodWanted.price);
            Game1.player.restaurantManager.GiveTip(ReferenceHolder.random.Next(personality.minTipAmount, personality.maxTipAmount-(int)(personality.minTipAmount*(1-CalculateSatisfaction()))));
            AudioManager.PlayCue("purchase");
        }
        public void Update(GameTime gameTime)
        {
            thoughtBubble.Update(gameTime);
            torso.Update(gameTime);
            head.Update(gameTime);
            hair.Update(gameTime);
            expression?.Update(gameTime);
            try
            {
                thoughtBubbleFoodIcon.Update(gameTime);
            }catch(Exception)
            {

            }
            waitTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            progressBar.SetValue(waitTime);
            if(waitTime < 0&&!hasReceivedFood)
            {
                OnCustomerLeaveEvent?.Invoke(this,new CustomerReportEventArgs() { satisfaction = 0,foodOrderedID = foodWanted.ID});
            }
            if(waitTime <= progressBar.maxValue / 4f)
            {
                    SetEmotion(Emotion.Annoyed);
            }
            else if(waitTime <= progressBar.maxValue / 2f)
            {
                    SetEmotion(Emotion.Normal);
            }else if(waitTime <= progressBar.maxValue)
            {
                    SetEmotion(Emotion.Content);
            }

            if (Game1.stateManager.currentScene.GetType() != typeof(RestaurantScene)) { return; }
            if (InputManager.GetMouseRect().Intersects(hitBox.buttonSpriteSimple.GetCollision()))
            {
                if (!isHoveringOverCharacter)
                {
                    System.Diagnostics.Debug.WriteLine("clicked onto");
                    OnHoverOver();
                }
                isHoveringOverCharacter = true;
            }else
            {
                if (isHoveringOverCharacter)
                {
                    System.Diagnostics.Debug.WriteLine("clicked off");
                    OnHoverOver();
                }
                isHoveringOverCharacter = false;
            }

            
        }
    }
}
