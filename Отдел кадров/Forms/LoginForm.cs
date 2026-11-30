using System.Diagnostics;
using OtdelKadrov.Data;
using OtdelKadrov.Models;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма входа в информационную систему «Отдел кадров».
/// </summary>
public sealed partial class LoginForm : Form
{
    // Данные успешно вошедшего пользователя для передачи в Program.cs
    public UserSession? AuthenticatedUser { get; private set; }

    public LoginForm()
    {
        // Инициализация элементов управления из LoginForm.Designer.cs (поддержка конструктора VS)
        InitializeComponent();

        // Подключение обработчиков событий и применение текущей темы
        WireEvents();
        ThemeManager.Apply(this);
    }

    // Привязка обработчиков событий к элементам управления формы
    private void WireEvents()
    {
        _chkShowPassword.CheckedChanged += (_, _) =>
            _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;

        _btnLogin.Click += BtnLogin_Click;

        btnFillAdmin.Click += (_, _) =>
        {
            _txtLogin.Text = "admin";
            _txtPassword.Text = "admin123";
            _lblError.Text = string.Empty;
        };

        btnFillUser.Click += (_, _) =>
        {
            _txtLogin.Text = "user";
            _txtPassword.Text = "user123";
            _lblError.Text = string.Empty;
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
