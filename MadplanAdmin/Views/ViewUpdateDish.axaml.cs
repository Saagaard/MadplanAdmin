using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MadplanAdmin.ViewModels;

namespace MadplanAdmin.Views;

public partial class ViewUpdateDish : UserControl
{
    public ViewUpdateDish()
    {
        InitializeComponent();
    }
    
    private async void UpdateDish(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModelUpdateDish viewModel)
            await viewModel.UpdateDishAsync();
    }
    
    private void GoBack(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModelUpdateDish viewModel)
            viewModel.ReturnToDishes();
    }
}