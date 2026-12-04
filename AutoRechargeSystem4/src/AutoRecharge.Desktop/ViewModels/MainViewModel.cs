using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Threading;
using AutoRecharge.Desktop.Models;
using AutoRecharge.Desktop.Services;

namespace AutoRecharge.Desktop.ViewModels;

public enum ActiveSection
{
    MainRecharge,
    Users,
    Settings
}

public sealed class MainViewModel : ObservableObject
{
    private readonly ApiClientService _api;
    private readonly DispatcherTimer _clockTimer;
    public LocalizationService Loc { get; }
    public UsersViewModel UsersVm { get; }
    public SettingsViewModel SettingsVm { get; }

    private ActiveSection _currentSection = ActiveSection.MainRecharge;
    private string _businessTitle = "Auto Recharge System 4.0";
    private string _selectedRechargeType = "Pre-Paid";
    private int _selectedMultiplier = 1;
    private string _mobileNumber = string.Empty;
    private string _amountText = string.Empty;
    private OperatorDto? _selectedOperator;
    private bool _manualOperatorOverride;
    private string _searchText = string.Empty;
    private string _feedbackMessage = string.Empty;

    private bool _isApiConnected;
    private bool _isDbConnected;
    private string _providerMode = "Sandbox";
    private string _lastUpdateText = DateTime.Now.ToString("hh:mm:ss tt dd/MM/yy");
    private string _currentDateTimeText = DateTime.Now.ToString("dd MMM yyyy  hh:mm:ss tt");

    public ObservableCollection<OperatorDto> Operators { get; } = new();
    public ObservableCollection<TransactionRowItem> Transactions { get; } = new();
    public IReadOnlyList<string> RechargeTypes { get; } = new[] { "Pre-Paid", "Post-Paid" };
    public IReadOnlyList<int> Multipliers { get; } = new[] { 1, 2, 3, 4, 5, 10 };

    public ActiveSection CurrentSection
    {
        get => _currentSection;
        set
        {
            if (SetProperty(ref _currentSection, value))
            {
                OnPropertyChanged(nameof(IsMainSection));
                OnPropertyChanged(nameof(IsUsersSection));
                OnPropertyChanged(nameof(IsSettingsSection));
            }
        }
    }

    public bool IsMainSection => CurrentSection == ActiveSection.MainRecharge;
    public bool IsUsersSection => CurrentSection == ActiveSection.Users;
    public bool IsSettingsSection => CurrentSection == ActiveSection.Settings;
    public bool IsAdmin => _api.IsAdmin;
    public string CurrentUserDisplay =>
        _api.CurrentUser == null ? "-" : $"{_api.CurrentUser.FullName} ({string.Join(", ", _api.CurrentUser.Roles)})";
    public string HeaderContactLine =>
        _api.CurrentUser == null
            ? "Sandbox Mode"
            : $"{CurrentUserDisplay}  |  {ProviderMode}";

    public string BusinessTitle
    {
        get => _businessTitle;
        set => SetProperty(ref _businessTitle, value);
    }

    public string SelectedRechargeType
    {
        get => _selectedRechargeType;
        set => SetProperty(ref _selectedRechargeType, value);
    }

    public bool IsPrepaid => SelectedRechargeType == "Pre-Paid";

    public int SelectedMultiplier
    {
        get => _selectedMultiplier;
        set => SetProperty(ref _selectedMultiplier, value);
    }

    public string MobileNumber
    {
        get => _mobileNumber;
        set
        {
            if (SetProperty(ref _mobileNumber, value))
            {
                if (string.IsNullOrWhiteSpace(value))
                    _manualOperatorOverride = false;
                else if (!_manualOperatorOverride)
                    AutoDetectOperator(value);
            }
        }
    }

    public string AmountText
    {
        get => _amountText;
        set => SetProperty(ref _amountText, value);
    }

