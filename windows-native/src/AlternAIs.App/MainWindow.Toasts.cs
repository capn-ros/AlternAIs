using System.Diagnostics;
using AlternAIs.App.Ui;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using Microsoft.Windows.AppNotifications;

namespace AlternAIs.App;

/// <summary>
/// Avisos propios dentro de la ventana (descargas terminadas): chicos, arriba a la derecha, se cierran solos a los
/// pocos segundos, un clic en uno lo cierra, y un botón los borra todos (y también limpia los avisos de Windows).
/// Reemplazan al cartel de descargas de WebView2, que no se cerraba solo.
/// </summary>
public sealed partial class MainWindow
{
    private const int ToastMillis = 4500;
    private readonly StackPanel _toastHost = new() { Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 8, 12, 0) };
    private readonly Button _toastClear = new()
    {
        Content = "Borrar todos", FontSize = 12, Padding = new Thickness(10, 4, 10, 4), HorizontalAlignment = HorizontalAlignment.Right,
        CornerRadius = new CornerRadius(12), Visibility = Visibility.Collapsed
    };
    private bool _toastsReady;

    private void SetupToasts()
    {
        if (_toastsReady) return;
        _toastsReady = true;
        _toastClear.Click += (_, _) => ClearToasts();
        _toastHost.Children.Add(_toastClear);
        Grid.SetRow(_toastHost, 1);
        Canvas.SetZIndex(_toastHost, 50);
        Root.Children.Add(_toastHost);
    }

    /// <summary>Muestra un aviso; <paramref name="onClick"/> se ejecuta al tocarlo (además de cerrarlo).</summary>
    private void ShowToast(string text, Action? onClick = null)
    {
        SetupToasts();
        var pal = CurrentPalette;
        var label = new TextBlock { Text = text, FontSize = 13, TextWrapping = TextWrapping.Wrap, MaxWidth = 320, Foreground = Palette.Brush(pal.OnSurface) };
        var card = new Border
        {
            Child = label, Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(10),
            Background = Palette.Brush(pal.Stripe), BorderBrush = Palette.Brush(Accent), BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Right
        };
        card.Tapped += (_, _) =>
        {
            RemoveToast(card);
            onClick?.Invoke();
        };
        _toastHost.Children.Insert(_toastHost.Children.Count - 1, card);
        UpdateToastClear();
        DispatcherQueue.TryEnqueue(async () =>
        {
            await Task.Delay(ToastMillis);
            RemoveToast(card);
        });
    }

    private void RemoveToast(Border card)
    {
        _toastHost.Children.Remove(card);
        UpdateToastClear();
    }

    private void UpdateToastClear() =>
        _toastClear.Visibility = _toastHost.Children.Count > 1 ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>Borra todos los avisos de la ventana y los de Windows que esta app dejó en el centro de notificaciones.</summary>
    private void ClearToasts()
    {
        foreach (var c in _toastHost.Children.OfType<Border>().ToList()) _toastHost.Children.Remove(c);
        UpdateToastClear();
        try { _ = AppNotificationManager.Default.RemoveAllAsync(); } catch (Exception) { }
    }

    /// <summary>Sigue una descarga: sin el cartel de WebView2, y al terminar avisa (tocar el aviso la muestra en el Explorador).</summary>
    private void WatchDownload(CoreWebView2DownloadOperation op)
    {
        op.StateChanged += (_, _) =>
        {
            var path = op.ResultFilePath;
            if (op.State == CoreWebView2DownloadState.Completed)
            {
                var name = Path.GetFileName(path);
                ShowToast("Descargado: " + name, () =>
                {
                    try { Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true }); } catch (Exception) { }
                });
                if (_fxList is not null && _panel == SidePanel.Files) RefreshExplorer();
            }
            else if (op.State == CoreWebView2DownloadState.Interrupted)
            {
                ShowToast("No se pudo descargar " + Path.GetFileName(path));
            }
        };
    }

    // ---------------------------------------------------------------- Explorador: se actualiza solo

    private System.IO.FileSystemWatcher? _fxWatcher;
    private int _fxWatchToken;

    /// <summary>Vigila la carpeta abierta: si aparece, desaparece o cambia de nombre algo, la lista se refresca sola.</summary>
    private void WatchExplorerFolder()
    {
        try
        {
            if (_fxArchive is not null || !Directory.Exists(_fxDir))
            {
                if (_fxWatcher is not null) _fxWatcher.EnableRaisingEvents = false;
                return;
            }
            if (_fxWatcher is null)
            {
                _fxWatcher = new System.IO.FileSystemWatcher { NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.Size };
                FileSystemEventHandler any = (_, _) => OnExplorerFolderChanged();
                _fxWatcher.Created += any;
                _fxWatcher.Deleted += any;
                _fxWatcher.Changed += any;
                _fxWatcher.Renamed += (_, _) => OnExplorerFolderChanged();
                _fxWatcher.Error += (_, _) => { };
            }
            if (!string.Equals(_fxWatcher.Path, _fxDir, StringComparison.OrdinalIgnoreCase))
            {
                _fxWatcher.EnableRaisingEvents = false;
                _fxWatcher.Path = _fxDir;
            }
            _fxWatcher.EnableRaisingEvents = true;
        }
        catch (Exception)
        {
            // Carpetas sin permiso o unidades que se fueron: queda el botón Actualizar.
        }
    }

    private void OnExplorerFolderChanged()
    {
        var token = Interlocked.Increment(ref _fxWatchToken);
        DispatcherQueue.TryEnqueue(async () =>
        {
            await Task.Delay(500); // junta ráfagas (una descarga escribe muchas veces)
            if (token != _fxWatchToken) return;
            if (_panel != SidePanel.Files || _fxList is null || _fxArchive is not null) return;
            if (_fxList.SelectedItems.Count > 0) return; // no pisar una selección en curso
            RefreshExplorer();
        });
    }
}
