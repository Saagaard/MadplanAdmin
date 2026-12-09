using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MadplanAdmin.Models;
using MadplanAdmin.ViewModels;

namespace MadplanAdmin.Views;

public partial class ViewDishes : UserControl
{
    public ViewDishes()
    {
        InitializeComponent();
    }
    
    private async void OnCreate(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is Window { DataContext: MainViewModel main })
            main.ShowCreateDish();
    }

    private void Button_OnEdit(object? sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.DataContext is not Dish dish)
            return;

        if (TopLevel.GetTopLevel(this) is Window { DataContext: MainViewModel main })
            main.ShowUpdateDish(dish);
    }

    private async void Button_OnDelete(object? sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.DataContext is not Dish dish)
            return;

        if (DataContext is ViewModelDishes viewModel)
            await viewModel.DeleteDishAsync(dish);

        
    }
}