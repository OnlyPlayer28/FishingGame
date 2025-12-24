using Core;
using Core.Components;
using Core.Debug;
using Core.Effects;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.Upgrades
{
    public class UpgradeEventArgs : EventArgs
    {
        public Upgrade upgrade;
    }
    public class UpgradeContainer : IMenu
    {
        private Text upgradeName;
        private Text upgradeDescription;
        private Text upgradeCost;
        private Text upgradeProgression;

        private Image icon;
        private Image backdrop;
        private Image dropdownBackdrop;

        private Button moreInfoDropdown;
        private Button upgradeButton;
        private Button clickAreaButton;

        public Upgrade upgradeInfo { get; private set; }
        public EventHandler OnUpgradeEvent;

        private IActive[] dropdownUI;
        private int currentLevel = 0;
        public EventHandler OnDropdownOpenedEvent;
        public EventHandler OnUpgradeInitiatedEvent { get; set; }
        public UpgradeContainer(Vector2 position, Vector2 size, float layer, Canvas canvas, Upgrade upgradeType,string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            upgradeInfo = upgradeType;
            icon = new Image(new Sprite(this.position+new Vector2(2,1), upgradeInfo.iconBounds, upgradeInfo.iconPath, layer: layer-.0001f),isActive:false);
            backdrop = new Image(new Rect(this.position + new Vector2(13, 1), new Vector2(this.size.X-15,10), Helper.HexToRgb("#542424"), true, layer).SetFillColor(Helper.HexToRgb("#6e3b34")),isActive:false);
            dropdownBackdrop = new Image(new Rect(this.position + new Vector2(2, 11), new Vector2(this.size.X-4 , 22), Helper.HexToRgb("#542424"), true, layer-.0002f).SetFillColor(Helper.HexToRgb("#6e3b34")), isActive: false);
            upgradeName = new Text(this.position + new Vector2(14, 1), Game1.GetLocalizedText(upgradeInfo.upgradeName), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            moreInfoDropdown = new Button(new Sprite(this.position + new Vector2(size.X-7, 5), new Rectangle(56, 29, 5, 4), "Art/UI/UI", layer: layer - .0001f), false, "click").SetButtonName("dropdown").SetOrigin(Origin.Center);
            upgradeDescription = new Text(this.position + new Vector2(2, 11), Game1.GetLocalizedText(upgradeInfo.description), Color.Wheat, Game1.Font_Big, layer: layer - .0002f);
            upgradeCost = new Text(this.position + new Vector2(70,23), upgradeInfo.costPerLevels[0].ToString()+"g", Color.White, Game1.Font_Big, layer: layer - .0002f);
            upgradeButton = new Button(new Sprite(this.position+new Vector2(90,20), new Rectangle(0, 79, 9, 11), "Art/UI/UI", layer:layer-.0003f,name:"upgradeButton"),false)
                .SetButtonIcon(new Sprite(Vector2.Zero,new Rectangle(41,30,5,7),"Art/UI/UI"),Game1.contentManager,new Vector2(2));
            upgradeProgression = new Text(this.position + new Vector2(3, 23), "level 0/" + upgradeInfo.costPerLevels.Length, Color.Wheat, Game1.Font_Big, layer: layer - .0002f);
            clickAreaButton = new Button(backdrop.position, backdrop.size, layer - .0001f,"clickArea",false);

            moreInfoDropdown.OnButtonClickEvent += OnButtonClick;
            upgradeButton.OnButtonClickEvent += OnButtonClick;
            clickAreaButton.OnButtonClickEvent += OnButtonClick;

            dropdownUI = new IActive[] { dropdownBackdrop ,upgradeDescription,upgradeCost,upgradeButton,upgradeProgression};

            canvas.AddUIELement(icon);
            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(upgradeName);
            canvas.AddUIELement(dropdownBackdrop);
            canvas.AddClickableElement(moreInfoDropdown);
            canvas.AddTextElement(upgradeDescription);
            canvas.AddTextElement(upgradeCost);
            canvas.AddClickableElement(upgradeButton);
            canvas.AddTextElement(upgradeProgression);
            canvas.AddClickableElement(clickAreaButton);

            Game1.player.OnMoneyGivenToPlayerEvent += SetCostTextColor;
            InputManager.OnMouseClickEvent += OnMouseButtonClick;
        }
        private void OnMouseButtonClick(Object o,MouseInputEventArgs e)
        {
            if (!isActive) { return; }
            //TODO: implement the same thing but with a button that has no highlight color, so that the layering works as intended.
            //what???

        }

        private void OnButtonClick(Object o,ButtonEventArgs e)
        {
            if(e.buttonRef.name == "dropdown"|| e.buttonRef.name == "clickArea")
            {
                SetDropdownStateActive();
                if (dropdownUI.First().isActive) { OnDropdownOpenedEvent?.Invoke(this, EventArgs.Empty); }
            }else if(e.buttonRef.name == "upgradeButton")
            {
                /*OnUpgradeInitiatedEvent?.Invoke(this, EventArgs.Empty);*/
                TryToUpgrade();
            }
        }
        private void TryToUpgrade()
        {
            UpgradesManager.Upgrade(upgradeInfo.GetType(),out bool wasUpgardeSuccessful);
            if(wasUpgardeSuccessful )
            {
                SetCurrentLevel(currentLevel + 1);
            }
            else
            {
                SetCostTextColor(this, EventArgs.Empty);
            }
        }
        public void TurnOffDropdownArea()
        {
            foreach (var item in dropdownUI)
            {
                item.SetActive(false);
            }
            moreInfoDropdown.buttonSprite.rotation = MathHelper.ToRadians(dropdownBackdrop.isActive ? 180 : 0);
        }
        private void SetDropdownStateActive()
        {
            foreach (var item in dropdownUI)
            {
                item.SetActive(!item.isActive);
            }

            moreInfoDropdown.buttonSprite.rotation = MathHelper.ToRadians(dropdownBackdrop.isActive ? 180 : 0);
        }
        private void SetCostTextColor(Object o,EventArgs e)
        {
            if(currentLevel == upgradeInfo.costPerLevels.Length)
            {
                upgradeCost.color = ReferenceHolder.Gold;
            }
            else
            {
                if (HasEnoughMoneyForUpgrade())
                    upgradeCost.color = Color.White;
                else
                    upgradeCost.color = new Color(165, 48, 48);
            }
        }
        private bool HasEnoughMoneyForUpgrade() => Game1.player.money >= upgradeInfo.costPerLevels[currentLevel<upgradeInfo.costPerLevels.Length?currentLevel:0];
        public void SetCurrentLevel(int level)
        {
            if(currentLevel == level) { return; }
            currentLevel = level;
            upgradeProgression.text = Game1.GetLocalizedText("UpgradeProgression", currentLevel.ToString(), upgradeInfo.costPerLevels.Length.ToString());
            if (currentLevel < upgradeInfo.costPerLevels.Length )
            {
                upgradeCost.text = upgradeInfo.costPerLevels[currentLevel].ToString() + "g";
            }
            else
            {
                upgradeButton.layer = layer;
                upgradeButton.buttonSprite.layer = layer;
                upgradeButton.buttonIcon.layer = layer;
                upgradeCost.setPosition(upgradeCost.GetWorldPosition() - new Vector2(20, 0));
                upgradeCost.text = Game1.GetLocalizedText("MaxUpgradeLevelReached");
                upgradeCost.color = ReferenceHolder.Gold;
            }
        }

        public override void LoadContent(ContentManager contentManager)
        {
            SetCostTextColor(this, EventArgs.Empty);
            icon.LoadContent(contentManager);
            backdrop.LoadContent(contentManager);
            upgradeButton.LoadContent(contentManager);
            base.LoadContent(contentManager);
        }
        public override IActive SetActive(bool active)
        {
            SetCurrentLevel(UpgradesManager.upgradesContainer[upgradeInfo]);
            upgradeName.SetActive(active);
            upgradeDescription.SetActive(active);
            /*upgradeCost.SetActive(active);*/
            clickAreaButton.SetActive(active);
            icon.SetActive(active);
            backdrop.SetActive(active);
            moreInfoDropdown.SetActive(active);
            dropdownBackdrop.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            upgradeDescription.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            upgradeCost.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            upgradeButton.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            upgradeProgression.SetActive(!active ? active : moreInfoDropdown.buttonSprite.rotation == 180 ? true : false);
            return base.SetActive(active);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
