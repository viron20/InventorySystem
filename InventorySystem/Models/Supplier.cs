namespace InventorySystem.Models
{
    public class Supplier
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        private static int _nextId = 1;

        public Supplier(string name, string contactPerson, string phone, string email = "")
        {
            Id = _nextId++;
            Name = name;
            ContactPerson = contactPerson;
            Phone = phone;
            Email = email;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | Contact: {ContactPerson} | Phone: {Phone}" +
                   (string.IsNullOrEmpty(Email) ? "" : $" | Email: {Email}");
        }
    }
}
