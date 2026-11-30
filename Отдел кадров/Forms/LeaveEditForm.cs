using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования отпуска или больничного листа.
/// </summary>
public sealed class LeaveEditForm : Form
{
    // Идентификатор редактируемой записи об отсутствии (null при создании новой)
    private readonly int? _leaveId;
    private readonly ComboBox _cmbEmployee = new();
    private readonly ComboBox _cmbType = new();
    private readonly DateTimePicker _dtpStart = new();
    private readonly DateTimePicker _dtpEnd = new();
    private readonly TextBox _txtNote = new();

    public LeaveEditForm(int? leaveId)
    {
        _leaveId = leaveId;
        InitializeUi();
        // Загружаем список сотрудников в выпадающий список
        LoadEmployees();
        if (_leaveId.HasValue)
        {
            LoadData(_leaveId.Value);
        }
    }

    // Построение интерфейса формы отпуска или больничного
    private void InitializeUi()
    {
        Text = _leaveId.HasValue ? "Редактирование записи об отсутствии" : "Новый отпуск / больничный";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(465, 295);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        _cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Сотрудник *:", _cmbEmployee, ref y);

        _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbType.Items.AddRange(new object[] { "Ежегодный отпуск", "Учебный отпуск", "Больничный", "Без сохранения з/п" });
        _cmbType.SelectedIndex = 0;
        AddRow("Вид отсутствия *:", _cmbType, ref y);

        _dtpStart.Format = DateTimePickerFormat.Short;
        _dtpStart.Value = DateTime.Today;
        AddRow("Дата начала:", _dtpStart, ref y);

        _dtpEnd.Format = DateTimePickerFormat.Short;
        _dtpEnd.Value = DateTime.Today.AddDays(14);
        AddRow("Дата окончания:", _dtpEnd, ref y);

        _txtNote.Multiline = true;
        _txtNote.Height = 56;
        AddRow("Примечание:", _txtNote, ref y);

        var btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(231, y + 32),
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
            Location = new Point(344, y + 32),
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
        control.Width = 284;
        Controls.Add(lbl);
        Controls.Add(control);
        y += 38;
    }

    // Заполнение списка сотрудников из базы данных
    private void LoadEmployees()
    {
        _cmbEmployee.DataSource = DatabaseHelper.GetEmployeeLookup();
        _cmbEmployee.DisplayMember = "FullName";
        _cmbEmployee.ValueMember = "Id";
    }

    // Загрузка данных записи по ID
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetLeaveById(id);
        if (row is null) return;

        _cmbEmployee.SelectedValue = Convert.ToInt32(row["EmployeeId"]);
        _cmbType.SelectedItem = row["LeaveType"].ToString();
        if (DateTime.TryParse(row["StartDate"].ToString(), out var start)) _dtpStart.Value = start;
        if (DateTime.TryParse(row["EndDate"].ToString(), out var end)) _dtpEnd.Value = end;
        _txtNote.Text = row["Note"]?.ToString() ?? "";
    }

    // Проверка корректности дат и сохранение записи в БД
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_cmbEmployee.SelectedValue is null)
        {
            MessageBox.Show("Выберите сотрудника.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_dtpEnd.Value.Date < _dtpStart.Value.Date)
        {
            MessageBox.Show("Дата окончания не может быть раньше даты начала.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DatabaseHelper.SaveLeave(
                _leaveId,
                Convert.ToInt32(_cmbEmployee.SelectedValue),
                _cmbType.SelectedItem?.ToString() ?? "Ежегодный отпуск",
                _dtpStart.Value.ToString("yyyy-MM-dd"),
                _dtpEnd.Value.ToString("yyyy-MM-dd"),
                _txtNote.Text);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
