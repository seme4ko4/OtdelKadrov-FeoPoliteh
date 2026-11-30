using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования пользователя системы (только для администратора).
/// </summary>
public sealed class UserEditForm : Form
{
    // Идентификатор редактируемого пользователя (null при создании нового)
    private readonly int? _userId;
    private readonly TextBox _txtLogin = new();
    private readonly TextBox _txtPassword = new();
    private readonly TextBox _txtFullName = new();
    private readonly ComboBox _cmbRole = new();
    private readonly CheckBox _chkActive = new();

    public UserEditForm(int? userId)
    {
        _userId = userId;
        InitializeUi();
        // При редактировании загружаем текущие данные учётной записи
        if (_userId.HasValue)
        {
            LoadData(_userId.Value);
        }
    }

    // Построение элементов управления формы пользователя
    private void InitializeUi()
    {
        Text = _userId.HasValue ? "Редактирование пользователя" : "Новый пользователь";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 265);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        AddRow("Логин *:", _txtLogin, ref y);

        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.PlaceholderText = _userId.HasValue ? "Оставьте пустым, чтобы не менять" : "Введите пароль";
        AddRow(_userId.HasValue ? "Новый пароль:" : "Пароль *:", _txtPassword, ref y);

        AddRow("ФИО *:", _txtFullName, ref y);

        _cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRole.Items.AddRange(new object[] { "Администратор (Admin)", "Пользователь (User)" });
        _cmbRole.SelectedIndex = 1;
        AddRow("Роль *:", _cmbRole, ref y);

        _chkActive.Text = "Учётная запись активна";
        _chkActive.Checked = true;
        _chkActive.Location = new Point(155, y + 2);
        _chkActive.AutoSize = true;
        Controls.Add(_chkActive);
        y += 34;

        var btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(226, y + 8),
            Size = new Size(105, 34),
            BackColor = Color.FromArgb(26, 67, 122),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        var btnCancel = new Button
        {
            Text = "Отмена",
            Location = new Point(339, y + 8),
            Size = new Size(95, 34),
            DialogResult = DialogResult.Cancel
        };

        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ThemeManager.Apply(this);
    }

    private void AddRow(string labelText, Control control, ref int y)
    {
        var lbl = new Label { Text = labelText, Location = new Point(20, y + 4), Size = new Size(130, 22) };
        control.Location = new Point(155, y);
        control.Width = 279;
        Controls.Add(lbl);
        Controls.Add(control);
        y += 38;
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
