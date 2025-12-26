using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.SaveSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI.PauseScreenMenus
{
    internal enum SaveSlotState
    {
        Empty,
        Occupied
    }
    internal class ConfirmationWindow : IMenu
    {
        private Action actionToPerformAfterAffirmativeConfirmation;
        private Action actionToPerformAfterNegativeConfirmation;

        private Image backdrop;
        private Text confirmationText;
        private Button confirmationButton;
        private Button cancelButton;

        public ConfirmationWindow(Vector2 position, Vector2 size, float layer, Canvas canvas,string actionToPerform,Action affirmativeAction,Action negativeAction ,string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(position, size, ReferenceHolder.DarkBrown, ReferenceHolder.Brown,layer));
            confirmationText = new Text(position+new Vector2(2,5), Game1.GetLocalizedText("ConfirmationWindowText"), Color.White, Game1.Font_Big,layer:layer-.0001f);


            actionToPerformAfterAffirmativeConfirmation = affirmativeAction;
            actionToPerformAfterNegativeConfirmation = negativeAction;

            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(confirmationText);
        }

        public override IActive SetActive(bool active)
        {
            base.SetActive(active);
            confirmationText.SetActive(active);
            return base.SetActive(active);
        }
        public void DeleteWindow()
        {
            canvas.RemoveElement(backdrop);
            canvas.RemoveElement(confirmationText);
        }
    }
    internal class SaveContainer : IMenu
    {
        public SaveSlotState slotState { get; private set; }
        private Text saveInfoText;
        private Text saveDateText;
        private Button saveGameButton;
        private Button deleteSaveButton;

        private IActive[] emptySlotElements;
        private IActive[] occupiedSlotElements;
        public SaveContainer(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            saveInfoText = new Text(position+new Vector2(1,0), "", Color.White, Game1.Font_Big, layer: layer);
            saveDateText = new Text(position + new Vector2(1, 4), "", Color.Wheat, Game1.Font_Small, layer: layer);
            saveGameButton = new Button(Helper.GetRectFromVector2(position, size), ReferenceHolder.DarkBrown, Color.Transparent,layer,"",false,"");
            saveGameButton.SetButtonText("", Color.White, Game1.Font_Big).ModifyButonTextPosition(new Vector2(32, 0));
            deleteSaveButton = new Button(new Rectangle((int)(position.X + size.X - 7), (int)(position.Y + 2), 5, 5), ReferenceHolder.DarkRed, ReferenceHolder.Red, layer - .0000001f, isActive: false, onClickSound: "reset_craft").SetButtonText("x", Color.White, Game1.Font_Big);
            deleteSaveButton.ModifyButonTextPosition(new Vector2(-.5f, -3));

            canvas.AddTextElement(saveInfoText);
            canvas.AddClickableElement(saveGameButton);
            canvas.AddTextElement(saveDateText);
            canvas.AddClickableElement(deleteSaveButton);

            emptySlotElements = new IActive[]
            {

            };
            occupiedSlotElements = new IActive[]
            {
                saveInfoText as IActive,
                saveDateText as IActive,
                deleteSaveButton as IActive,
            };
            saveGameButton.OnButtonClickEvent += OnButtonCLick;

            SetSlotState(SaveSlotState.Empty);
        }
        private void OnButtonCLick(Object o,ButtonEventArgs e)
        {
            SaveManager.SaveGame("save_" + this.name);
            System.Diagnostics.Debug.WriteLine("saved game");

        }
        private void SetSlotState(SaveSlotState state)
        {
            slotState = state;
            if (isActive)
            {
                SetCurrentStateActive(isActive);
            }
        }
        private void SetCurrentStateActive(bool active)
        {
            if (slotState == SaveSlotState.Empty)
            {
                saveGameButton.buttonText.text = Game1.GetLocalizedText("SaveMenuSelectSaveSlot");
                foreach (var item in emptySlotElements)
                {
                    item.SetActive(active);
                }
                foreach (var item in occupiedSlotElements)
                {
                    item.SetActive(!active);
                }
            }
            else
            {
                saveGameButton.buttonText.text = "";
                foreach (var item in emptySlotElements)
                {
                    item?.SetActive(!active);
                }
                foreach (var item in occupiedSlotElements)
                {
                    item?.SetActive(active);
                }
            }
        }
        public void SetSaveData(string saveFileName,DateTime saveCreationDate)
        {
            saveInfoText.text = saveFileName;
            saveDateText.text = saveCreationDate.ToString();
            SetSlotState(SaveSlotState.Occupied);
            if (isActive)
            {
                SetCurrentStateActive(true);
            }
        }
        public override IActive SetActive(bool active)
        {
            if (active)
            {
                SetCurrentStateActive(true);
            }
            else
            {
                foreach (var item in occupiedSlotElements)
                {
                    item?.SetActive(false);
                }
                foreach (var item in emptySlotElements) 
                {
                    item?.SetActive(false);
                }
            }
            saveGameButton.SetActive(active);
            return base.SetActive(active);
        }
    }
    internal class SaveMenu : IMenu
    {
        private SaveContainer[] saveSlots;
        private const int numberOfSaveSlots = 6;
        private int spacing = 1;
        private int slotHeight = 12;
        private Vector2 saveSlotsStartPosition = new Vector2(5,9);

        private Text savesText;
        public SaveMenu(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            saveSlots = new SaveContainer[numberOfSaveSlots];

            for (int i = 0; i < saveSlots.Length; i++)
            {
                saveSlots[i] = new SaveContainer(position + saveSlotsStartPosition + new Vector2(0, (spacing + slotHeight) * i), new Vector2(100, slotHeight), this.layer - .0001f, canvas, (i + 1).ToString());
            }

            savesText = new Text(position + new Vector2(45, 0), Game1.GetLocalizedText("SaveMenuSaves"), Color.Wheat, Game1.Font_Big, layer: layer - 0.0001f);

            LoadSaveFileSummaries();
            canvas.AddTextElement(savesText);
            SaveManager.OnSaveFileCreatedEvent += OnSaveFileCreated;
        }
        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
        }
        private void OnSaveFileCreated(Object o,EventArgs e)
        {
            LoadSaveFileSummaries();
        }
        private void LoadSaveFileSummaries()
        {
            int i = 0;
            foreach (string item in Directory.GetFiles(SaveManager.GetSavePathFolder()).ToArray())
            {
                if(i == numberOfSaveSlots) { break; }
                saveSlots[i].SetSaveData(Path.GetFileNameWithoutExtension(item),File.GetCreationTime(item));
                i++;
            }
        }
        public override IActive SetActive(bool active)
        {
            foreach (var item in saveSlots)
            {
                item.SetActive(active);
            }
            savesText.SetActive(active);
            return base.SetActive(active);
        }

    }
}
