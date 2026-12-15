using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MadplanAdmin.Models;

namespace MadplanAdmin.ViewModels;

public partial class ViewModelCreateDish : ViewModelBase
{
    
    // Notifies the view when it should return to the dish list
    public event EventHandler? DishCreated;
    
    // POST a dish to the database
    public async Task CreateDishAsync(Dish newDish)
    {
        
        // Establish new http client and call the API
        using var client = new HttpClient();
        // Send the new dish to the API
        var response = await client.PostAsJsonAsync("http://localhost:8080/dishes", newDish);
        
        response.EnsureSuccessStatusCode();
        // Notify the view that creation completed
        DishCreated?.Invoke(this, EventArgs.Empty);
    }
    
    public void ReturnToDishes()
    {
        // Notify the view to leave the creation screen
        DishCreated?.Invoke(this, EventArgs.Empty);
    }
}