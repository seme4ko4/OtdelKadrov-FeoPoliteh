using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования карточки сотрудника.
/// </summary>
public sealed partial class EmployeeEditForm : Form
{
    // Идентификатор редактируемого сотрудника (null при добавлении нового)
    private readonly int? _employeeId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public EmployeeEditForm() : this(null)
    {
    }

    public EmployeeEditForm(int? employeeId)
    {
        _employeeId = employeeId;
        InitializeComponent();

        Text = _employeeId.HasValue ? "Редактирование сотрудника" : "Новый сотрудник";
        _cmbGender.SelectedIndex = 0;
        _cmbStatus.SelectedIndex = 0;
        _dtpHire.Value = DateTime.Today;
        btnSave.Click += BtnSave_Click;

        ThemeManager.Apply(this);
    }

    // Загружаем справочники и данные сотрудника после открытия формы (в режиме конструктора БД не вызываем)
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        LoadLookups();
        if (_employeeId.HasValue)
        {
            LoadData(_employeeId.Value);
        }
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
