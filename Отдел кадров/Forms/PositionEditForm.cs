using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования должности.
/// </summary>
public sealed class PositionEditForm : Form
{
    // Идентификатор редактируемой должности (null при добавлении новой)
    private readonly int? _positionId;
    private readonly TextBox _txtTitle = new();
    private readonly ComboBox _cmbCategory = new();
    private readonly NumericUpDown _numSalary = new();

    public PositionEditForm(int? positionId)
    {
        _positionId = positionId;
        InitializeUi();
        // При редактировании заполняем поля данными должности
        if (_positionId.HasValue)
        {
            LoadData(_positionId.Value);
        }
    }

    // Построение элементов управления формы должности
    private void InitializeUi()
    {
        Text = _positionId.HasValue ? "Редактирование должности" : "Новая должность";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(450, 195);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.FromArgb(248, 249, 252);

        int y = 18;
        AddRow("Должность *:", _txtTitle, ref y);

        _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCategory.Items.AddRange(new object[]
        {
            "Администрация",
            "Преподаватели",
            "Учебно-вспомогательный персонал",
            "Обслуживающий персонал"
        });
        _cmbCategory.SelectedIndex = 1;
        AddRow("Категория *:", _cmbCategory, ref y);

        _numSalary.Minimum = 0;
        _numSalary.Maximum = 1_000_000;
        _numSalary.DecimalPlaces = 2;
        _numSalary.Increment = 1000;
        _numSalary.Value = 35000;
        AddRow("Базовый оклад:", _numSalary, ref y);

        var btnSave = new Button
        {
            Text = "Сохранить",
            Location = new Point(216, y + 12),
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
            Location = new Point(329, y + 12),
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
        var lbl = new Label { Text = labelText, Location = new Point(20, y + 4), Size = new Size(125, 22) };
        control.Location = new Point(150, y);
        control.Width = 274;
        Controls.Add(lbl);
        Controls.Add(control);
        y += 38;
    }

    // Загрузка данных должности из БД по ID
    private void LoadData(int id)
    {
        var row = DatabaseHelper.GetPositionById(id);
        if (row is null) return;

        _txtTitle.Text = row["Title"].ToString();
        _cmbCategory.SelectedItem = row["Category"].ToString();
        _numSalary.Value = Convert.ToDecimal(row["BaseSalary"]);
    }

    // Проверка названия и сохранение должности в БД
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtTitle.Text))
        {
            MessageBox.Show("Введите наименование должности.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            DatabaseHelper.SavePosition(
                _positionId,
                _txtTitle.Text,
                _cmbCategory.SelectedItem?.ToString() ?? "Преподаватели",
                _numSalary.Value);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
