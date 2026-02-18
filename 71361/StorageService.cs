using System.Collections.Generic;

namespace PasswordManager
{
    public abstract class StorageService
    {
        public abstract List<PasswordEntry> Load();
        public abstract void Save(List<PasswordEntry> data);
    }
}
