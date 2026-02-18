namespace PasswordManager
{
    public class UserEntry : PasswordEntry
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
