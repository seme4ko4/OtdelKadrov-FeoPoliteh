using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования кадрового приказа.
/// </summary>
public sealed class OrderEditForm : Form
{
    // Идентификатор редактируемого приказа (null при создании нового)
    private readonly int? _orderId;
    private readonly TextBox _txtNumber = new();
    private readonly DateTimePicker _dtpDate = new();
    private readonly ComboBox _cmbType = new();
    private readonly ComboBox _cmbEmployee = new();
    private readonly TextBox _txtReason = new();

    public OrderEditForm(int? orderId)
    {
        _orderId = orderId;
        InitializeUi();
        // Загружаем список сотрудников в выпадающий список
        LoadEmployees();
        if (_orderId.HasValue)
        {
            LoadData(_orderId.Value);
        }
    }

    // Построение интерфейса формы кадрового приказа
    private void InitializeUi()
    {
        Text = _orderId.HasValue ? "Редактирование приказа" : "Новый кадровый приказ";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(465, 295);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        AddRow("Номер приказа *:", _txtNumber, ref y);

        _dtpDate.Format = DateTimePickerFormat.Short;
        _dtpDate.Value = DateTime.Today;
        AddRow("Дата приказа:", _dtpDate, ref y);

        _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbType.Items.AddRange(new object[] { "Приём на работу", "Перевод", "Увольнение", "Поощрение", "Командировка" });
        _cmbType.SelectedIndex = 0;
        AddRow("Тип приказа *:", _cmbType, ref y);

        _cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Сотрудник *:", _cmbEmployee, ref y);

        _txtReason.Multiline = true;
        _txtReason.Height = 56;
        AddRow("Основание:", _txtReason, ref y);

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

    // Заполнение выпадающего списка сотрудников
    private void LoadEmployees()
    {
        _cmbEmployee.DataSource = DatabaseHelper.GetEmployeeLookup();
        _cmbEmployee.DisplayMember = "FullName";
        _cmbEmployee.ValueMember = "Id";
    }

    // Загрузка данных приказа по ID
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetOrderById(id);
        if (row is null) return;

        _txtNumber.Text = row["OrderNumber"].ToString();
        if (DateTime.TryParse(row["OrderDate"].ToString(), out var dt)) _dtpDate.Value = dt;
        _cmbType.SelectedItem = row["OrderType"].ToString();
        _cmbEmployee.SelectedValue = Convert.ToInt32(row["EmployeeId"]);
        _txtReason.Text = row["Reason"]?.ToString() ?? "";
    }

    // Проверка заполнения полей и сохранение приказа в БД
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNumber.Text) || _cmbEmployee.SelectedValue is null)
        {
            MessageBox.Show("Укажите номер приказа и выберите сотрудника.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DatabaseHelper.SaveOrder(
                _orderId,
                _txtNumber.Text,
                _dtpDate.Value.ToString("yyyy-MM-dd"),
                _cmbType.SelectedItem?.ToString() ?? "Приём на работу",
                Convert.ToInt32(_cmbEmployee.SelectedValue),
                _txtReason.Text);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
