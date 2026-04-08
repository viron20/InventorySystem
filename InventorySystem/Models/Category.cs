namespace InventorySystem.Models
{
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }

        private static int _nextId = 1;

        public Category(string name, string description = "")
        {
            Id = _nextId++;
            Name = name;
            Description = description;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name}" + (string.IsNullOrEmpty(Description) ? "" : $" - {Description}");
        }
    }
}
