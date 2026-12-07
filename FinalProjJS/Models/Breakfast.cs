namespace FinalProjJS.Models
{
    public class Breakfast
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Calories { get; set; }
        public string PrepTime { get; set; } = "";
        public bool IsHealthy { get; set; }
    }
}
