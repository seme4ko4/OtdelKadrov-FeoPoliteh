using System.Diagnostics;
using OtdelKadrov.Data;
using OtdelKadrov.Models;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма входа в информационную систему «Отдел кадров».
/// </summary>
public sealed class LoginForm : Form
{
    // Поля ввода и элементы управления формы авторизации
    private readonly TextBox _txtLogin = new();
    private readonly TextBox _txtPassword = new();
    private readonly CheckBox _chkShowPassword = new();
    private readonly Button _btnLogin = new();
    private readonly Label _lblError = new();

    // Данные успешно вошедшего пользователя для передачи в Program.cs
    public UserSession? AuthenticatedUser { get; private set; }

    public LoginForm()
    {
        InitializeUi();
    }

    // Построение и настройка интерфейса окна авторизации
    private void InitializeUi()
    {
        Text = "Авторизация — Отдел кадров (Феодосийский политехнический техникум)";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 395);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F);

        // Верхняя шапка
        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 82,
            BackColor = Color.White,
            Padding = new Padding(18, 12, 18, 10)
        };

        var headerDivider = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            Tag = "divider"
        };

        var lblTitle = new Label
        {
            Text = "ОТДЕЛ КАДРОВ",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(18, 12)
        };

        var lblSub = new Label
        {
            Text = "ГБОУ ПО «Феодосийский политехнический техникум»",
            Tag = "muted",
            Font = new Font("Segoe UI", 9.5F),
            AutoSize = true,
            Location = new Point(19, 44)
        };

        headerPanel.Controls.Add(lblTitle);
        headerPanel.Controls.Add(lblSub);
        Controls.Add(headerDivider);
        Controls.Add(headerPanel);

        // Основная форма входа
        int y = 102;
        var lblLogin = new Label { Text = "Логин:", Location = new Point(32, y), AutoSize = true };
        _txtLogin.Location = new Point(32, y + 23);
        _txtLogin.Width = 396;

        y += 62;
        var lblPassword = new Label { Text = "Пароль:", Location = new Point(32, y), AutoSize = true };
        _txtPassword.Location = new Point(32, y + 23);
        _txtPassword.Width = 396;
        _txtPassword.UseSystemPasswordChar = true;

        y += 54;
        _chkShowPassword.Text = "Показать пароль";
        _chkShowPassword.Location = new Point(32, y);
        _chkShowPassword.AutoSize = true;
        _chkShowPassword.CheckedChanged += (_, _) =>
            _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;

        y += 28;
        _lblError.ForeColor = Color.Firebrick;
        _lblError.Location = new Point(32, y);
        _lblError.Size = new Size(396, 24);

        y += 26;
        _btnLogin.Text = "Войти в систему";
        _btnLogin.Location = new Point(32, y);
        _btnLogin.Size = new Size(396, 36);
        _btnLogin.BackColor = Color.FromArgb(26, 67, 122);
        _btnLogin.ForeColor = Color.White;
        _btnLogin.FlatStyle = FlatStyle.Flat;
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnLogin.Cursor = Cursors.Hand;
        _btnLogin.Click += BtnLogin_Click;

        // Панель быстрого заполнения тестовых учётных записей
        y += 48;
        var grpDemo = new GroupBox
        {
            Text = "Тестовые учётные записи (для проверки прав доступа)",
            Location = new Point(32, y),
            Size = new Size(396, 62)
        };

        var btnFillAdmin = new Button
        {
            Text = "Администратор (admin)",
            Location = new Point(12, 23),
            Size = new Size(180, 28),
            FlatStyle = FlatStyle.System
        };
        btnFillAdmin.Click += (_, _) =>
        {
            _txtLogin.Text = "admin";
            _txtPassword.Text = "admin123";
            _lblError.Text = string.Empty;
        };

        var btnFillUser = new Button
        {
            Text = "Пользователь (user)",
            Location = new Point(204, 23),
            Size = new Size(180, 28),
            FlatStyle = FlatStyle.System
        };
        btnFillUser.Click += (_, _) =>
        {
            _txtLogin.Text = "user";
            _txtPassword.Text = "user123";
            _lblError.Text = string.Empty;
        };

        grpDemo.Controls.Add(btnFillAdmin);
        grpDemo.Controls.Add(btnFillUser);

        var linkSite = new LinkLabel
        {
            Text = "Официальный сайт техникума: https://feopoliteh.ru/",
            Location = new Point(32, 366),
            AutoSize = true
        };
        linkSite.LinkClicked += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://feopoliteh.ru/") { UseShellExecute = true });
            }
            catch
            {
                // Игнорируем ошибку открытия браузера, если на ПК нет ассоциации
            }
        };

        Controls.AddRange(new Control[]
        {
            lblLogin, _txtLogin,
            lblPassword, _txtPassword,
            _chkShowPassword, _lblError,
            _btnLogin, grpDemo, linkSite
        });

        AcceptButton = _btnLogin;
        ThemeManager.Apply(this);
    }

    // Обработчик нажатия кнопки «Войти в систему»
    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        _lblError.Text = string.Empty;

        string login = _txtLogin.Text.Trim();
        string password = _txtPassword.Text;

        // Проверяем, что оба поля заполнены
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            _lblError.Text = "Введите логин и пароль.";
            return;
        }

        // Сверяем логин и хэш пароля с таблицей Users в базе данных
        try
        {
            var user = DatabaseHelper.Authenticate(login, password);
            if (user is null)
            {
                _lblError.Text = "Неверный логин или пароль.";
                return;
            }

            // Сохраняем сессию и закрываем окно входа с результатом OK
            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblError.Text = ex.Message;
        }
    }
}
