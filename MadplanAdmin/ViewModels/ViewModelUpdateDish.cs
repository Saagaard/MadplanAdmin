using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MadplanAdmin.Models;

namespace MadplanAdmin.ViewModels;

public partial class ViewModelUpdateDish : ViewModelBase
{
    public event EventHandler? DishUpdated;
    
    [ObservableProperty]
    Dish selectedDish;

    [ObservableProperty]
    string ingredientsText;

    public ViewModelUpdateDish(Dish dish)
    {
        selectedDish = dish;
        ingredientsText = string.Join(", ", dish.Ingredients);
    }
    
    // Get all dishes from API
    public async Task UpdateDishAsync()
    {
        SelectedDish.Ingredients = IngredientsText.Split(", ");
        // Establish new http client and call the API
        using var client = new HttpClient();
        // 
        using var response = await client.PutAsJsonAsync($"http://localhost:8080/dishes/{SelectedDish.Id}", SelectedDish);

        response.EnsureSuccessStatusCode();
        DishUpdated?.Invoke(this, EventArgs.Empty);
    }

    public void ReturnToDishes()
    {
        DishUpdated?.Invoke(this, EventArgs.Empty);
    }
}