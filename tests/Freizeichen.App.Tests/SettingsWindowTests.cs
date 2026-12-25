using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Freizeichen.App.Views;
using Freizeichen.AppLogic.Tests;
using Freizeichen.AppLogic.ViewModels;
using Freizeichen.Domain;
using Freizeichen.Modem;

namespace Freizeichen.App.Tests;

public sealed class SettingsWindowTests
{
    // A 1920 x 1080 laptop at 150 % is 720 high; a taskbar and the title bar take 80 of that. The
    // window does not scroll, so it has to fit with an error in it as well.
    private const double SmallScreen = 640;

    private readonly FakeDialer _dialer = new();
    private readonly FakeRegistration _registration = new();
    private readonly FakeSettingsStore _store = new(DialSettings.Default with { PortName = "COM7" });

    private SettingsWindow Open()
    {
        var window = new SettingsWindow
        {
            DataContext = new SettingsViewModel(_store, _dialer, () => ["COM3", "COM7"], _registration),
        };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    [AvaloniaFact]
    public void Settings_window_is_titled_with_the_app_name()
    {
        Assert.Equal("Freizeichen", Open().Title);
    }

    [AvaloniaFact]
    public void Shows_the_stored_port_and_dialling_rules()
    {
        var window = Open();

        Assert.Equal("COM7", window.FindControl<ComboBox>("PortBox")?.SelectedItem);
        Assert.Equal("49", window.FindControl<TextBox>("CountryCodeBox")?.Text);
        Assert.Equal(string.Empty, window.FindControl<TextBox>("PrefixBox")?.Text);
    }

    [AvaloniaFact]
    public void Test_connection_probes_the_phone_without_calling()
    {
        var window = Open();

        window.Click("TestConnectionButton");

        Assert.Equal(["COM7"], _dialer.Probed);
        Assert.Empty(_dialer.Dialled);
    }

    [AvaloniaFact]
    public void Save_stores_what_is_shown()
    {
        var window = Open();
        window.FindControl<TextBox>("PrefixBox")!.Text = "0";

        window.Click("SaveButton");

        Assert.Equal("0", _store.Stored.OutsideLinePrefix);
    }

    [AvaloniaFact]
    public void Says_whether_freizeichen_opens_tel_links()
    {
        var window = Open();
        Assert.True(window.FindControl<TextBlock>("NotDefaultText")?.IsVisible);

        window.Click("MakeDefaultButton");

        Assert.True(window.FindControl<TextBlock>("IsDefaultText")?.IsVisible);
        Assert.False(window.FindControl<TextBlock>("NotDefaultText")?.IsVisible);
    }

    // Some screen readers spell out a word in capitals, so the name stays in normal case.
    [AvaloniaFact]
    public void Buttons_are_upper_case_and_read_out_in_normal_case()
    {
        var buttons = Open().GetLogicalDescendants().OfType<Button>().ToList();

        Assert.NotEmpty(buttons);
        Assert.All(buttons, button =>
        {
            var label = Assert.IsType<string>(button.Content);
            var name = AutomationProperties.GetName(button);
            Assert.Equal(label.ToUpperInvariant(), label);
            Assert.Equal(label, name, ignoreCase: true);
            Assert.NotEqual(label, name);
        });
    }

    [AvaloniaFact]
    public void Shows_its_own_icon_and_who_makes_it()
    {
        var window = Open();

        Assert.NotNull(window.FindControl<Image>("AppIcon")?.Source);
        Assert.NotNull(window.FindControl<Image>("BrandHelmet")?.Source);
        Assert.Equal("Ein Projekt von CodeForFire", window.FindControl<TextBlock>("BrandText")?.Text);
    }

    [AvaloniaTheory]
    [InlineData("AppIcon")]
    [InlineData("BrandHelmet")]
    public void Its_pictures_are_skipped_by_a_screen_reader(string name)
    {
        var picture = Open().FindControl<Image>(name);

        Assert.NotNull(picture);
        Assert.Equal(AccessibilityView.Raw, AutomationProperties.GetAccessibilityView(picture));
    }

    [AvaloniaFact]
    public void Fits_a_small_laptop_screen()
    {
        _dialer.Result = DialResult.Answered;
        var window = Open();

        window.Click("TestConnectionButton");

        Assert.Equal("Telefon antwortet. Alles bereit.", window.FindControl<TextBlock>("StatusText")?.Text);
        Assert.InRange(window.ClientSize.Height, 1, SmallScreen);
    }

    [AvaloniaFact]
    public void The_brand_line_stays_inside_the_window_below_a_long_error()
    {
        _dialer.Result = DialResult.NoResponse;
        var window = Open();
        var status = window.FindControl<TextBlock>("StatusText")!;

        window.Click("TestConnectionButton");
        window.UpdateLayout();

        var brand = window.FindControl<TextBlock>("BrandText");
        Assert.NotNull(brand);
        Assert.True(status.Bounds.Height > 30, "The error is expected to wrap.");
        var top = brand.TranslatePoint(default, window)!.Value.Y;
        Assert.True(top >= status.TranslatePoint(new Point(0, status.Bounds.Height), window)!.Value.Y);
        Assert.InRange(top + brand.Bounds.Height, 1, window.ClientSize.Height);
        Assert.InRange(window.ClientSize.Height, 1, SmallScreen);
    }
}
