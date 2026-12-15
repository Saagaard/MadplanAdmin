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

            // Reject meal counts that cannot be parsed as integers
            if (!int.TryParse(NumMeals.Text, out var meals))
            {
                NumMeals.Text = "Enter a valid number";
                return;
            }
    

            // Convert the form values into the dish model sent to the view model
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