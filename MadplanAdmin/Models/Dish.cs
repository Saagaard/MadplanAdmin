namespace MadplanAdmin.Models;

// Stores the data for one dish
public class Dish()
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string[] Ingredients { get; set; } = [];
    public int Meals { get; set; }
    public bool Vegan { get; set; }
    public string Recipe { get; set; } = string.Empty;
    
    
}