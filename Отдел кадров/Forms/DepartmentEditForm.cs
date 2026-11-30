using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования подразделения техникума.
/// </summary>
public sealed class DepartmentEditForm : Form
{
    // Идентификатор редактируемого подразделения (null при создании нового)
    private readonly int? _departmentId;
    private readonly TextBox _txtCode = new();
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtHead = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtRoom = new();

    public DepartmentEditForm(int? departmentId)
    {
        _departmentId = departmentId;
        InitializeUi();
        // При редактировании загружаем данные выбранного подразделения
        if (_departmentId.HasValue)
        {
            LoadData(_departmentId.Value);
        }
    }

    // Построение интерфейса формы подразделения
    private void InitializeUi()
    {
        Text = _departmentId.HasValue ? "Редактирование подразделения" : "Новое подразделение";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 265);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        AddRow("Код *:", _txtCode, ref y);
        AddRow("Наименование *:", _txtName, ref y);
        AddRow("Руководитель *:", _txtHead, ref y);
        AddRow("Телефон:", _txtPhone, ref y);
        AddRow("Кабинет:", _txtRoom, ref y);

        var btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(226, y + 10),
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
            Location = new Point(339, y + 10),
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

    // Загрузка данных подразделения по ID
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetDepartmentById(id);
        if (row is null) return;

        _txtCode.Text = row["Code"].ToString();
        _txtName.Text = row["Name"].ToString();
        _txtHead.Text = row["HeadName"].ToString();
        _txtPhone.Text = row["Phone"]?.ToString() ?? "";
        _txtRoom.Text = row["Room"]?.ToString() ?? "";
    }

    // Валидация полей и сохранение подразделения в БД
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtCode.Text) ||
            string.IsNullOrWhiteSpace(_txtName.Text) ||
            string.IsNullOrWhiteSpace(_txtHead.Text))
        {
            MessageBox.Show("Заполните код, наименование и руководителя подразделения.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DatabaseHelper.SaveDepartment(_departmentId, _txtCode.Text, _txtName.Text, _txtHead.Text, _txtPhone.Text, _txtRoom.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
