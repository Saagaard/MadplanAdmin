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
    // Signals that the editor should close or return to the dish list
    public event EventHandler? DishUpdated;
    
    // Dish whose values are being edited
    [ObservableProperty]
    Dish selectedDish;

    // Ingredients displayed as comma-separated text in the editor
    [ObservableProperty]
    string ingredientsText;

    public ViewModelUpdateDish(Dish dish)
    {
        selectedDish = dish;
        // Convert the ingredient list to the format used by the text field
        ingredientsText = string.Join(", ", dish.Ingredients);
    }
    
    // Save the edited dish to the API
    public async Task UpdateDishAsync()
    {
        // Convert the text field back into an ingredient list
        SelectedDish.Ingredients = IngredientsText.Split(", ");
        // Create a client for the update request
        using var client = new HttpClient();
        // Send the updated dish to its API endpoint
        using var response = await client.PutAsJsonAsync($"http://localhost:8080/dishes/{SelectedDish.Id}", SelectedDish);

        // Stop if the API reports an unsuccessful response
        response.EnsureSuccessStatusCode();
        // Notify the view that the update completed
        DishUpdated?.Invoke(this, EventArgs.Empty);
    }

    public void ReturnToDishes()
    {
        // Notify the view to return to the dish list without saving
        DishUpdated?.Invoke(this, EventArgs.Empty);
    }
}