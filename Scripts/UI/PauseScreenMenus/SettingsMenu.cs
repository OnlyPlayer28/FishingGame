using Core;
using Core.Audio;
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
        private Toggle enableTutorialToggle;
        private Text audioSettingsText;
        private Text audioTitle;
        private ProgressBar musicVolume;
        private ProgressBar SFXVolume;
        private ArrowButtons musicVolumeArrows;
        private ArrowButtons SFXVolumeArrows;

        private Text localizationTitle;
        private Text localizationSettingsText;
        private Text localizationWarningText;
        private ArrowButtons languageSelectArrows;
        private Text currentLanguage;
        private Text otherSettingsTitle;
        private Text otherSettingsText;
        private void InitializeElements()
        {
            enableSFXToggle = new Toggle(position + new Vector2(size.X - 8, 8), new Vector2(5, 5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false, "sfxToggle");
            enableMusicToggle = new Toggle(position + new Vector2(size.X - 8, 15), new Vector2(5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false, "musicToggle");
            enableTutorialToggle = new Toggle(position + new Vector2(size.X - 8, 69), new Vector2(5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false, "tutorialToggle");

            audioSettingsText = new Text(position, Game1.GetLocalizedText("AudioSettingsDescription"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            //
            audioTitle = new Text(position + new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength("AudioSettingsTitle"), this.size.X),0), Game1.GetLocalizedText("AudioSettingsTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            localizationTitle = new Text(position + new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength("LocalizationSettingsTitle"), this.size.X), 40), Game1.GetLocalizedText("LocalizationSettingsTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            localizationSettingsText = new Text(position + new Vector2(0, 40), Game1.GetLocalizedText("LocalizationSettingsText"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            languageSelectArrows = new ArrowButtons(position + new Vector2(40, 49), 30, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "languageSelect", ReferenceHolder.DarkBrown);
            localizationWarningText = new Text(new Vector2(this.position.X,languageSelectArrows.position.Y+4), Game1.GetLocalizedText("LanguageChangedWarning"), ReferenceHolder.Gold, Game1.Font_Small, layer: localizationSettingsText.layer);
            currentLanguage = new Text(languageSelectArrows.position + new Vector2(5, -2), "hihi", Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            languageSelectArrows.SetMinAndMaxValues(0, Game1.allAvailableLanguages.Count - 1).SetloopingValue(true);
            musicVolumeArrows = new ArrowButtons(this.position + new Vector2(this.size.X-25, 30), 17, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "musicVolume", ReferenceHolder.DarkBrown, valueIncrement: 1);
            SFXVolumeArrows = new ArrowButtons(this.position + new Vector2(this.size.X - 25, 22), 17, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "SFXVolume", ReferenceHolder.DarkBrown, valueIncrement: 1);
            musicVolumeArrows.SetMinAndMaxValues(0, 10).SetloopingValue(false);
            SFXVolumeArrows.SetMinAndMaxValues(0, 10).SetloopingValue(false);
            SFXVolume = new ProgressBar( new Vector2(SFXVolumeArrows.position.X+4, SFXVolumeArrows.position.Y+1), new Vector2(15, 4), ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, false, layer: layer - .0001f);
            musicVolume = new ProgressBar( new Vector2(musicVolumeArrows.position.X+4, musicVolumeArrows.position.Y+1), new Vector2(15, 4), ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, false, layer: layer - .0001f);
            musicVolume.SetMaxAndMinValues(0, 10);
            SFXVolume.SetMaxAndMinValues(0, 10);
            otherSettingsTitle = new Text(this.position+new Vector2(Helper.GetCenteredPosAlongXAxis(Game1.GetLocalizedTextLength("OtherSettingsTitle"),this.size.X),60), Game1.GetLocalizedText("OtherSettingsTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            otherSettingsText = new Text(new Vector2(this.position.X, otherSettingsTitle.GetWorldPosition().Y), Game1.GetLocalizedText("OtherSettingsText"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);

            OnArrowsClick(this, new ArrowButtonsEventArgs { name = languageSelectArrows.name, value = Game1.allAvailableLanguages.IndexOf(Game1.currentLanguage.language) });
        }
        private void AddElementsToCanvas()
        {
            canvas.AddElement("SettingsMenu", localizationWarningText, audioSettingsText, audioTitle, localizationTitle, localizationSettingsText, currentLanguage,otherSettingsText,otherSettingsTitle);
            canvas.AddElement("SettingsMenu", enableSFXToggle as IUIElement, enableMusicToggle, languageSelectArrows, musicVolume, SFXVolume, musicVolumeArrows, SFXVolumeArrows,enableTutorialToggle);

        }
        private void SetupEvents()
        {
            languageSelectArrows.OnValueChangedEvent += OnArrowsClick;
            musicVolumeArrows.OnValueChangedEvent += OnArrowsClick;
            SFXVolumeArrows.OnValueChangedEvent += OnArrowsClick;
            enableSFXToggle.OnToggleClickedEvent += OnToggleClick;
            enableMusicToggle.OnToggleClickedEvent += OnToggleClick;
            enableTutorialToggle.OnToggleClickedEvent += OnToggleClick;
        }
        public SettingsMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            InitializeElements();
            AddElementsToCanvas();
            SetupEvents();
        }
        public override IActive SetActive(bool active)
        {
            canvas.SetGroupElementsActive("SettingsMenu", active);
            SetLanguageWarningActive();

            enableSFXToggle.SetValue(AudioManager.isSoundEnabled);
            enableMusicToggle.SetValue(AudioManager.isMusicEnabled);
            SFXVolume.SetValue((int)(AudioManager.sfxVolume*10));
            musicVolume.SetValue((int)(AudioManager.musicVolume*10));
            enableTutorialToggle.SetValue(Game1.player.isTutorialEnabled);
            return base.SetActive(active);
        }
        private void SetLanguageWarningActive()
        {
            if(Game1.languageAbrToSave != Game1.currentLanguage.language_abr)
            {
                localizationWarningText.SetActive(isActive ? true : false);
            }
            else
            {
                localizationWarningText.SetActive(false);
            }
        }
        private void OnArrowsClick(Object o,ArrowButtonsEventArgs e)
        { 

            switch (e.name)
            {
                case "languageSelect":
                    currentLanguage.text = Game1.allAvailableLanguages[(int)e.value].Trim();
                    Game1.languageAbrToSave = Game1.allAvailableLanguagesAbr[Game1.allAvailableLanguages.IndexOf(currentLanguage.text)];
                    SetLanguageWarningActive();
                    break;
                case "SFXVolume":
                    SFXVolume.SetValue(e.value);
                    AudioManager.SetSFXVolume(e.value/10);
                    break;
                case "musicVolume":
                    musicVolume.SetValue((int)e.value);
                    AudioManager.SetMusicVolume(e.value/10);
                    break;
                default:
                    break;
            }
        }
        private void OnToggleClick(Object o,ToggleEventArgs e)
        {
            switch (e.name)
            {
                case "sfxToggle":
                    AudioManager.SetSFXEnabled(e.isToggled);
                    break;
                case "musicToggle":
                    AudioManager.SetMusicEnabled(e.isToggled);
                    break;
                case "tutorialToggle":
                    Game1.player.SetTutorialEnabled(e.isToggled);
                    break;
                default:
                    break;
            }
        }
    }
}
