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

        private Image backdrop;
        private Image backdropDark;
        private Text confirmationText;
        private Button confirmationButton;
        private Button cancelButton;

        public ConfirmationWindow(Vector2 position, Vector2 size, float layer, Canvas canvas,string actionToPerform,Action affirmativeAction,Action negativeAction ,string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            backdrop = new Image(new Rect(position, size, ReferenceHolder.DarkBrown, ReferenceHolder.Brown,layer - .0001f));
            backdropDark = new Image(new Rect(Vector2.Zero, new Vector2(128), Color.Black*.5f, Color.Black*.5f, layer));


            confirmationText = new Text(position+new Vector2(2,5), Game1.GetLocalizedText("ConfirmationWindowText",actionToPerform), Color.White, Game1.Font_Big,layer:layer-.001f);
            cancelButton = new Button(Helper.GetRectFromVector2(position + new Vector2(20,size.Y-10), new Vector2(Game1.GetLocalizedTextLength("No")+4, 6)), ReferenceHolder.DarkRed, ReferenceHolder.Red, layer - .001f, "cancel", true, "").SetButtonText(Game1.GetLocalizedText("No"),Color.White,Game1.Font_Big).ModifyButonTextPosition(new Vector2(0, -2));
            confirmationButton = new Button(Helper.GetRectFromVector2(cancelButton.position+new Vector2(20,0),new Vector2(Game1.GetLocalizedTextLength("Yes")+4,6)),ReferenceHolder.DarkGreen,ReferenceHolder.Green,layer - .001f,"confirm",true,"").SetButtonText(Game1.GetLocalizedText("Yes"), Color.White, Game1.Font_Big).ModifyButonTextPosition(new Vector2(0,-2));

            canvas.AddElement("None", backdrop, backdropDark);
            canvas.AddElement("None", cancelButton, confirmationButton);
            canvas.AddTextElement(confirmationText);

            cancelButton.onButtonClickAction = negativeAction;
            confirmationButton.onButtonClickAction = affirmativeAction;
        }

        public override IActive SetActive(bool active)
        {
            base.SetActive(active);
            confirmationText.SetActive(active);
            return base.SetActive(active);
        }
        public void DeleteWindow()
        {
            cancelButton.onButtonClickAction = null;
            confirmationButton.onButtonClickAction =null;
            canvas.RemoveElement(backdrop);
            canvas.RemoveElement(confirmationText);
            canvas.RemoveElement(cancelButton);
            canvas.RemoveElement(confirmationButton);
            canvas.RemoveElement(backdropDark);

        }
    }
    internal class SaveContainer : IMenu
    {
        public SaveSlotState slotState { get; private set; }
        public Text saveInfoText { get; private set; }
        private Text saveDateText;
        private Button saveGameButton;
        private Button deleteSaveButton;

        private IActive[] emptySlotElements;
        private IActive[] occupiedSlotElements;

        private ConfirmationWindow? confirmationWindow;
        private bool canSaveGame;
        public SaveContainer(Vector2 position, Vector2 size, float layer, Canvas canvas,bool allowSavingGame, string name = "") 
            : base(position, size, layer, canvas, name)
        {
            canSaveGame = allowSavingGame;
            saveInfoText = new Text(position+new Vector2(1,0), " ", Color.White, Game1.Font_Big, layer: layer);
            saveDateText = new Text(position + new Vector2(1, 4), " ", Color.Wheat, Game1.Font_Small, layer: layer);
            saveGameButton = new Button(Helper.GetRectFromVector2(position, size), ReferenceHolder.DarkBrown, Color.Transparent,layer,"saveGame",false,"");
            saveGameButton.SetButtonText("", Color.White, Game1.Font_Big).ModifyButonTextPosition(new Vector2(32, 0));
            deleteSaveButton = new Button(new Rectangle((int)(position.X + size.X - 7), (int)(position.Y + 2), 5, 5), ReferenceHolder.DarkRed, ReferenceHolder.Red, layer - .0000001f, isActive: false, onClickSound: "reset_craft").SetButtonText("x", Color.White, Game1.Font_Big).SetButtonName("deleteSave");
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
            deleteSaveButton.OnButtonClickEvent += OnButtonCLick;

            SetSlotState(SaveSlotState.Empty);
        }
        private void OnButtonCLick(Object o,ButtonEventArgs e)
        {
            Random random = new Random((int)DateTime.Now.Ticks);
            if (e.buttonRef.name == "saveGame")
            {
                if (slotState == SaveSlotState.Empty && canSaveGame)
                {
                    SaveManager.SaveGame("save_" + random.Next(100000, 999999));
                    System.Diagnostics.Debug.WriteLine("saved game");
                }
                else
                {
                    CreateConfirmationWindow(Game1.GetLocalizedText("ConfirmationLoadSave"), () => {
                        confirmationWindow.DeleteWindow();
                        confirmationWindow = null;
                        SaveManager.LoadGame(saveInfoText.text);


                    });
                }
            }else if(e.buttonRef.name == "deleteSave")
            {
                CreateConfirmationWindow(Game1.GetLocalizedText("ConfirmationDeleteSave"), () => {
                    confirmationWindow.DeleteWindow();
                    confirmationWindow = null;
                    SaveManager.DeleteSave(Path.Combine(SaveManager.GetSavePathFolder(), saveInfoText.text.ToString()));

                });
            }

        }
        private void CreateConfirmationWindow(string actionName,Action actionToPerform)
        {
            confirmationWindow = new ConfirmationWindow(new Vector2(15,30),new Vector2(100, 50), this.layer - .0001f, canvas, actionName, actionToPerform, () => {
                confirmationWindow.DeleteWindow();
                confirmationWindow = null;
            });
            confirmationWindow.SetActive(true);

        }
        private void SetSlotState(SaveSlotState state)
        {
            slotState = state;
            if (isActive)
            {
                SetCurrentStateActive(isActive);
            }
        }
        public void Remove()
        {
            canvas.RemoveElement(saveInfoText);
            canvas.RemoveElement(saveDateText);
            canvas.RemoveElement(saveGameButton);
            canvas.RemoveElement(deleteSaveButton);
        }
        private void SetCurrentStateActive(bool active)
        {
            if (slotState == SaveSlotState.Empty)
            {
                if(!canSaveGame) { return; }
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
        public void RemoveSaveData()
        {
            saveInfoText.name = " ";
            SetSlotState(SaveSlotState.Empty);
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
            confirmationWindow?.DeleteWindow();
            confirmationWindow = null;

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
        private List<SaveContainer> saveSlots;
        private const int numberOfSaveSlots = 6;
        private int spacing = 1;
        private int slotHeight = 12;
        private Vector2 saveSlotsStartPosition = new Vector2(5,9);

        private Text savesText;
        private bool canSaveGame;
        public SaveMenu(Vector2 position, Vector2 size, float layer, Canvas canvas,bool canSaveGame = true ,string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
            this.canSaveGame = canSaveGame;
            saveSlots = new List<SaveContainer>();
            savesText = new Text(position + new Vector2((float)(this.size.X-Game1.GetLocalizedTextLength("SaveMenuSaves"))/2f, 0), Game1.GetLocalizedText("SaveMenuSaves"), Color.Wheat, Game1.Font_Big, layer: layer - 0.0001f);

            LoadSaveFileSummaries();
            canvas.AddTextElement(savesText);
            SaveManager.OnSaveFileCreatedEvent += OnSaveFileCreated;
            SaveManager.OnSaveFileDeletedEvent += OnSaveFileCreated;
        }
        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
        }
        private void OnSaveFileCreated(Object o,EventArgs e)
        {
            LoadSaveFileSummaries();
        }
        private void AddNewSaveSlotUI()
        {
            saveSlots.Add(new SaveContainer(position + saveSlotsStartPosition + new Vector2(0, (spacing + slotHeight) * (saveSlots.Count())), new Vector2(this.size.X-9, slotHeight), this.layer - .0001f, canvas,canSaveGame,""));
        }
        private void LoadSaveFileSummaries()
        {
            int i = 0;
            string[] saves = Directory.GetFiles(SaveManager.GetSavePathFolder()).ToArray() as string[];
            saves = saves.OrderBy(p => File.GetCreationTime(p)).ToArray();

            saveSlots.ForEach(p => p.Remove());
            saveSlots = new List<SaveContainer>();

            foreach (string item in saves)
            {

                AddNewSaveSlotUI();
                saveSlots.Last().SetActive(isActive);
                saveSlots.Last().SetSaveData(Path.GetFileNameWithoutExtension(item), File.GetLastWriteTime(item));
            }
            if (canSaveGame&& saveSlots.Count < numberOfSaveSlots)
            {
                AddNewSaveSlotUI();
                saveSlots.Last().SetActive(isActive);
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
