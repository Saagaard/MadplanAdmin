using CommunityToolkit.Mvvm.ComponentModel;
using MadplanAdmin.Models;

namespace MadplanAdmin.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial ViewModelBase CurrentViewModel { get; set; }

    public MainViewModel()
    {
        var login = new ViewModelLogin();
        login.LoginSucceeded += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = login;
    }
    
    public void ShowCreateDish()
    {
        var createDish = new ViewModelCreateDish();
        createDish.DishCreated += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = createDish;
    }
    
    public void ShowUpdateDish(Dish dish)
    {
        var updateDish = new ViewModelUpdateDish(dish);
        updateDish.DishUpdated += (_, _) =>
            CurrentViewModel = new ViewModelDishes();

        CurrentViewModel = updateDish;
    }
}