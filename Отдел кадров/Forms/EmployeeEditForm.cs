using System.Data;
using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования карточки сотрудника.
/// </summary>
public sealed class EmployeeEditForm : Form
{
    // Идентификатор редактируемого сотрудника (null при добавлении нового)
    private readonly int? _employeeId;
    private readonly TextBox _txtFullName = new();
    private readonly DateTimePicker _dtpBirth = new();
    private readonly ComboBox _cmbGender = new();
    private readonly ComboBox _cmbDepartment = new();
    private readonly ComboBox _cmbPosition = new();
    private readonly DateTimePicker _dtpHire = new();
    private readonly NumericUpDown _numExperience = new();
    private readonly ComboBox _cmbStatus = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtEmail = new();

    public EmployeeEditForm(int? employeeId)
    {
        _employeeId = employeeId;
        InitializeUi();
        // Загружаем справочники подразделений и должностей в выпадающие списки
        LoadLookups();
        // Если передан ID, заполняем поля текущими данными сотрудника
        if (_employeeId.HasValue)
        {
            LoadData(_employeeId.Value);
        }
    }

    // Построение элементов управления формы
    private void InitializeUi()
    {
        Text = _employeeId.HasValue ? "Редактирование сотрудника" : "Новый сотрудник";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(470, 455);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        AddRow("ФИО *:", _txtFullName, ref y);

        _dtpBirth.Format = DateTimePickerFormat.Short;
        _dtpBirth.Value = new DateTime(1990, 1, 1);
        AddRow("Дата рождения:", _dtpBirth, ref y);

        _cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbGender.Items.AddRange(new object[] { "Мужской", "Женский" });
        _cmbGender.SelectedIndex = 0;
        AddRow("Пол:", _cmbGender, ref y);

        _cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Подразделение *:", _cmbDepartment, ref y);

        _cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Должность *:", _cmbPosition, ref y);

        _dtpHire.Format = DateTimePickerFormat.Short;
        _dtpHire.Value = DateTime.Today;
        AddRow("Дата приёма:", _dtpHire, ref y);

        _numExperience.Minimum = 0;
        _numExperience.Maximum = 70;
        AddRow("Стаж (лет):", _numExperience, ref y);

        _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbStatus.Items.AddRange(new object[] { "Работает", "В отпуске", "На больничном", "Уволен" });
        _cmbStatus.SelectedIndex = 0;
        AddRow("Статус:", _cmbStatus, ref y);

        AddRow("Телефон:", _txtPhone, ref y);
        AddRow("E-mail:", _txtEmail, ref y);

        var btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(236, y + 14),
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
            Location = new Point(349, y + 14),
            Size = new Size(95, 34),
            DialogResult = DialogResult.Cancel
        };

        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ThemeManager.Apply(this);
    }

    // Вспомогательный метод для добавления строки с подписью и полем ввода
    private void AddRow(string labelText, Control control, ref int y)
    {
        var lbl = new Label { Text = labelText, Location = new Point(20, y + 4), Size = new Size(135, 22) };
        control.Location = new Point(160, y);
        control.Width = 284;
        Controls.Add(lbl);
        Controls.Add(control);
        y += 38;
    }

    // Заполнение выпадающих списков подразделений и должностей из БД
    private void LoadLookups()
    {
        _cmbDepartment.DataSource = DatabaseHelper.GetDepartmentLookup();
        _cmbDepartment.DisplayMember = "Name";
        _cmbDepartment.ValueMember = "Id";

        _cmbPosition.DataSource = DatabaseHelper.GetPositionLookup();
        _cmbPosition.DisplayMember = "Title";
        _cmbPosition.ValueMember = "Id";
    }

    // Загрузка существующих данных сотрудника по ID при редактировании
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetEmployeeById(id);
        if (row is null) return;

        _txtFullName.Text = row["FullName"].ToString();
        if (DateTime.TryParse(row["BirthDate"].ToString(), out var birth)) _dtpBirth.Value = birth;
        _cmbGender.SelectedItem = row["Gender"].ToString();
        _cmbDepartment.SelectedValue = Convert.ToInt32(row["DepartmentId"]);
        _cmbPosition.SelectedValue = Convert.ToInt32(row["PositionId"]);
        if (DateTime.TryParse(row["HireDate"].ToString(), out var hire)) _dtpHire.Value = hire;
        _numExperience.Value = Convert.ToDecimal(row["ExperienceYears"]);
        _cmbStatus.SelectedItem = row["Status"].ToString();
        _txtPhone.Text = row["Phone"]?.ToString() ?? "";
        _txtEmail.Text = row["Email"]?.ToString() ?? "";
    }

    // Проверка обязательных полей и сохранение карточки сотрудника в БД
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtFullName.Text))
        {
            MessageBox.Show("Введите ФИО сотрудника.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cmbDepartment.SelectedValue is null || _cmbPosition.SelectedValue is null)
        {
            MessageBox.Show("Необходимо выбрать подразделение и должность.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DatabaseHelper.SaveEmployee(
                _employeeId,
                _txtFullName.Text,
                _dtpBirth.Value.ToString("yyyy-MM-dd"),
                _cmbGender.SelectedItem?.ToString() ?? "Мужской",
                _txtPhone.Text,
                _txtEmail.Text,
                _dtpHire.Value.ToString("yyyy-MM-dd"),
                (int)_numExperience.Value,
                _cmbStatus.SelectedItem?.ToString() ?? "Работает",
                Convert.ToInt32(_cmbDepartment.SelectedValue),
                Convert.ToInt32(_cmbPosition.SelectedValue));

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
