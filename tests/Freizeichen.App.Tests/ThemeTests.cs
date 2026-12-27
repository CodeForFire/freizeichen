using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Freizeichen.App.Views;
using Freizeichen.AppLogic.Tests;
using Freizeichen.AppLogic.ViewModels;
using Freizeichen.Domain;
using Microsoft.Extensions.Time.Testing;

namespace Freizeichen.App.Tests;

// Freizeichen wears the CodeForFire brand (brand.json). A renamed resource or template part, or a
// font file that did not get embedded, falls back to Fluent's defaults without an error, so these
// pin what the eye would otherwise have to catch.
public sealed class ThemeTests
{
    [AvaloniaFact]
    public void Runs_dark()
    {
        Assert.Equal(ThemeVariant.Dark, Application.Current?.RequestedThemeVariant);
    }

    [AvaloniaTheory]
    [InlineData("AppBackgroundBrush")]
    [InlineData("SignalGradientBrush")]
    [InlineData("ErrorBrush")]
    [InlineData("ActiveBrush")]
    [InlineData("FocusBrush")]
    public void Resolves_the_brand_tokens(string key)
    {
        Assert.True(Application.Current!.TryGetResource(key, ThemeVariant.Dark, out var value), $"{key} is missing.");
        Assert.IsAssignableFrom<IBrush>(value);
    }

    [AvaloniaTheory]
    [InlineData("DisplayFont", "Oswald")]
    [InlineData("BodyFont", "Barlow")]
    [InlineData("MonoFont", "JetBrains Mono")]
    public void Embeds_the_brand_fonts(string key, string family)
    {
        Assert.True(Application.Current!.TryGetResource(key, ThemeVariant.Dark, out var value), $"{key} is missing.");
        var font = Assert.IsType<FontFamily>(value);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface(font), out var glyphs), $"{family} is not embedded.");
        Assert.Equal(family, glyphs.FamilyName);
    }

    [AvaloniaFact]
    public void The_primary_actions_are_signal_red()
    {
        var dial = new DialWindow { DataContext = new DialViewModel("tel:0891234567", DialSettings.Default with { PortName = "COM5" }, new FakeDialer()) };
        var settings = new SettingsWindow { DataContext = new SettingsViewModel(new FakeSettingsStore(DialSettings.Default), new FakeDialer(), () => [], new FakeRegistration()) };

        Assert.Contains("signal", dial.FindControl<Button>("DialButton")!.Classes);
        Assert.Contains("signal", settings.FindControl<Button>("SaveButton")!.Classes);
    }

    [AvaloniaFact]
    public void The_number_is_set_in_the_mono_font()
    {
        var dial = new DialWindow { DataContext = new DialViewModel("tel:0891234567", DialSettings.Default with { PortName = "COM5" }, new FakeDialer()) };

        Assert.Contains("metric", dial.FindControl<Control>("NumberText")!.Classes);
    }

    [AvaloniaTheory]
    [InlineData("BorderStrongColor", "#64707F")]
    [InlineData("TextMutedColor", "#8592A3")]
    [InlineData("SignalButtonColor", "#D63523")]
    public void Takes_its_colours_from_the_brand(string key, string expected)
    {
        Assert.True(Application.Current!.TryGetResource(key, ThemeVariant.Dark, out var value), $"{key} is missing.");
        Assert.Equal(Color.Parse(expected), value);
    }

    [AvaloniaFact]
    public void An_empty_field_shows_its_placeholder_in_the_muted_colour()
    {
        var field = OpenSettings().FindControl<TextBox>("PrefixBox")!;

        var placeholder = field.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Placeholder");
        AssertColor("#8592A3", placeholder.Foreground);
        Assert.Equal(1, placeholder.Opacity);

        // Hover and focus restyle the field, and must not bring Fluent's own colour back.
        var window = (Window)TopLevel.GetTopLevel(field)!;
        window.MouseMove(field.TranslatePoint(new Point(20, 10), window)!.Value);
        Assert.True(field.Focus());
        Dispatcher.UIThread.RunJobs();
        Assert.True(field.IsPointerOver);
        AssertColor("#8592A3", placeholder.Foreground);
    }

    [AvaloniaFact]
    public void An_empty_port_list_says_so_in_the_muted_colour()
    {
        var ports = OpenSettings().FindControl<ComboBox>("PortBox")!;

        var placeholder = ports.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Kein Port gefunden");
        AssertColor("#8592A3", placeholder.Foreground);
        Assert.Equal(1, placeholder.Opacity);
    }

    [AvaloniaFact]
    public void Typed_text_is_brighter_than_a_placeholder()
    {
        AssertColor("#EEF2F8", OpenSettings().FindControl<TextBox>("CountryCodeBox")!.Foreground);
    }

    [AvaloniaFact]
    public void Fields_have_an_edge_that_can_be_seen()
    {
        var settings = OpenSettings();

        AssertColor("#64707F", settings.FindControl<TextBox>("CountryCodeBox")!.BorderBrush);
        AssertColor("#64707F", settings.FindControl<ComboBox>("PortBox")!.BorderBrush);
    }

    // The button is disabled for the first second after a link arrives.
    [AvaloniaFact]
    public void The_red_button_is_the_brands_even_while_it_is_disabled()
    {
        var button = OpenDial().FindControl<Button>("DialButton")!;

        Assert.False(button.IsEffectivelyEnabled);
        var face = button.GetVisualDescendants().OfType<ContentPresenter>().Single(p => p.Name == "PART_ContentPresenter");
        var fill = Assert.IsAssignableFrom<ILinearGradientBrush>(face.Background);
        Assert.Equal(Color.Parse("#D63523"), fill.GradientStops[0].Color);
    }

    [AvaloniaTheory]
    [InlineData("SaveButton")]
    [InlineData("TestConnectionButton")]
    public void A_button_answers_the_mouse(string name)
    {
        var window = OpenSettings();
        var button = window.FindControl<Button>(name)!;
        var face = button.GetVisualDescendants().OfType<ContentPresenter>().Single(p => p.Name == "PART_ContentPresenter");
        var before = face.Background;

        window.MouseMove(button.TranslatePoint(new Point(10, 10), window)!.Value);
        Dispatcher.UIThread.RunJobs();

        Assert.True(button.IsPointerOver);
        Assert.NotSame(before, face.Background);
    }

    [AvaloniaFact]
    public void Section_titles_are_no_smaller_than_the_brand_allows()
    {
        var titles = new Window[] { OpenDial(), OpenSettings() }
            .SelectMany(w => w.GetLogicalDescendants().OfType<TextBlock>())
            .Where(t => t.Classes.Contains("overline"))
            .ToList();

        Assert.NotEmpty(titles);
        Assert.All(titles, t => Assert.Equal(12, t.FontSize));
    }

    private static void AssertColor(string expected, IBrush? actual) =>
        Assert.Equal(Color.Parse(expected), Assert.IsAssignableFrom<ISolidColorBrush>(actual).Color);

    private static DialWindow OpenDial()
    {
        var settings = DialSettings.Default with { PortName = "COM5" };
        return Show(new DialWindow { DataContext = new DialViewModel("tel:0891234567", settings, new FakeDialer(), new FakeTimeProvider()) });
    }

    private static SettingsWindow OpenSettings() =>
        Show(new SettingsWindow { DataContext = new SettingsViewModel(new FakeSettingsStore(DialSettings.Default), new FakeDialer(), () => [], new FakeRegistration()) });

    private static T Show<T>(T window)
        where T : Window
    {
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }
}
