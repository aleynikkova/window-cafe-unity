using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace WindowCafe
{
    internal static class ShiftSave
    {
        [Serializable]
        internal class Snapshot
        {
            public int version = 4;
            public int level;
            public int lives = CafeShift.MaxLives;
            public RunResult result;
            public string unhappyGuest;
            public string[] served = Array.Empty<string>();
        }

        private static string SavePath => Path.Combine(Application.persistentDataPath, "window-cafe-shift.json");

        public static Snapshot Read()
        {
            try
            {
                if (!File.Exists(SavePath)) return new Snapshot();
                using var reader = File.OpenText(SavePath);
                var data = JsonUtility.FromJson<Snapshot>(reader.ReadToEnd());
                if (data != null && data.version >= 1 && data.version <= 4)
                {
                    if (data.version < 3) data.level = Mathf.Max(0, data.level - 1);
                    data.level = Mathf.Clamp(data.level, 0, CafeShift.LastLevel);
                    if (data.version < 4) data.lives = CafeShift.MaxLives;
                    data.lives = data.result == RunResult.Lost ? 0 : Mathf.Clamp(data.lives, 1, CafeShift.MaxLives);
                    data.served ??= Array.Empty<string>();
                    return data;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                Debug.LogWarning("Не удалось прочитать смену: " + ex.Message);
            }
            return new Snapshot();
        }

        public static void Write(int level, int lives, HashSet<string> served, RunResult result, string unhappyGuest)
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                string temp = SavePath + ".tmp";
                using (var writer = File.CreateText(temp))
                    writer.Write(JsonUtility.ToJson(new Snapshot
                    {
                        level = level,
                        lives = lives,
                        result = result,
                        unhappyGuest = unhappyGuest,
                        served = new List<string>(served).ToArray()
                    }, true));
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
