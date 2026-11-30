using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования подразделения техникума.
/// </summary>
public sealed partial class DepartmentEditForm : Form
{
    // Идентификатор редактируемого подразделения (null при создании нового)
    private readonly int? _departmentId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public DepartmentEditForm() : this(null)
    {
    }

    public DepartmentEditForm(int? departmentId)
    {
        _departmentId = departmentId;
        InitializeComponent();

        Text = _departmentId.HasValue ? "Редактирование подразделения" : "Новое подразделение";
        btnSave.Click += BtnSave_Click;
        ThemeManager.Apply(this);
    }

    // При редактировании загружаем данные выбранного подразделения
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        if (_departmentId.HasValue)
        {
            LoadData(_departmentId.Value);
        }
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