    public OperatorDto? SelectedOperator
    {
        get => _selectedOperator;
        set => SetProperty(ref _selectedOperator, value);
    }

    public string SearchText { get => _searchText; set => SetProperty(ref _searchText, value); }
    public string FeedbackMessage { get => _feedbackMessage; set => SetProperty(ref _feedbackMessage, value); }
    public bool IsApiConnected { get => _isApiConnected; set => SetProperty(ref _isApiConnected, value); }
    public bool IsDbConnected { get => _isDbConnected; set => SetProperty(ref _isDbConnected, value); }

    public string ProviderMode
    {
        get => _providerMode;
        set
        {
            if (SetProperty(ref _providerMode, value))
                OnPropertyChanged(nameof(HeaderContactLine));
        }
    }

    public string LastUpdateText { get => _lastUpdateText; set => SetProperty(ref _lastUpdateText, value); }
    public string CurrentDateTimeText { get => _currentDateTimeText; set => SetProperty(ref _currentDateTimeText, value); }

    public RelayCommand ShowMainCommand { get; }
    public AsyncRelayCommand ShowUsersCommand { get; }
    public AsyncRelayCommand ShowSettingsCommand { get; }
    public RelayCommand ToggleLanguageCommand { get; }
    public RelayCommand<OperatorDto> SelectOperatorCommand { get; }
    public RelayCommand SendRechargeCommand { get; }
    public RelayCommand ShowOfferCommand { get; }
    public RelayCommand CloseAppCommand { get; }
    public AsyncRelayCommand RefreshStatusCommand { get; }
    public AsyncRelayCommand LogoutCommand { get; }

    public event Action? LoggedOut;

    public MainViewModel(
        ApiClientService api,
        LocalizationService loc,
        UsersViewModel usersVm,
        SettingsViewModel settingsVm)
    {
        _api = api;
        Loc = loc;
        UsersVm = usersVm;
        SettingsVm = settingsVm;

        ShowMainCommand = new RelayCommand(() => CurrentSection = ActiveSection.MainRecharge);
        ShowUsersCommand = new AsyncRelayCommand(async () =>
        {
            CurrentSection = ActiveSection.Users;
            await UsersVm.LoadAsync();
        }, () => IsAdmin);
        ShowSettingsCommand = new AsyncRelayCommand(async () =>
        {
            CurrentSection = ActiveSection.Settings;
            await SettingsVm.LoadAsync();
        }, () => IsAdmin);

        ToggleLanguageCommand = new RelayCommand(() => Loc.ToggleLanguage());
        SelectOperatorCommand = new RelayCommand<OperatorDto>(op =>
        {
            if (op == null) return;
            _manualOperatorOverride = true;
            SelectedOperator = op;
        });
        SendRechargeCommand = new RelayCommand(HandleSendValidation);
        ShowOfferCommand = new RelayCommand(ShowOperatorLimits);
        CloseAppCommand = new RelayCommand(() => Application.Current.Shutdown());
        RefreshStatusCommand = new AsyncRelayCommand(RefreshHealthAsync);
        LogoutCommand = new AsyncRelayCommand(LogoutAsync);

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => CurrentDateTimeText = DateTime.Now.ToString("dd MMM yyyy  hh:mm:ss tt");
        _clockTimer.Start();
    }

    public async Task InitializeAsync()
    {
        await RefreshHealthAsync();
        try
        {
            var settings = await _api.GetApplicationSettingsAsync();
            BusinessTitle = settings.BusinessName;
            Loc.CurrentLanguage = settings.DefaultLanguage;

            var ops = await _api.GetOperatorsAsync();
            Operators.Clear();
            foreach (var op in ops.Where(o => o.IsActive))
                Operators.Add(op);
            SelectedOperator = Operators.FirstOrDefault();
            OnPropertyChanged(nameof(HeaderContactLine));
        }
        catch (Exception ex)
        {
            FeedbackMessage = ex.Message;
        }
    }

