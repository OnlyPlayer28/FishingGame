
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System;
using System.IO;

namespace Core
{
    public class AllowedTypes : ISerializationBinder
    {
        public List<string> allowedNamspaces;

        public Type BindToType(string assemblyName, string typeName)
        {
            Type typeToCheck = Type.GetType($"{typeName}, {assemblyName}");
            /*foreach (var @namespace in allowedNamspaces)
            {
                System.Diagnostics.Debug.WriteLine("ssssssssssssssssssssssssssss: "+typeToCheck.AssemblyQualifiedName);
                if (typeToCheck.AssemblyQualifiedName.StartsWith(@namespace)) { return typeToCheck; }
            }
            throw new JsonSerializationException($"Couldn't resolve type {typeToCheck}");*/
            return typeToCheck;
        }

        public void BindToName(Type serializedType, out string assemblyName, out string typeName)
        {
            assemblyName = null;
            typeName = serializedType.Name;
        }
    }

    public class FileWriter
    {
        private static List<string> allowedNamespacesToDeserialize;
        static FileWriter()
        {
            allowedNamespacesToDeserialize = new List<string>();
        }
        public static void SetAllowedTypesToDeserialize(params string[] types)
        {
            foreach (var item in types)
            {
                allowedNamespacesToDeserialize.Add(item);
            }
        }
        public static void WriteJson<T>(T objectToSerialize,string path,bool typeNameHandling = true,FileAttributes fileAttributes = default,Formatting formatting =Formatting.Indented)
        {
            JsonSerializerSettings settings;
            if (typeNameHandling)
                settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All };
            else
                settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.None };
            string textOutput = JsonConvert.SerializeObject(objectToSerialize, formatting, settings);
            File.WriteAllText(path,textOutput);
            File.SetAttributes(path, fileAttributes);
        }

        public static T ReadJson<T>(string path, bool typeNameHandling = true)
        {
            //TOOD: SECURITY RISK! 
            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All, SerializationBinder = new AllowedTypes { allowedNamspaces = allowedNamespacesToDeserialize } };
                string text = File.ReadAllText(path);
                System.Diagnostics.Debug.WriteLine(path);
                return JsonConvert.DeserializeObject<T>(text, settings);
            }catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR READING FILE {e.Message}");
                return default;
            }
        }
    }
}
