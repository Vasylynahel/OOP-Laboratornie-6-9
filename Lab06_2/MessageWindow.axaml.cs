using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lab06_2;

public partial class MessageWindow : Window
{
    private readonly bool _isConfirmation;
    private readonly Button _cancelButton;

    public MessageWindow()
        : this("Повідомлення", string.Empty, false)
    {
    }

    public MessageWindow(string title, string message, bool isConfirmation)
    {
        _isConfirmation = isConfirmation;

        InitializeComponent();
        Title = title;

        TextBlock messageTextBlock = this.FindControl<TextBlock>("MessageTextBlock")
            ?? throw new InvalidOperationException("MessageTextBlock control was not found.");
        _cancelButton = this.FindControl<Button>("CancelButton")
            ?? throw new InvalidOperationException("CancelButton control was not found.");

        messageTextBlock.Text = message;
        _cancelButton.IsVisible = _isConfirmation;
    }

    private void OnOkClick(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
