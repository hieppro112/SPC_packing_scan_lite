using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ScaleScanLite.Views;

/// <summary>
/// Chặn tắt chương trình: muốn tắt phải nhập đúng mật khẩu. Tắt máy / đăng xuất Windows và các lần
/// ứng dụng tự thoát (tự kiểm tra, lỗi khởi động) thì được phép tắt mà không hỏi.
/// </summary>
internal static class ExitGuard
{
    /// <summary>SHA-256 của mật khẩu tắt chương trình (không để mật khẩu dạng chữ trong mã).</summary>
    private const string PasswordSha256 = "19f0e75a6ba911e3cfe10e1a477f3bee25fb930cef85756a31fb24eefc750e55";

    /// <summary>true khi được phép tắt mà không cần hỏi mật khẩu.</summary>
    public static bool Allowed { get; set; }

    public static bool Check(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return false;

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        return string.Equals(hash, PasswordSha256, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Hộp thoại nhập mật khẩu để tắt chương trình.</summary>
internal sealed class ExitPasswordDialog : Window
{
    private readonly PasswordBox _box;
    private readonly TextBlock _error;

    public ExitPasswordDialog()
    {
        Title = "Tắt chương trình";
        Width = 340;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Topmost = true;

        _box = new PasswordBox { FontSize = 16, Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 8, 0, 4) };
        _box.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { Confirm(); e.Handled = true; }
            else if (e.Key == Key.Escape) { DialogResult = false; e.Handled = true; }
        };

        _error = new TextBlock
        {
            Text = "Sai mật khẩu, vui lòng thử lại.",
            Foreground = Brushes.Firebrick,
            Visibility = Visibility.Collapsed,
            Margin = new Thickness(0, 0, 0, 4)
        };

        var ok = new Button { Content = "Tắt chương trình", Padding = new Thickness(14, 6, 14, 6), IsDefault = true };
        ok.Click += (_, _) => Confirm();
        var cancel = new Button { Content = "Hủy", Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(8, 0, 0, 0), IsCancel = true };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var panel = new StackPanel { Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock { Text = "Nhập mật khẩu để tắt chương trình:", FontSize = 13 });
        panel.Children.Add(_box);
        panel.Children.Add(_error);
        panel.Children.Add(buttons);
        Content = panel;

        Loaded += (_, _) => _box.Focus();
    }

    private void Confirm()
    {
        if (ExitGuard.Check(_box.Password))
        {
            DialogResult = true;
            return;
        }

        _error.Visibility = Visibility.Visible;
        _box.Clear();
        _box.Focus();
    }
}
