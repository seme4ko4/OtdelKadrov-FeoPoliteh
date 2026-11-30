using OtdelKadrov.Data;
using OtdelKadrov.Forms;

namespace OtdelKadrov;

/// <summary>
/// Главный класс запуска приложения «Отдел кадров».
/// </summary>
internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Включаем стандартную конфигурацию визуальных стилей Windows Forms
        ApplicationConfiguration.Initialize();

        // Инициализируем локальную базу данных SQLite при запуске программы
        try
        {
            DatabaseHelper.InitializeDatabase();
        }
        catch (Exception ex)
        {
            // При ошибке создания или чтения БД сообщаем пользователю и завершаем запуск
            MessageBox.Show(
                $"Ошибка инициализации базы данных:\n{ex.Message}",
                "Критическая ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        // Цикл авторизации позволяет переключаться между Администратором и Пользователем без перезапуска
        while (true)
        {
            // Открываем окно входа и ждём успешной авторизации
            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser is null)
            {
                break;
            }

            // Запускаем главное окно приложения для вошедшего пользователя
            using var mainForm = new MainForm(loginForm.AuthenticatedUser);
            Application.Run(mainForm);

            // Если пользователь не нажимал «Сменить пользователя», выходим из программы
            if (!mainForm.ReloginRequested)
            {
                break;
            }
        }
    }
}
