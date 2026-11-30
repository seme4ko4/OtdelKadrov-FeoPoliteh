using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования пользователя системы (только для администратора).
/// </summary>
public sealed partial class UserEditForm : Form
{
    // Идентификатор редактируемого пользователя (null при создании нового)
    private readonly int? _userId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public UserEditForm() : this(null)
    {
    }

    public UserEditForm(int? userId)
    {
        _userId = userId;
        InitializeComponent();

        Text = _userId.HasValue ? "Редактирование пользователя" : "Новый пользователь";
        lblPassword.Text = _userId.HasValue ? "Новый пароль:" : "Пароль *:";
        _txtPassword.PlaceholderText = _userId.HasValue ? "Оставьте пустым, чтобы не менять" : "Введите пароль";
        _cmbRole.SelectedIndex = 1;
        btnSave.Click += BtnSave_Click;
        ThemeManager.Apply(this);
    }

    // При редактировании загружаем текущие данные учётной записи
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        if (_userId.HasValue)
        {
            LoadData(_userId.Value);
        }
    }

    // Загрузка данных пользователя по ID
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetUserById(id);
        if (row is null) return;

        _txtLogin.Text = row["Login"].ToString();
        _txtFullName.Text = row["FullName"].ToString();
        string role = row["Role"].ToString() ?? "User";
        _cmbRole.SelectedIndex = role == "Admin" ? 0 : 1;
        _chkActive.Checked = Convert.ToInt32(row["IsActive"]) == 1;
    }

    // Проверка обязательных полей и сохранение пользователя (с хэшированием пароля)
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtLogin.Text) || string.IsNullOrWhiteSpace(_txtFullName.Text))
        {
            MessageBox.Show("Заполните логин и ФИО пользователя.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_userId is null && string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            MessageBox.Show("Укажите пароль для нового пользователя.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string role = _cmbRole.SelectedIndex == 0 ? "Admin" : "User";
            DatabaseHelper.SaveUser(_userId, _txtLogin.Text, _txtPassword.Text, _txtFullName.Text, role, _chkActive.Checked);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
