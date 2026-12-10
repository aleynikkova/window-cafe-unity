using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace WindowCafe
{
    internal static class ShiftSave
    {
        [Serializable]
        private class Snapshot
        {
            public int version = 1;
            public string[] served;
        }

        private static string SavePath => Path.Combine(Application.persistentDataPath, "window-cafe-shift.json");

        public static void Read(HashSet<string> served)
        {
            try
            {
                if (!File.Exists(SavePath)) return;
                using var reader = File.OpenText(SavePath);
                var data = JsonUtility.FromJson<Snapshot>(reader.ReadToEnd());
                if (data?.version == 1 && data.served != null)
                    foreach (string id in data.served)
                        if (!string.IsNullOrEmpty(id)) served.Add(id);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                Debug.LogWarning("Не удалось прочитать смену: " + ex.Message);
            }
        }

        public static void Write(HashSet<string> served)
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                string temp = SavePath + ".tmp";
                using (var writer = File.CreateText(temp))
                    writer.Write(JsonUtility.ToJson(new Snapshot { served = new List<string>(served).ToArray() }, true));
                if (File.Exists(SavePath)) File.Replace(temp, SavePath, null);
                else File.Move(temp, SavePath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("Не удалось сохранить смену: " + ex.Message);
            }
        }
    }
}
