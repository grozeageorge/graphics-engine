using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace graphics_engine.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class MainWindowTests
{
    [Test]
    public void ExampleSelector_MatchesTransformButtonColorsAndHighlightsSelectionBlue()
    {
        var window = new MainWindow();
        var selector = (ComboBox)window.FindName("ExampleSelector")!;
        var viewButton = (Button)window.FindName("BtnView")!;

        Assert.That(((SolidColorBrush)selector.Background).Color,
            Is.EqualTo(((SolidColorBrush)viewButton.Background).Color));
        Assert.That(((SolidColorBrush)selector.BorderBrush).Color,
            Is.EqualTo(((SolidColorBrush)viewButton.BorderBrush).Color));
        Assert.That(((SolidColorBrush)selector.Foreground).Color, Is.EqualTo(Color.FromRgb(0xE0, 0xE0, 0xE0)));
        var itemStyle = selector.ItemContainerStyle;
        Assert.That(itemStyle, Is.Not.Null);
        Assert.That(itemStyle!.Setters.OfType<Setter>().Any(setter =>
            setter.Property == Control.BackgroundProperty &&
            setter.Value is SolidColorBrush background &&
            background.Color == Color.FromRgb(0x2A, 0x2A, 0x2A)), Is.True);
        Assert.That(itemStyle.Setters.OfType<Setter>().Any(setter =>
            setter.Property == Control.ForegroundProperty &&
            setter.Value is SolidColorBrush foreground &&
            foreground.Color == Color.FromRgb(0xE0, 0xE0, 0xE0)), Is.True);

        var selectedTrigger = itemStyle.Triggers.OfType<Trigger>().Single(trigger =>
            trigger.Property == ComboBoxItem.IsSelectedProperty);
        Assert.That(selectedTrigger.Setters.OfType<Setter>().Any(setter =>
            setter.Property == Control.BackgroundProperty &&
            setter.Value is SolidColorBrush background &&
            background.Color == Color.FromRgb(0x00, 0x7A, 0xCC)), Is.True);
    }

    [Test]
    public void Buttons_HighlightOnHoverAndShortcutsUseArrowKeysAndUniformScaleTerm()
    {
        var window = new MainWindow();
        var buttonStyle = (Style)window.Resources[typeof(Button)];
        var template = (ControlTemplate)buttonStyle.Setters.OfType<Setter>()
            .Single(setter => setter.Property == Control.TemplateProperty).Value;
        var hoverTrigger = template.Triggers.OfType<Trigger>().Single(trigger =>
            trigger.Property == UIElement.IsMouseOverProperty);
        var hoverBackground = hoverTrigger.Setters.OfType<Setter>().Single(setter =>
            setter.Property == Border.BackgroundProperty);

        Assert.That(((SolidColorBrush)hoverBackground.Value).Color,
            Is.EqualTo(Color.FromRgb(0x40, 0x40, 0x40)));

        var controls = (Expander)window.FindName("ControlsExpander")!;
        var shortcuts = ((StackPanel)controls.Content).Children.OfType<TextBlock>()
            .Select(textBlock => textBlock.Text).ToArray();
        Assert.That(shortcuts.Any(text => text.Contains("PgUp", StringComparison.OrdinalIgnoreCase) ||
                                          text.Contains("PgDn", StringComparison.OrdinalIgnoreCase)), Is.False);
        Assert.That(shortcuts.Any(text => text.Contains("Pan (X/Y): Arrow keys", StringComparison.Ordinal)), Is.True);
        Assert.That(shortcuts.Any(text => text.Contains("Rotate (X/Y): Shift + arrows", StringComparison.Ordinal)), Is.True);
        Assert.That(shortcuts.Any(text => text.Contains("Scale (X/Y): Ctrl + arrows", StringComparison.Ordinal)), Is.True);
        Assert.That(shortcuts.Any(text => text.Contains(
            "Z axis (Up/Down): Alt = pan; Alt + Shift = rotate; Alt + Ctrl = scale", StringComparison.Ordinal)), Is.True);
        Assert.That(shortcuts.Any(text => text.Contains("Uniform Scale", StringComparison.Ordinal)), Is.False);
    }

    [Test]
    public void EllipsoidSegments_UsesTwentyFiveAsDefault()
    {
        var window = new MainWindow();
        var resolutionSlider = (Slider)window.FindName("EllipsoidResolutionSlider")!;
        var resolutionText = (TextBlock)window.FindName("EllipsoidResolutionText")!;
        var resolutionLabel = (TextBlock)((StackPanel)window.FindName("EllipsoidResolutionPanel")!).Children[0];

        Assert.That(resolutionLabel.Text, Is.EqualTo("SEGMENTS"));
        Assert.That(resolutionSlider.Minimum, Is.EqualTo(20));
        Assert.That(resolutionSlider.Maximum, Is.EqualTo(100));
        Assert.That(resolutionSlider.Value, Is.EqualTo(25));
        Assert.That(resolutionText.Text, Is.EqualTo("25"));
        Assert.That(resolutionSlider.Focusable, Is.False);
        Assert.That(resolutionSlider.IsTabStop, Is.False);
        Assert.That(resolutionSlider.IsMoveToPointEnabled, Is.True);
    }

    [TestCase(WireframeExample.Helix, 20)]
    [TestCase(WireframeExample.Spiral, 20)]
    [TestCase(WireframeExample.Ellipsoid, 840)]
    [TestCase(WireframeExample.Saddle, 840)]
    public void ChangingSegments_RebuildsSelectedExample(WireframeExample example, int expectedEdges)
    {
        var window = new MainWindow();
        var viewport = (EngineViewport)window.FindName("Viewport")!;
        var selector = (ComboBox)window.FindName("ExampleSelector")!;
        var resolutionSlider = (Slider)window.FindName("EllipsoidResolutionSlider")!;

        viewport.Width = 800;
        viewport.Height = 600;
        selector.SelectedItem = WireframeExample.House;
        selector.SelectedItem = example;
        resolutionSlider.Value = 20;

        Assert.That(viewport.Scene, Is.Not.Null);
        var scene = viewport.Scene!;
        Assert.That(scene.Edges.Count, Is.EqualTo(expectedEdges));
        scene.Translate(35f, -20f, 18f);
        scene.RotateOx(23f);
        scene.RotateOy(-14f);
        scene.Scale(1.2f, 0.8f, 1.1f);
        var transformedCentroid = scene.Centroid;

        resolutionSlider.Value = 21;

        Assert.That(viewport.Scene, Is.SameAs(scene));
        Assert.That(scene.Edges.Count, Is.EqualTo(example is WireframeExample.Helix or WireframeExample.Spiral
            ? 21
            : 924));
        Assert.That(scene.Centroid.X, Is.EqualTo(transformedCentroid.X).Within(1e-3f));
        Assert.That(scene.Centroid.Y, Is.EqualTo(transformedCentroid.Y).Within(1e-3f));
        Assert.That(scene.Centroid.Z, Is.EqualTo(transformedCentroid.Z).Within(1e-3f));
    }

    [Test]
    public void SegmentsControl_IsHiddenOnlyForHouse()
    {
        var window = new MainWindow();
        var selector = (ComboBox)window.FindName("ExampleSelector")!;
        var panel = (StackPanel)window.FindName("EllipsoidResolutionPanel")!;

        selector.SelectedItem = WireframeExample.House;
        Assert.That(panel.Visibility, Is.EqualTo(Visibility.Collapsed));

        selector.SelectedItem = WireframeExample.Helix;
        Assert.That(panel.Visibility, Is.EqualTo(Visibility.Visible));
    }
}