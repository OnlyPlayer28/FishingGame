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
        private Text audioSettingsText;
        private Text audioTitle;
        private ProgressBar musicVolume;
        private ProgressBar SFXVolume;
        private ArrowButtons musicVolumeArrows;
        private ArrowButtons SFXVolumeArrows;

        private Text localizationTitle;
        private Text localizationSettingsText;
        private ArrowButtons languageSelectArrows;
        private Text currentLanguage;
        private void InitializeElements()
        {
            enableSFXToggle = new Toggle(position + new Vector2(size.X - 8, 8), new Vector2(5, 5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false, "sfxToggle");
            enableMusicToggle = new Toggle(position + new Vector2(size.X - 8, 15), new Vector2(5), layer - .0001f, ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, canvas, false, "musicToggle");
            audioSettingsText = new Text(position, Game1.GetLocalizedText("AudioSettingsDescription"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            audioTitle = new Text(position + new Vector2((int)(size.X / 2 - 7), 0), Game1.GetLocalizedText("AudioSettingsTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            SFXVolume = new ProgressBar(audioSettingsText.GetWorldPosition() + new Vector2(80, 23), new Vector2(15, 4), ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, false, layer: layer - .0001f);
            musicVolume = new ProgressBar(audioSettingsText.GetWorldPosition() + new Vector2(80, 30), new Vector2(15, 4), ReferenceHolder.Brown, ReferenceHolder.DarkBrown, ReferenceHolder.Gold, false, layer: layer - .0001f);
            localizationTitle = new Text(position + new Vector2((int)(size.X / 2 - 15), 40), Game1.GetLocalizedText("LocalizationSettingsTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            localizationSettingsText = new Text(position + new Vector2(0, 40), Game1.GetLocalizedText("LocalizationSettingsText"), Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            languageSelectArrows = new ArrowButtons(position + new Vector2(40, 49), 30, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "languageSelect", ReferenceHolder.DarkBrown);
            currentLanguage = new Text(languageSelectArrows.position + new Vector2(5, -2), "hihi", Color.Wheat, Game1.Font_Big, layer: layer - .0001f);
            languageSelectArrows.SetMinAndMaxValues(0, Game1.allAvailableLanguages.Count - 1).SetloopingValue(true);
            musicVolumeArrows = new ArrowButtons(audioSettingsText.GetWorldPosition() + new Vector2(76, 22), 17, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "SFXVolume", ReferenceHolder.DarkBrown, valueIncrement: 1);
            SFXVolumeArrows = new ArrowButtons(audioSettingsText.GetWorldPosition() + new Vector2(76, 30), 17, new Sprite(Vector2.Zero, new Rectangle(24, 37, 3, 5), "Art/UI/UI", layer: layer - .0001f), false, canvas, "click", "musicVolume", ReferenceHolder.DarkBrown, valueIncrement: 1);
            musicVolumeArrows.SetMinAndMaxValues(0, 10).SetloopingValue(false);
            SFXVolumeArrows.SetMinAndMaxValues(0, 10).SetloopingValue(false);
            musicVolume.SetMaxAndMinValues(0, 10);
            SFXVolume.SetMaxAndMinValues(0, 10);
            OnArrowsClick(this, new ArrowButtonsEventArgs { name = languageSelectArrows.name, value = 0 });
        }
        private void AddElementsToCanvas()
        {
            canvas.AddTextElement(audioTitle);
            canvas.AddTextElement(audioSettingsText);
            canvas.AddUIELement(enableSFXToggle);
            canvas.AddUIELement(enableMusicToggle);
            canvas.AddTextElement(localizationTitle);
            canvas.AddTextElement(localizationSettingsText);
            canvas.AddUIELement(languageSelectArrows);
            canvas.AddTextElement(currentLanguage);
            canvas.AddUIELement(musicVolume);
            canvas.AddUIELement(SFXVolume);
            canvas.AddUIELement(musicVolumeArrows);
            canvas.AddUIELement(SFXVolumeArrows);
        }
        private void SetupEvents()
        {
            languageSelectArrows.OnValueChangedEvent += OnArrowsClick;
            musicVolumeArrows.OnValueChangedEvent += OnArrowsClick;
            SFXVolumeArrows.OnValueChangedEvent += OnArrowsClick;
            enableSFXToggle.OnToggleClickedEvent += OnToggleClick;
            enableMusicToggle.OnToggleClickedEvent += OnToggleClick;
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

            enableSFXToggle.SetActive(active);
            enableMusicToggle.SetActive(active);
            audioTitle.SetActive(active);
            audioSettingsText.SetActive(active);
            localizationTitle.SetActive(active);
            localizationSettingsText.SetActive(active);
            languageSelectArrows.SetActive(active);
            currentLanguage.SetActive(active);
            musicVolume.SetActive(active);
            SFXVolume.SetActive(active);
            SFXVolumeArrows.SetActive(active);
            musicVolumeArrows.SetActive(active);

            enableSFXToggle.SetValue(AudioManager.isSoundEnabled);
            enableMusicToggle.SetValue(AudioManager.isMusicEnabled);
            SFXVolume.SetValue((int)(AudioManager.sfxVolume*10));
            musicVolume.SetValue((int)(AudioManager.musicVolume*10));
            return base.SetActive(active);
        }
        private void OnArrowsClick(Object o,ArrowButtonsEventArgs e)
        { 

            switch (e.name)
            {
                case "languageSelect":
                    currentLanguage.text = Game1.allAvailableLanguages[(int)e.value].Trim();
                    break;
                case "SFXVolume":
                    System.Diagnostics.Debug.WriteLine("progressBar: {0} value to be set: {1}", SFXVolume.GetValue().ToString(), e.value);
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
                    break;
                default:
                    break;
            }
        }
    }
}
