using Core;
using Core.Components;
using Core.UI;
using Core.UI.Elements;
using Fishing.Core;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    internal class SettingsMenu : IMenu
    {
        private Toggle enableSFXToggle;
        private Toggle enableMusicToggle;
        private Text audioSettingsText;
        private Text audioTitle;

        private Text localizationTitle;
        private Text localizationSettingsText;
        private ArrowButtons languageSelectArrows;
        private Text currentLanguage;

        public SettingsMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            enableSFXToggle = new Toggle(position+new Vector2(size.X-8,8), new Vector2(5, 5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false);
            enableMusicToggle = new Toggle(position + new Vector2(size.X-8, 15), new Vector2(5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false);
            audioSettingsText = new Text(position, Game1.GetLocalizedText("AudioSettingsDescription"),Color.Wheat,Game1.Font_24,layer:layer-.0001f);
            audioTitle= new Text(position + new Vector2((int)(size.X/2-7),0), Game1.GetLocalizedText("AudioSettingsTitle"), Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            localizationTitle = new Text(position + new Vector2((int)(size.X / 2 - 15), 40), Game1.GetLocalizedText("LocalizationSettingsTitle"), Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            localizationSettingsText = new Text(position + new Vector2(0, 40), Game1.GetLocalizedText("LocalizationSettingsText"), Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            languageSelectArrows = new ArrowButtons(position + new Vector2(40, 49), 30, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "languageSelect", ReferenceHolder.DarkBrown);
            currentLanguage = new Text(languageSelectArrows.position+new Vector2(5,-2), "hihi", Color.Wheat, Game1.Font_24, layer: layer - .0001f);
            languageSelectArrows.SetMinAndMaxValues(0, Game1.allAvailableLanguages.Count-1).SetloopingValue(true);
            languageSelectArrows.SetActive(false);
            OnArrowsClick(this,new ArrowButtonsEventArgs { name=languageSelectArrows.name,value = 0 });

            canvas.AddTextElement(audioTitle);
            canvas.AddTextElement(audioSettingsText);
            canvas.AddUIELement(enableSFXToggle);
            canvas.AddUIELement(enableMusicToggle);
            canvas.AddTextElement(localizationTitle);
            canvas.AddTextElement(localizationSettingsText);
            canvas.AddUIELement(languageSelectArrows);
            canvas.AddTextElement(currentLanguage);

            languageSelectArrows.OnValueChangedEvent += OnArrowsClick;
        }
        
        public override IActive SetActive(bool active)
        {
            enableSFXToggle.SetActive(active);
            enableMusicToggle.SetActive(active);
            audioTitle.SetActive(active);
            audioSettingsText.SetActive(active);
            localizationTitle.SetActive(active);
            localizationSettingsText.SetActive(active);
            languageSelectArrows.SetActive(active);
            currentLanguage.SetActive(active);
            return base.SetActive(active);
        }
        private void OnArrowsClick(Object o,ArrowButtonsEventArgs e)
        {
            if (e.name == "languageSelect")
            {
                currentLanguage.text = Game1.allAvailableLanguages[(int)e.value].Trim();
            }
        }
    }
}
