using OtdelKadrov.Data;

namespace OtdelKadrov.Forms;

/// <summary>
/// Форма добавления и редактирования кадрового приказа.
/// </summary>
public sealed partial class OrderEditForm : Form
{
    // Идентификатор редактируемого приказа (null при создании нового)
    private readonly int? _orderId;

    // Конструктор без параметров (для визуального конструктора Visual Studio)
    public OrderEditForm() : this(null)
    {
    }

    public OrderEditForm(int? orderId)
    {
        _orderId = orderId;
        InitializeComponent();

        Text = _orderId.HasValue ? "Редактирование приказа" : "Новый кадровый приказ";
        _dtpDate.Value = DateTime.Today;
        _cmbType.SelectedIndex = 0;
        btnSave.Click += BtnSave_Click;
        ThemeManager.Apply(this);
    }

    // Загружаем список сотрудников и данные приказа при открытии формы
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;

        LoadEmployees();
        if (_orderId.HasValue)
        {
            LoadData(_orderId.Value);
        }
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
