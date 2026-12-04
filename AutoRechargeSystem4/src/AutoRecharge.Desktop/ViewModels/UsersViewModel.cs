using System.Collections.ObjectModel;
using AutoRecharge.Desktop.Models;
using AutoRecharge.Desktop.Services;

namespace AutoRecharge.Desktop.ViewModels;

public sealed class UsersViewModel : ObservableObject
{
    private readonly ApiClientService _api;
    public LocalizationService Loc { get; }

    private string _searchText = string.Empty;
    private UserSummaryDto? _selectedUser;
    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _password = string.Empty;
    private string _selectedRole = "Employee";
    private bool _isActive = true;
    private string _statusMessage = string.Empty;

    public ObservableCollection<UserSummaryDto> Users { get; } = new();
    public IReadOnlyList<string> Roles { get; } = new[] { "Admin", "Manager", "Employee" };

    public string SearchText { get => _searchText; set => SetProperty(ref _searchText, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string PhoneNumber { get => _phoneNumber; set => SetProperty(ref _phoneNumber, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string SelectedRole { get => _selectedRole; set => SetProperty(ref _selectedRole, value); }
    public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

    public UserSummaryDto? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetProperty(ref _selectedUser, value) && value != null)
            {
                Username = value.Username;
                FullName = value.FullName;
                Email = value.Email ?? string.Empty;
                PhoneNumber = value.PhoneNumber ?? string.Empty;
                SelectedRole = value.RoleName;
                IsActive = value.IsActive;
                Password = string.Empty;
            }
        }
    }

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand CreateUserCommand { get; }
    public AsyncRelayCommand UpdateUserCommand { get; }
    public AsyncRelayCommand ResetPasswordCommand { get; }
    public RelayCommand ClearFormCommand { get; }

    public UsersViewModel(ApiClientService api, LocalizationService loc)
    {
        _api = api;
        Loc = loc;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CreateUserCommand = new AsyncRelayCommand(CreateUserAsync);
        UpdateUserCommand = new AsyncRelayCommand(UpdateUserAsync, () => SelectedUser != null);
        ResetPasswordCommand = new AsyncRelayCommand(ResetPasswordAsync, () => SelectedUser != null);
        ClearFormCommand = new RelayCommand(ClearForm);
    }

    public async Task LoadAsync()
    {
        try
        {
            var items = await _api.GetUsersAsync(SearchText);
            Users.Clear();
            foreach (var u in items) Users.Add(u);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private async Task CreateUserAsync()
    {
        try
        {
            await _api.CreateUserAsync(new CreateUserRequest(Username, FullName, Password, SelectedRole, Email, PhoneNumber));
            StatusMessage = $"Created user '{Username}' ({SelectedRole}).";
            ClearForm();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private async Task UpdateUserAsync()
    {
        if (SelectedUser == null) return;
        try
        {
            await _api.UpdateUserAsync(SelectedUser.Id, new UpdateUserRequest(FullName, SelectedRole, Email, PhoneNumber, IsActive));
            StatusMessage = $"Updated '{SelectedUser.Username}'.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private async Task ResetPasswordAsync()
    {
        if (SelectedUser == null) return;
        try
        {
            await _api.ResetUserPasswordAsync(SelectedUser.Id, Password);
            StatusMessage = $"Password reset for '{SelectedUser.Username}'.";
            Password = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private void ClearForm()
    {
        SelectedUser = null;
        Username = string.Empty;
        FullName = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Password = string.Empty;
        SelectedRole = "Employee";
        IsActive = true;
    }
}
