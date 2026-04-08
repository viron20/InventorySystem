namespace InventorySystem.Models
{
    public enum UserRole
    {
        Admin,
        StockManager,
        Viewer
    }

    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        public DateTime LastLogin { get; set; }

        private static int _nextId = 1;

        public User(string username, string fullName, UserRole role = UserRole.Admin)
        {
            Id = _nextId++;
            Username = username;
            FullName = fullName;
            Role = role;
            LastLogin = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{FullName} (@{Username}) | Role: {Role}";
        }
    }
}
