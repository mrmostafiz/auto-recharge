using AutoRecharge.Desktop.Models;
using AutoRecharge.Desktop.Services;

namespace AutoRecharge.Desktop.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private readonly ApiClientService _api;
    public LocalizationService Loc { get; }

    private string _businessName = "Auto Recharge System 4.0";
    private string _defaultLanguage = "en";
    private decimal _minRechargeAmount = 10;
    private decimal _maxRechargeAmount = 50000;

    private string _providerName = "Sandbox Test Provider (Not Live)";
    private bool _isSandbox = true;
    private string _baseUrl = string.Empty;
    private int _authType = 2;
    private string _apiKey = string.Empty;
    private string _apiSecret = string.Empty;
    private string _rechargeEndpoint = string.Empty;
    private string _balanceEndpoint = string.Empty;
    private string _statusEndpoint = string.Empty;
    private string _callbackUrl = string.Empty;
    private int _timeoutSeconds = 30;
    private string _credentialHint = string.Empty;
    private string _statusMessage = string.Empty;

    public IReadOnlyList<string> Languages { get; } = new[] { "en", "bn" };
    public IReadOnlyList<KeyValuePair<int, string>> AuthTypes { get; } = new[]
    {
        new KeyValuePair<int, string>(0, "None"),
        new KeyValuePair<int, string>(1, "API Key Header"),
        new KeyValuePair<int, string>(2, "Bearer Token"),
        new KeyValuePair<int, string>(3, "Basic Auth"),
        new KeyValuePair<int, string>(4, "HMAC Signature"),
        new KeyValuePair<int, string>(5, "Custom Payload")
    };

    public string BusinessName { get => _businessName; set => SetProperty(ref _businessName, value); }
    public string DefaultLanguage { get => _defaultLanguage; set => SetProperty(ref _defaultLanguage, value); }
    public decimal MinRechargeAmount { get => _minRechargeAmount; set => SetProperty(ref _minRechargeAmount, value); }
    public decimal MaxRechargeAmount { get => _maxRechargeAmount; set => SetProperty(ref _maxRechargeAmount, value); }

    public string ProviderName { get => _providerName; set => SetProperty(ref _providerName, value); }
    public bool IsSandbox { get => _isSandbox; set => SetProperty(ref _isSandbox, value); }
    public string BaseUrl { get => _baseUrl; set => SetProperty(ref _baseUrl, value); }
    public int AuthType { get => _authType; set => SetProperty(ref _authType, value); }
    public string ApiKey { get => _apiKey; set => SetProperty(ref _apiKey, value); }
    public string ApiSecret { get => _apiSecret; set => SetProperty(ref _apiSecret, value); }
    public string RechargeEndpoint { get => _rechargeEndpoint; set => SetProperty(ref _rechargeEndpoint, value); }
    public string BalanceEndpoint { get => _balanceEndpoint; set => SetProperty(ref _balanceEndpoint, value); }
    public string StatusEndpoint { get => _statusEndpoint; set => SetProperty(ref _statusEndpoint, value); }
    public string CallbackUrl { get => _callbackUrl; set => SetProperty(ref _callbackUrl, value); }
    public int TimeoutSeconds { get => _timeoutSeconds; set => SetProperty(ref _timeoutSeconds, value); }
    public string CredentialHint { get => _credentialHint; set => SetProperty(ref _credentialHint, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand SaveAppSettingsCommand { get; }
    public AsyncRelayCommand SaveProviderConfigCommand { get; }

    public SettingsViewModel(ApiClientService api, LocalizationService loc)
    {
        _api = api;
        Loc = loc;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveAppSettingsCommand = new AsyncRelayCommand(SaveAppSettingsAsync);
        SaveProviderConfigCommand = new AsyncRelayCommand(SaveProviderConfigAsync);
    }

    public async Task LoadAsync()
    {
        try
        {
            var app = await _api.GetApplicationSettingsAsync();
            BusinessName = app.BusinessName;
            DefaultLanguage = app.DefaultLanguage;
            MinRechargeAmount = app.MinRechargeAmount;
            MaxRechargeAmount = app.MaxRechargeAmount;

            var prov = await _api.GetProviderConfigAsync();
            ProviderName = prov.ProviderName;
            IsSandbox = prov.IsSandbox;
            BaseUrl = prov.BaseUrl;
            AuthType = prov.AuthType;
            RechargeEndpoint = prov.RechargeEndpoint;
            BalanceEndpoint = prov.BalanceEndpoint;
            StatusEndpoint = prov.StatusEndpoint;
            CallbackUrl = prov.CallbackUrl ?? string.Empty;
            TimeoutSeconds = prov.TimeoutSeconds;
            CredentialHint = $"API Key Stored: {(prov.HasApiKey ? "Yes (Encrypted)" : "No")} | Secret Stored: {(prov.HasApiSecret ? "Yes (Encrypted)" : "No")}";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private async Task SaveAppSettingsAsync()
    {
        try
        {
            var updated = await _api.UpdateApplicationSettingsAsync(
                new UpdateApplicationSettingsRequest(BusinessName, DefaultLanguage, MinRechargeAmount, MaxRechargeAmount));
            Loc.CurrentLanguage = updated.DefaultLanguage;
            StatusMessage = "Business settings saved successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private async Task SaveProviderConfigAsync()
    {
        try
        {
            var updated = await _api.UpdateProviderConfigAsync(new UpdateProviderConfigurationRequest(
                ProviderName, IsSandbox, BaseUrl, AuthType,
                string.IsNullOrWhiteSpace(ApiKey) ? null : ApiKey,
                string.IsNullOrWhiteSpace(ApiSecret) ? null : ApiSecret,
                RechargeEndpoint, BalanceEndpoint, StatusEndpoint,
                CallbackUrl, TimeoutSeconds));
            ApiKey = string.Empty;
            ApiSecret = string.Empty;
            CredentialHint = $"API Key Stored: {(updated.HasApiKey ? "Yes (Encrypted)" : "No")} | Secret Stored: {(updated.HasApiSecret ? "Yes (Encrypted)" : "No")}";
            StatusMessage = "Provider configuration saved and credentials encrypted on backend.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }
}
