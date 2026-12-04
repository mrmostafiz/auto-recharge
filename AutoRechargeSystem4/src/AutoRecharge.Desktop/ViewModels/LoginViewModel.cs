using AutoRecharge.Desktop.Models;
using AutoRecharge.Desktop.Services;

namespace AutoRecharge.Desktop.ViewModels;

public sealed class LoginViewModel : ObservableObject
{
    private readonly ApiClientService _api;
    public LocalizationService Loc { get; }

    private bool _requiresAdminSetup;
    private bool _isBusy;
    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public bool RequiresAdminSetup
    {
        get => _requiresAdminSetup;
        set => SetProperty(ref _requiresAdminSetup, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string PhoneNumber { get => _phoneNumber; set => SetProperty(ref _phoneNumber, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }

    public AsyncRelayCommand SubmitCommand { get; }
    public RelayCommand ToggleLanguageCommand { get; }

    public event Action? LoginSucceeded;

    public LoginViewModel(ApiClientService api, LocalizationService loc)
    {
        _api = api;
        Loc = loc;
        SubmitCommand = new AsyncRelayCommand(SubmitAsync, () => !IsBusy);
        ToggleLanguageCommand = new RelayCommand(() => Loc.ToggleLanguage());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var status = await _api.GetBootstrapStatusAsync();
            RequiresAdminSetup = status.RequiresAdminSetup;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"API connection error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SubmitAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = Loc.CurrentLanguage == "bn"
                ? "ইউজারনেম এবং পাসওয়ার্ড দিন।"
                : "Username and password are required.";
            return;
        }

        IsBusy = true;
        try
        {
            if (RequiresAdminSetup)
            {
                if (string.IsNullOrWhiteSpace(FullName))
                {
                    ErrorMessage = Loc.CurrentLanguage == "bn" ? "পূর্ণ নাম দিন।" : "Full name is required.";
                    return;
                }
                await _api.BootstrapAdminAsync(new BootstrapAdminRequest(Username, FullName, Password, Email, PhoneNumber));
            }
            else
            {
                await _api.LoginAsync(Username, Password);
            }
            LoginSucceeded?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
