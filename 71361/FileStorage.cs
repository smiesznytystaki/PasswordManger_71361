using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace PasswordManager
{
    public class FileStorage : StorageService
    {
        private string filePath = "data.txt";

        public override List<PasswordEntry> Load()
        {
            if (!File.Exists(filePath))
                return new List<PasswordEntry>();

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<PasswordEntry>>(json)
                   ?? new List<PasswordEntry>();
        }

        public override void Save(List<PasswordEntry> data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
