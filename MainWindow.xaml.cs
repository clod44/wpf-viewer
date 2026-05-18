using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Markup;

namespace wpf_viewer;

public partial class MainWindow : Window
{
    // Keeps track of the currently running preview instance across clicks
    private Window? _activePreviewWindow;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void RenderButton_Click(object sender, RoutedEventArgs e)
    {
        var xamlTextBox = this.FindName("XamlInput") as System.Windows.Controls.TextBox;
        string rawXaml = xamlTextBox?.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(rawXaml))
        {
            MessageBox.Show("Workspace pipeline idle: Please paste text markup data to compile.", "Empty Buffer", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            // 1. SMART WRAPPER: Handle raw snippets missing master structural namespaces
            if (!rawXaml.Contains("xmlns="))
            {
                rawXaml = $@"<Window xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                                    xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""
                                    Title=""Snippet Active Canvas"" Width=""320"" Height=""300""
                                    Background=""Transparent"" AllowsTransparency=""True"" WindowStyle=""None"" Topmost=""True"">
                                {rawXaml}
                            </Window>";
            }

            // 2. SANITIZATION LAYER: Strip compilation namespaces that break dynamic loading
            string cleanXaml = Regex.Replace(rawXaml, @"x:Class=""[^""]+""", "");

            // FIX: Strip out runtime UI event listeners (like MouseLeftButtonDown, Click, Loaded, etc.)
            cleanXaml = Regex.Replace(cleanXaml, @"\b(Mouse[A-Za-z]+|Click|Loaded|Unloaded)=""[^""]*""", "");

            // 3. PARSE ENGINE: Construct memory layout components
            object parsedObject = XamlReader.Parse(cleanXaml);

            Window? targetWindow = null;

            // 4. PREVIEW PREPARATION MATRIX
            if (parsedObject is Window customWindow)
            {
                targetWindow = customWindow;
            }
            else if (parsedObject is UIElement contentUI)
            {
                targetWindow = new Window
                {
                    Title = "Vector Node Target Frame",
                    Width = 400,
                    Height = 400,
                    Content = contentUI,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
            }

            // 5. LIFECYCLE MANAGEMENT EXECUTION
            if (targetWindow != null)
            {
                // Kill the previous window instance if it's currently floating on screen
                _activePreviewWindow?.Close();

                // Cache the new window control handle and project it onto the display tree
                _activePreviewWindow = targetWindow;
                _activePreviewWindow.Show();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"XAML Parse Vector Engine Fault:\n\n{ex.Message}", "Compilation Aborted", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}