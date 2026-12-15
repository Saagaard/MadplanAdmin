using CommunityToolkit.Mvvm.ComponentModel;
using MadplanAdmin.Models;

namespace MadplanAdmin.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial ViewModelBase CurrentViewModel { get; set; }

    public MainViewModel()
    {
        // Start on the login screen and show the dish list after successful login
        var login = new ViewModelLogin();
        login.LoginSucceeded += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = login;
    }
    
    public void ShowCreateDish()
    {
        // Show the creation screen and return to the refreshed list after completion
        var createDish = new ViewModelCreateDish();
        createDish.DishCreated += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = createDish;
    }
    
    public void ShowUpdateDish(Dish dish)
    {
        // Show the editor for the selected dish and return to the list after completion
        var updateDish = new ViewModelUpdateDish(dish);
        updateDish.DishUpdated += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = updateDish;
    }
}