    private void AutoDetectOperator(string mobile)
    {
        var digits = Regex.Replace(mobile, @"\D", "");
        if (digits.StartsWith("880") && digits.Length >= 5)
            digits = "0" + digits[3..];
        if (digits.Length < 3) return;

        var prefix = digits[..3];
        var matched = Operators.FirstOrDefault(o =>
            o.DefaultPrefixes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Contains(prefix));

        if (matched != null)
            SelectedOperator = matched;
    }

    private void HandleSendValidation()
    {
        var cleanMobile = Regex.Replace(MobileNumber, @"\D", "");
        if (!Regex.IsMatch(cleanMobile, @"^01[3-9]\d{8}$"))
        {
            FeedbackMessage = Loc.CurrentLanguage == "bn"
                ? "সঠিক ১১ ডিজিটের বাংলাদেশী মোবাইল নম্বর দিন (01XXXXXXXXX)।"
                : "Enter a valid 11-digit Bangladesh mobile number (01XXXXXXXXX).";
            return;
        }

        if (SelectedOperator == null)
        {
            FeedbackMessage = "Select an operator (GP, Robi, Banglalink, Airtel, or Teletalk).";
            return;
        }

        if (!decimal.TryParse(AmountText, out var amount) || amount <= 0)
        {
            FeedbackMessage = Loc.CurrentLanguage == "bn"
                ? "সঠিক রিচার্জের পরিমাণ লিখুন।"
                : "Enter a valid recharge amount in BDT.";
            return;
        }

        var min = IsPrepaid ? SelectedOperator.MinPrepaidAmount : SelectedOperator.MinPostpaidAmount;
        var max = IsPrepaid ? SelectedOperator.MaxPrepaidAmount : SelectedOperator.MaxPostpaidAmount;
        if (amount < min || amount > max)
        {
            FeedbackMessage = $"Amount for {SelectedOperator.Code} must be between ৳{min:0.##} and ৳{max:0.##}.";
            return;
        }

        FeedbackMessage = Loc.CurrentLanguage == "bn"
            ? $"ভ্যালিডেশন সম্পন্ন ({SelectedOperator.BanglaName} - {cleanMobile}, ৳{amount:0.##} x {SelectedMultiplier})। লাইভ রিচার্জ ইঞ্জিন ফেজ ৩-এ সক্রিয় হবে।"
            : $"Validated ({SelectedOperator.Name} - {cleanMobile}, ৳{amount:0.##} x {SelectedMultiplier}). Recharge engine activates in Phase 3.";
    }

    private void ShowOperatorLimits()
    {
        if (SelectedOperator == null) return;
        FeedbackMessage = $"{SelectedOperator.Name} ({SelectedOperator.Code}) | Pre-Paid: ৳{SelectedOperator.MinPrepaidAmount:0.##}-৳{SelectedOperator.MaxPrepaidAmount:0.##} | Post-Paid: ৳{SelectedOperator.MinPostpaidAmount:0.##}-৳{SelectedOperator.MaxPostpaidAmount:0.##}";
    }

    public async Task RefreshHealthAsync()
    {
        var health = await _api.GetHealthAsync();
        LastUpdateText = DateTime.Now.ToString("hh:mm:ss tt dd/MM/yy");
        if (health == null)
        {
            IsApiConnected = false;
            IsDbConnected = false;
            ProviderMode = "Offline";
        }
        else
        {
            IsApiConnected = true;
            IsDbConnected = health.DatabaseConnected;
            ProviderMode = health.ProviderMode;
        }
    }

    private async Task LogoutAsync()
    {
        _clockTimer.Stop();
        await _api.LogoutAsync();
        LoggedOut?.Invoke();
    }
}

public sealed class RelayCommand<T> : System.Windows.Input.ICommand
{
    private readonly Action<T?> _execute;
    public RelayCommand(Action<T?> execute) => _execute = execute;
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute(parameter is T val ? val : default);
}
