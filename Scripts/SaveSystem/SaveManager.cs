using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.SaveSystem
{
    public class SaveFileEventArgs : EventArgs
    {
        public SaveFile saveFile;
    }
    internal static class SaveManager
    {
        public const string savePath = "testSave.json";
#if WINDOWS
        public const string savePath = "testSave.json";
#elif LINUX
        public const string savePath = ;
#elif OSX
        public const string savePath = ;
#endif
        public static EventHandler<SaveFileEventArgs> OnSaveFileLoadedEvent { get; set; }
        static SaveManager()
        {
            OnSaveFileLoadedEvent += LoadSaveDataIntoGame;
        }
        public static void SaveGame()
        {
            SaveFile saveFile = new SaveFile()
            {
                inventory = Game1.player.inventory.inventory,
                money = Game1.player.money,
                date = DayNightSystem.GetCurrentDate(),
                totalDaysSinceStart = DayNightSystem.allDaysSum,
            };
            FileWriter.WriteJson(saveFile, savePath, false, System.IO.FileAttributes.Normal,formatting:Newtonsoft.Json.Formatting.None);
        }
        public static void LoadGame()
        {
            try
            {
                OnSaveFileLoadedEvent?.Invoke(default, new SaveFileEventArgs { saveFile = FileWriter.ReadJson<SaveFile>(savePath, false) });
            }
            catch (Exception )
            {

                throw new Exception("Failed to load save file");
            }
        }

        private static void LoadSaveDataIntoGame(Object o,SaveFileEventArgs e)
        {
            Game1.player.inventory.LoadData(e.saveFile.inventory);
            Game1.player.GiveMoney(-Game1.player.money);
            Game1.player.GiveMoney(e.saveFile.money);
            DayNightSystem.SetTime((int)e.saveFile.date.hours, e.saveFile.date.minutes);
            DayNightSystem.SetDate(e.saveFile.date.day,e.saveFile.date.month,e.saveFile.date.year);
            DayNightSystem.allDaysSum = e.saveFile.totalDaysSinceStart;
        }
    }
}
