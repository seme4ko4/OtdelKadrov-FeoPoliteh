using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования должности.
/// </summary>
public sealed partial class PositionEditForm : Form
{
    // Идентификатор редактируемой должности (null при добавлении новой)
    private readonly int? _positionId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public PositionEditForm() : this(null)
    {
    }

    public PositionEditForm(int? positionId)
    {
        _positionId = positionId;
        InitializeComponent();

        Text = _positionId.HasValue ? "Редактирование должности" : "Новая должность";
        _cmbCategory.SelectedIndex = 1;
        btnSave.Click += BtnSave_Click;
        ThemeManager.Apply(this);
    }

    // При редактировании заполняем поля данными должности
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        if (_positionId.HasValue)
        {
            LoadData(_positionId.Value);
        }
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
