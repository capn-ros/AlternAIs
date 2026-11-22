using AlternAIs.Domain.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace AlternAIs.App.Ui;

/// <summary>
/// Logos simplificados de cada IA (disco del color de la marca con el símbolo en blanco), dibujados con trazos y sin
/// imágenes. Son aproximaciones, no los logos oficiales. Mismo dibujo que en Android (cuadro de 40 × 40).
/// </summary>
internal static class AiLogos
{
    private const string Ns = "xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'";
    private const string Round = "StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round'";

    private static string Bg(AiService s) => s switch
    {
        AiService.Claude => "#D97757",
        AiService.ChatGpt => "#10A37F",
        AiService.Gemini => "#FFFFFF",
        AiService.Grok => "#000000",
        AiService.DeepSeek => "#4D6BFE",
        _ => "#F26207"
    };

    private static string Glyph(AiService s) => s switch
    {
        AiService.Claude =>
            $"<Path Stroke='White' StrokeThickness='3' {Round} Data='M20,8 L20,13 M20,27 L20,32 M8,20 L13,20 M27,20 L32,20 M11.5,11.5 L15,15 M25,25 L28.5,28.5 M28.5,11.5 L25,15 M15,25 L11.5,28.5'/>",
        AiService.ChatGpt =>
            $"<Path Stroke='White' StrokeThickness='2.5' {Round} Data='M20,7 L31.3,13.5 L31.3,26.5 L20,33 L8.7,26.5 L8.7,13.5 Z'/>" +
            $"<Path Stroke='White' StrokeThickness='2' {Round} Data='M20,14 L25.5,17 L25.5,23 L20,26 L14.5,23 L14.5,17 Z'/>",
        AiService.Gemini =>
            "<Path Data='M20,6 C20,14 24,20 34,20 C24,20 20,26 20,34 C20,26 16,20 6,20 C16,20 20,14 20,6 Z'><Path.Fill>" +
            "<LinearGradientBrush StartPoint='0,0' EndPoint='1,1'><GradientStop Color='#4285F4' Offset='0'/>" +
            "<GradientStop Color='#9B72CB' Offset='0.5'/><GradientStop Color='#D96570' Offset='1'/></LinearGradientBrush></Path.Fill></Path>",
        AiService.Grok =>
            $"<Ellipse Canvas.Left='9.5' Canvas.Top='9.5' Width='21' Height='21' Stroke='White' StrokeThickness='3'/>" +
            $"<Path Stroke='White' StrokeThickness='3' {Round} Data='M9,33 L31,7'/>",
        AiService.DeepSeek =>
            "<Path Fill='White' Data='M7,22 C7,14 14,10 22,12 C27,13 30,16 33,15 C32,19 33,22 31,25 C28,30 20,31 14,29 C10,28 7,26 7,22 Z'/>" +
            "<Ellipse Canvas.Left='23.4' Canvas.Top='15.4' Width='3.2' Height='3.2' Fill='#4D6BFE'/>",
        _ =>
            "<Rectangle Canvas.Left='9' Canvas.Top='8' Width='13' Height='8' RadiusX='2.5' RadiusY='2.5' Fill='White'/>" +
            "<Rectangle Canvas.Left='9' Canvas.Top='16.5' Width='22' Height='8' RadiusX='2.5' RadiusY='2.5' Fill='White'/>" +
            "<Rectangle Canvas.Left='9' Canvas.Top='25' Width='13' Height='8' RadiusX='2.5' RadiusY='2.5' Fill='White'/>"
    };

    /// <summary>Círculo con el logo de [svc] de [size] px; con [ring] lleva un anillo del color de la cuenta activa.</summary>
    public static FrameworkElement Create(AiService svc, double size, Color? ring)
    {
        var canvas = (UIElement)XamlReader.Load(
            $"<Canvas {Ns} Width='40' Height='40'><Ellipse Width='40' Height='40' Fill='{Bg(svc)}'/>{Glyph(svc)}</Canvas>");
        var inset = ring is null ? 0 : 5;
        var grid = new Grid { Width = size, Height = size };
        if (ring is { } c)
            grid.Children.Add(new Ellipse { Stroke = new SolidColorBrush(c), StrokeThickness = 2, Margin = new Thickness(1) });
        grid.Children.Add(new Viewbox
        {
            Width = size - inset * 2, Height = size - inset * 2, Child = canvas,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        });
        return grid;
    }
}
