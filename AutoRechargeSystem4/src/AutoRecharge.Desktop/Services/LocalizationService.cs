using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AutoRecharge.Desktop.Services;

public sealed class LocalizationService : INotifyPropertyChanged
{
    private string _currentLanguage = "en";

    private static readonly Dictionary<string, (string En, string Bn)> Strings = new()
    {
        ["AppTitle"] = ("Auto Recharge System 4.0", "অটো রিচার্জ সিস্টেম ৪.০"),
        ["LoginTitle"] = ("System Login - Auto Recharge 4.0", "সিস্টেম লগইন - অটো রিচার্জ ৪.০"),
        ["SetupAdminTitle"] = ("First-Time Master Admin Setup", "প্রথমবার মাস্টার অ্যাডমিন সেটআপ"),
        ["Username"] = ("Username", "ইউজারনেম"),
        ["Password"] = ("Password", "পাসওয়ার্ড"),
        ["FullName"] = ("Full Name", "পূর্ণ নাম"),
        ["Email"] = ("Email", "ইমেইল"),
        ["PhoneNumber"] = ("Phone Number", "মোবাইল নম্বর"),
        ["LoginBtn"] = ("Sign In", "লগইন করুন"),
        ["CreateAdminBtn"] = ("Create Master Admin", "মাস্টার অ্যাডমিন তৈরি করুন"),
        ["LanguageToggle"] = ("বাংলা", "English"),
        ["MainView"] = ("Main View", "মেইন ভিউ"),
        ["UsersNav"] = ("Users & Roles", "ইউজার ও রোল"),
        ["SettingsNav"] = ("Settings", "সেটিংস"),
        ["Logout"] = ("Logout", "লগআউট"),
        ["Prepaid"] = ("Pre-Paid", "প্রিপেইড"),
        ["Postpaid"] = ("Post-Paid", "পোস্টপেইড"),
        ["MobileNumber"] = ("Mobile No.", "মোবাইল নম্বর"),
        ["AmountTaka"] = ("Taka", "টাকা"),
        ["LastUpdate"] = ("Last Update:", "সর্বশেষ আপডেট:"),
        ["Operator"] = ("Operator (MNO)", "অপারেটর (MNO)"),
        ["AutoDetectHint"] = ("Auto-detected from prefix (manual override allowed)", "প্রিফিক্স থেকে স্বয়ংক্রিয় নির্ধারিত (ম্যানুয়াল পরিবর্তনযোগ্য)"),
        ["SendBtn"] = ("SEND", "SEND"),
        ["OfferBtn"] = ("Offer", "অফার"),
        ["CloseBtn"] = ("Close", "বন্ধ"),
        ["TransactionHistory"] = ("Transaction History", "লেনদেনের ইতিহাস"),
        ["ColIdNumber"] = ("ID No.", "আইডি নং"),
        ["ColMobile"] = ("Number", "নম্বর"),
        ["ColAmount"] = ("Amount", "টাকা"),
        ["ColStatus"] = ("Status", "অবস্থা"),
        ["ColTime"] = ("Time", "সময়"),
        ["ColType"] = ("Type", "ধরন"),
        ["ColTxId"] = ("Transaction ID", "ট্রানজেকশন আইডি"),
        ["ColMno"] = ("MNO", "MNO"),
        ["SearchPlaceholder"] = ("Search mobile or Transaction ID...", "মোবাইল বা ট্রানজেকশন আইডি খুঁজুন..."),
        ["Refresh"] = ("Refresh", "রিফ্রেশ"),
        ["DbStatus"] = ("Database:", "ডাটাবেস:"),
        ["ApiStatus"] = ("API:", "এপিআই:"),
        ["ProviderStatus"] = ("Provider:", "প্রোভাইডার:"),
        ["CurrentUser"] = ("User:", "ইউজার:"),
        ["Connected"] = ("Connected", "সংযুক্ত"),
        ["Disconnected"] = ("Disconnected", "বিচ্ছিন্ন"),
        ["UserManagementTitle"] = ("User & Role Management (Admin)", "ইউজার ও রোল ব্যবস্থাপনা (অ্যাডমিন)"),
        ["Role"] = ("Role", "রোল"),
        ["Active"] = ("Active", "সক্রিয়"),
        ["CreateUser"] = ("Create User", "নতুন ইউজার তৈরি"),
        ["SaveChanges"] = ("Save Changes", "পরিবর্তন সংরক্ষণ"),
        ["ResetPassword"] = ("Reset Password", "পাসওয়ার্ড রিসেট"),
        ["SettingsTitle"] = ("System & Recharge API Configuration", "সিস্টেম ও রিচার্জ এপিআই কনফিগারেশন"),
        ["BusinessSettings"] = ("Business & Recharge Limits", "ব্যবসা ও রিচার্জ সীমা"),
        ["BusinessName"] = ("Business Name", "প্রতিষ্ঠানের নাম"),
        ["DefaultLanguage"] = ("Default Language", "ডিফল্ট ভাষা"),
        ["MinAmount"] = ("Min Recharge (BDT)", "সর্বনিম্ন রিচার্জ (৳)"),
        ["MaxAmount"] = ("Max Recharge (BDT)", "সর্বোচ্চ রিচার্জ (৳)"),
        ["ProviderConfig"] = ("Recharge API Provider Configuration (Backend Encrypted)", "রিচার্জ এপিআই প্রোভাইডার কনফিগারেশন"),
        ["ProviderName"] = ("Provider Name", "প্রোভাইডারের নাম"),
        ["SandboxMode"] = ("Sandbox / Test Mode (Disable only when live API docs are integrated)", "স্যান্ডবক্স / টেস্ট মোড"),
        ["BaseUrl"] = ("API Base URL", "এপিআই বেস ইউআরএল"),
        ["AuthType"] = ("Authentication Type", "অথেনটিকেশন ধরন"),
        ["ApiKey"] = ("API Key / Token (Leave blank to keep existing)", "এপিআই কী / টোকেন"),
        ["ApiSecret"] = ("API Secret (Leave blank to keep existing)", "এপিআই সিক্রেট"),
        ["RechargeEndpoint"] = ("Recharge Endpoint", "রিচার্জ এন্ডপয়েন্ট"),
        ["BalanceEndpoint"] = ("Balance Endpoint", "ব্যালেন্স এন্ডপয়েন্ট"),
        ["StatusEndpoint"] = ("Status Endpoint", "স্ট্যাটাস এন্ডপয়েন্ট"),
        ["CallbackUrl"] = ("Callback / Webhook URL", "কলব্যাক / ওয়েবহুক ইউআরএল"),
        ["TimeoutSeconds"] = ("Timeout (Seconds)", "টাইমআউট (সেকেন্ড)"),
        ["SaveSettings"] = ("Save Business Settings", "সেটিংস সংরক্ষণ"),
        ["SaveProvider"] = ("Save Provider Configuration", "প্রোভাইডার কনফিগারেশন সংরক্ষণ")
    };

    public string CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            var normalized = value == "bn" ? "bn" : "en";
            if (_currentLanguage == normalized) return;
            _currentLanguage = normalized;
            OnPropertyChanged(nameof(CurrentLanguage));
            OnPropertyChanged("Item[]");
        }
    }

    public string this[string key]
    {
        get
        {
            if (!Strings.TryGetValue(key, out var pair)) return key;
            return _currentLanguage == "bn" ? pair.Bn : pair.En;
        }
    }

    public void ToggleLanguage() => CurrentLanguage = _currentLanguage == "en" ? "bn" : "en";

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
