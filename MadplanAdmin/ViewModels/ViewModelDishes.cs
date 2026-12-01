using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MadplanAdmin.Models;

namespace MadplanAdmin.ViewModels;

public partial class ViewModelDishes : ViewModelBase
{
    public ObservableCollection<Dish> Dishes { get; } = [];

    // Get all dishes from API
    public async Task LoadDishesAsync()
    {
        // Establish new http client and call the API
        using var client = new HttpClient();
        // Collect all dishes in a list
        var dishes = await client.GetFromJsonAsync<List<Dish>>("http://localhost:8080/dishes");

        // Add dishes to our observable collection
        Dishes.Clear();
        foreach (var dish in dishes ?? [])
            Dishes.Add(dish);
    }
}