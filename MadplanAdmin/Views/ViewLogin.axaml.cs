using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MadplanAdmin.ViewModels;

namespace MadplanAdmin.Views;

public partial class ViewLogin : UserControl
{
    public ViewLogin()
    {
        InitializeComponent();
    }
    
    private async void OnLogin(object? sender, RoutedEventArgs e)
    {
        // Pass both entered values to the login view model
        if (DataContext is ViewModelLogin viewModel && BoxUser.Text != null && BoxPass.Text != null)
            await viewModel.SendLogin(BoxUser.Text, BoxPass.Text);
    }
}