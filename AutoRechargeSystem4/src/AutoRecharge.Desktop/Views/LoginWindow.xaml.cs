using System.Windows;
using AutoRecharge.Desktop.ViewModels;

namespace AutoRecharge.Desktop.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;

    public LoginWindow(LoginViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = _vm;
        Loaded += async (_, _) => await _vm.InitializeAsync();
    }

    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _vm.Password = PasswordInput.Password;
    }
}
