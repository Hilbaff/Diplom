using System.Windows;
using Microsoft.EntityFrameworkCore;
using ServicePackageSystem.Admin;
using ServicePackageSystem.Helpers;
using ServicePackageSystem.Manager;
using ServicePackageSystem.Models;

namespace ServicePackageSystem;

public partial class MainWindow : Window
{
    private readonly ApplicationDbContext _context;

    public MainWindow()
    {
        InitializeComponent();
        _context = new ApplicationDbContext();
    }

    private void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Password;

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            lblError.Text = "Введите логин и пароль";
            return;
        }

        try
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == login);

            if (user == null)
            {
                lblError.Text = "Пользователь не найден";
                return;
            }

            if (user.PasswordHash != password)
            {
                lblError.Text = "Неверный пароль";
                return;
            }

            if (!user.IsActive)
            {
                lblError.Text = "Учётная запись деактивирована. Обратитесь к администратору.";
                return;
            }

            lblError.Text = "";
            App.CurrentUser = user;
            OpenMainWindowByRole(user);
        }
        catch (Exception ex)
        {
            lblError.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void OpenMainWindowByRole(User user)
    {
        string roleName = user.Role?.Name ?? "";

        Window mainWindow = RoleNames.IsAdmin(roleName)
            ? new AdminDashboardWindow()
            : RoleNames.IsManager(roleName)
                ? new ManagerDashboardWindow(_context)
                : null!;

        if (mainWindow == null)
        {
            MessageBox.Show("Неизвестная роль пользователя", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        mainWindow.Show();
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        _context.Dispose();
        base.OnClosed(e);
    }
}
