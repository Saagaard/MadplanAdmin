using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MadplanAdmin.Models;
using MadplanAdmin.ViewModels;

namespace MadplanAdmin.Views;

public partial class ViewCreateDish : UserControl
{
    public ViewCreateDish()
    {
        InitializeComponent();
    }
    
    private async void CreateDish(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModelCreateDish viewModel)
        {

            // If parsing succeeds, set meals' value to that integer
            if (!int.TryParse(NumMeals.Text, out var meals))
            {
                NumMeals.Text = "Enter a valid number";
                return;
            }
    

            var newDish = new Dish
            {
                Name = TBoxName.Text ?? string.Empty,
                Ingredients = (TBoxIngredients.Text ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
                Meals = meals,
                Vegan = CBoxVegan.IsChecked == true,
                Recipe = TBoxRecipe.Text ?? string.Empty
            };

            await viewModel.CreateDishAsync(newDish);
        }
    }
    
    private void GoBack(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModelCreateDish viewModel)
            viewModel.ReturnToDishes();
    }
}