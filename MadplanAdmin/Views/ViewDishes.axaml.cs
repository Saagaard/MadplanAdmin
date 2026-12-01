using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MadplanAdmin.ViewModels;

namespace MadplanAdmin.Views;

public partial class ViewDishes : Window
{
    public ViewDishes()
    {
        InitializeComponent();
        
    }
    
    private async void OnOpened(object? sender, EventArgs e)
    {
        if (DataContext is ViewModelDishes viewModel)
            await viewModel.LoadDishesAsync();
    }
}