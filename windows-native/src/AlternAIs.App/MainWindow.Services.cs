using AlternAIs.App.Ui;
using AlternAIs.Domain.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AlternAIs.App;

/// <summary>Cambio rápido de IA: botón al comienzo de la barra de cuentas y fila de IAs en la pantalla «sin cuentas».</summary>
public sealed partial class MainWindow
{
    private readonly StackPanel _emptyServices = new()
    {
        Orientation = Orientation.Horizontal, Spacing = 8,
        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
        Margin = new Thickness(24, 130, 24, 0), Visibility = Visibility.Collapsed
    };

    private string ServiceMenuText(AiService svc)
    {
        var n = _svc.State.Bucket(svc).Accounts.Count;
        return n > 0 ? $"{svc.Label()}  ({n})" : svc.Label();
    }

    /// <summary>Botón fijo con el logo de la IA actual: un clic abre la lista para cambiar (sin pasar por Ajustes).</summary>
    private Button AiSwitchButton(Palette pal, Windows.UI.Color accent)
    {
        var current = _svc.State.Service;
        var btn = new Button
        {
            Content = AiLogos.Create(current, 40, accent),
            Width = 48, Height = 48, Padding = new Thickness(0), Margin = new Thickness(4),
            Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent),
            BorderThickness = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Center
        };
        ToolTipService.SetToolTip(btn, "IA: " + current.Label() + " — clic para cambiar de IA");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(btn, "IA actual: " + current.Label() + ". Cambiar de IA");
        var menu = new MenuFlyout();
        foreach (var svc in Enum.GetValues<AiService>())
        {
            var target = svc;
            var item = new ToggleMenuFlyoutItem { Text = ServiceMenuText(svc), IsChecked = svc == current };
            item.Click += (_, _) => _svc.SetService(target);
            menu.Items.Add(item);
        }
        btn.Flyout = menu;
        return btn;
    }

    /// <summary>Un círculo con logo por IA bajo el mensaje «Todavía no hay cuentas»: se puede volver a Claude sin agregar nada.</summary>
    private void RenderEmptyServices(Palette pal)
    {
        _emptyServices.Children.Clear();
        var accent = Accent;
        foreach (var svc in Enum.GetValues<AiService>())
        {
            var target = svc;
            var on = svc == _svc.State.Service;
            var cell = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center };
            cell.Children.Add(AiLogos.Create(svc, 52, on ? accent : null));
            cell.Children.Add(new TextBlock
            {
                Text = svc.Label(), FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = Palette.Brush(pal.OnSurface)
            });
            var b = new Button
            {
                Content = cell, Padding = new Thickness(6),
                Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent), BorderThickness = new Thickness(0)
            };
            ToolTipService.SetToolTip(b, svc.Label());
            b.Click += (_, _) => _svc.SetService(target);
            _emptyServices.Children.Add(b);
        }
    }
}
