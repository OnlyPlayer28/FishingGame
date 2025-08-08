using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Localization
{
    class LanguageName
    {
        public string language { get; set; }
    }
    class LanguageFile
    {
        public string language { get; private set; }
        public string language_en { get; private set; }
        public string language_abr { get;private set; }
        public Dictionary<string,string> translations { get;private set; }
        public LanguageFile(string language, string language_en, string language_abr)
        {
            this.language = language;
            this.language_en = language_en;
            this.language_abr = language_abr;
            this.translations = new Dictionary<string, string>();
        }
        [JsonConstructor]
        public LanguageFile(string language, string language_en, string language_abr, Dictionary<string, string> translations)
        {
            this.language = language;
            this.language_en = language_en;
            this.language_abr = language_abr;
            this.translations = translations;
        }
        public string GetText(string ID) => translations.ContainsKey(ID)? translations[ID]:"no value assosiated to key";
        public void AddText(string ID, string text) => translations.Add(ID, text);
    }
}
