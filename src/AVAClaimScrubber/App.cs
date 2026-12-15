using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace AVAClaimScrubber;

public sealed class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        RequestedThemeVariant = ThemeVariant.Dark;
        // Denser trees and lists than Fluent's defaults: a batch can have hundreds of claims.
        Styles.Add(new Style(x => x.OfType<TreeViewItem>()) { Setters = { new Setter(TreeViewItem.MinHeightProperty, 26.0) } });
        Styles.Add(new Style(x => x.OfType<ListBoxItem>()) { Setters = { new Setter(ListBoxItem.PaddingProperty, new Thickness(10, 4)), new Setter(ListBoxItem.MinHeightProperty, 26.0) } });
        // Every window (the main one, every dialog, the chat's) wears the program's icon, so a new one does too.
        Styles.Add(new Style(x => x.Is<Window>()) { Setters = { new Setter(Window.IconProperty, Icon) } });
    }

    /// <summary>The program's icon (Assets/Icon/AppIcon.ico, made by make-icons.sh beside it).</summary>
    internal static WindowIcon Icon => new(AssetLoader.Open(new Uri("avares://AVAClaimScrubber/Assets/Icon/AppIcon.ico")));

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // AVAClaimScrubber [files…] [--real | --deidentify]: opens and checks the files; the flags say what AI agents see.
            var args = desktop.Args ?? [];
            desktop.MainWindow = new MainWindow(args.Where(a => !a.StartsWith("--", StringComparison.Ordinal)))
            {
                RealFromCommandLine = args.Contains("--real"),
                ForceDeidentify = args.Contains("--deidentify"),
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
