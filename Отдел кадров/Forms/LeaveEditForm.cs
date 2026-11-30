using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования отпуска или больничного листа.
/// </summary>
public sealed partial class LeaveEditForm : Form
{
    // Идентификатор редактируемой записи об отсутствии (null при создании новой)
    private readonly int? _leaveId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public LeaveEditForm() : this(null)
    {
    }

    public LeaveEditForm(int? leaveId)
    {
        _leaveId = leaveId;
        InitializeComponent();

        Text = _leaveId.HasValue ? "Редактирование записи об отсутствии" : "Новый отпуск / больничный";
        _cmbType.SelectedIndex = 0;
        _dtpStart.Value = DateTime.Today;
        _dtpEnd.Value = DateTime.Today.AddDays(14);
        btnSave.Click += BtnSave_Click;
        ThemeManager.Apply(this);
    }

    // Загружаем список сотрудников и данные записи при открытии формы
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        LoadEmployees();
        if (_leaveId.HasValue)
        {
            LoadData(_leaveId.Value);
        }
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
