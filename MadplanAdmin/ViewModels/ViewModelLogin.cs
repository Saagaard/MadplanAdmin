using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MadplanAdmin.ViewModels;

public partial class ViewModelLogin : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Login";

    // Notifies the main view model when the credentials are accepted
    public event EventHandler? LoginSucceeded;

    public Task SendLogin(string username, string password)
    {
        // Notify subscribers when the supplied credentials match
        if (username == "Simon" && password == "1234")
        {
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }

        return Task.CompletedTask;
    }

}