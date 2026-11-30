using System.Data;
using System.Diagnostics;
using Microsoft.Data.Sqlite;
using OtdelKadrov.Data;
using OtdelKadrov.Models;

namespace OtdelKadrov.Forms;

/// <summary>
/// Главное окно информационной системы «Отдел кадров» с разграничением прав доступа.
/// </summary>
public sealed class MainForm : Form
{
    private readonly UserSession _session;
    private readonly TabControl _tabControl = new();
    private readonly ToolStripStatusLabel _statusCountLabel = new();
    private readonly ToolStripStatusLabel _statusRoleLabel = new() { Spring = true, TextAlign = ContentAlignment.MiddleRight };

    // Таблицы данных
    private readonly DataGridView _gridEmployees = new();
    private readonly DataGridView _gridDepartments = new();
    private readonly DataGridView _gridPositions = new();
    private readonly DataGridView _gridOrders = new();
    private readonly DataGridView _gridLeaves = new();
    private readonly DataGridView _gridUsers = new();

    // Поиск и фильтры
    private readonly TextBox _txtEmpSearch = new();
    private readonly ComboBox _cmbEmpDept = new();
    private readonly ComboBox _cmbEmpStatus = new();

    private readonly TextBox _txtDeptSearch = new();
    private readonly TextBox _txtPosSearch = new();

    private readonly TextBox _txtOrderSearch = new();
    private readonly ComboBox _cmbOrderType = new();

    private readonly TextBox _txtLeaveSearch = new();
    private readonly ComboBox _cmbLeaveType = new();

    private readonly TextBox _txtUserSearch = new();

    private bool _suppressFilters;

    public bool ReloginRequested { get; private set; }

    public MainForm(UserSession session)
    {
        _session = session;
        InitializeUi();
    }

    // После создания окна загружаем фильтры и данные во все доступные вкладки
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadDepartmentFilter();
        LoadAllTabs();
    }

    private void InitializeUi()
    {
        Text = $"Отдел кадров — Феодосийский политехнический техникум [{_session.RoleDisplayName}]";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 650);
        Size = new Size(1220, 740);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F);

        // Верхняя шапка
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10)
        };

        var headerDivider = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            Tag = "divider"
        };

        var lblHeaderTitle = new Label
        {
            Text = "ГБОУ ПО «Феодосийский политехнический техникум» — Отдел кадров",
            Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 10)
        };

        var linkSite = new LinkLabel
        {
            Text = "feopoliteh.ru",
            AutoSize = true,
            Location = new Point(17, 38)
        };
        linkSite.LinkClicked += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://feopoliteh.ru/") { UseShellExecute = true });
            }
            catch { }
        };

        var rightPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0)
        };

        var btnLogout = new Button
        {
            Text = "Сменить пользователя",
            AutoSize = true,
            Height = 32,
            Margin = new Padding(8, 2, 0, 0)
        };
        btnLogout.Click += (_, _) =>
        {
            ReloginRequested = true;
            Close();
        };

        var btnTheme = new Button
        {
            Text = ThemeManager.IsDark ? "Светлый режим" : "Тёмный режим",
            AutoSize = true,
            Height = 32,
            Margin = new Padding(8, 2, 0, 0)
        };
        btnTheme.Click += (_, _) =>
        {
            ThemeManager.IsDark = !ThemeManager.IsDark;
            btnTheme.Text = ThemeManager.IsDark ? "Светлый режим" : "Тёмный режим";
            ThemeManager.Apply(this);
        };

        var lblUserInfo = new Label
        {
            Text = $"{_session.FullName}\n{_session.RoleDisplayName}",
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = true,
            Margin = new Padding(0, 1, 8, 0)
        };

        rightPanel.Controls.Add(btnLogout);
        rightPanel.Controls.Add(btnTheme);
        rightPanel.Controls.Add(lblUserInfo);

        header.Controls.Add(rightPanel);
        header.Controls.Add(lblHeaderTitle);
        header.Controls.Add(linkSite);

        // Вкладки
        _tabControl.Dock = DockStyle.Fill;
        _tabControl.Padding = new Point(12, 6);
        _tabControl.SelectedIndexChanged += (_, _) => UpdateStatusBar();

        _tabControl.TabPages.Add(CreateEmployeesTab());
        _tabControl.TabPages.Add(CreateDepartmentsTab());
        _tabControl.TabPages.Add(CreatePositionsTab());
        if (_session.IsAdmin)
        {
            _tabControl.TabPages.Add(CreateOrdersTab());
        }
        _tabControl.TabPages.Add(CreateLeavesTab());

        if (_session.IsAdmin)
        {
            _tabControl.TabPages.Add(CreateUsersTab());
        }

        // Статус-бар
        var statusStrip = new StatusStrip
        {
            BackColor = Color.White
        };
        statusStrip.Items.Add(_statusCountLabel);
        statusStrip.Items.Add(_statusRoleLabel);
        _statusRoleLabel.Text = $"Пользователь: {_session.Login} | {_session.RoleDisplayName}";

        Controls.Add(_tabControl);
        Controls.Add(headerDivider);
        Controls.Add(header);
        Controls.Add(statusStrip);

        ThemeManager.Apply(this);
    }

    // ==================== СОЗДАНИЕ ВКЛАДОК ====================

    private TabPage CreateEmployeesTab()
    {
        var page = new TabPage("Сотрудники");

        _txtEmpSearch.Width = 220;
        _txtEmpSearch.PlaceholderText = "Поиск по ФИО, телефону, email...";
        _txtEmpSearch.TextChanged += (_, _) => { if (!_suppressFilters) LoadEmployees(); };

        _cmbEmpDept.Width = 210;
        _cmbEmpDept.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEmpDept.SelectedIndexChanged += (_, _) => { if (!_suppressFilters) LoadEmployees(); };

        _cmbEmpStatus.Width = 145;
        _cmbEmpStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEmpStatus.Items.AddRange(new object[] { "Все", "Работает", "В отпуске", "На больничном", "Уволен" });
        _cmbEmpStatus.SelectedIndex = 0;
        _cmbEmpStatus.SelectedIndexChanged += (_, _) => { if (!_suppressFilters) LoadEmployees(); };

        var btnReset = CreateActionButton("Сброс", Color.SlateGray, (_, _) =>
        {
            _suppressFilters = true;
            _txtEmpSearch.Clear();
            if (_cmbEmpDept.Items.Count > 0) _cmbEmpDept.SelectedIndex = 0;
            _cmbEmpStatus.SelectedIndex = 0;
            _suppressFilters = false;
            LoadEmployees();
        });

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtEmpSearch,
            new Label { Text = "Подразделение:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _cmbEmpDept,
            new Label { Text = "Статус:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _cmbEmpStatus,
            btnReset
        };

        BuildTabLayout(
            page,
            _gridEmployees,
            filterControls,
            onAdd: () => OpenEmployeeEditor(null),
            onEdit: () => EditSelected(_gridEmployees, OpenEmployeeEditor),
            onDelete: () => DeleteSelected(_gridEmployees, "сотрудника", DatabaseHelper.DeleteEmployee, LoadEmployees),
            onRefresh: () => { LoadDepartmentFilter(); LoadEmployees(); });

        return page;
    }

    private TabPage CreateDepartmentsTab()
    {
        var page = new TabPage("Подразделения");

        _txtDeptSearch.Width = 260;
        _txtDeptSearch.PlaceholderText = "Поиск по коду, названию, руководителю...";
        _txtDeptSearch.TextChanged += (_, _) => LoadDepartments();

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtDeptSearch
        };

        BuildTabLayout(
            page,
            _gridDepartments,
            filterControls,
            onAdd: () => OpenDepartmentEditor(null),
            onEdit: () => EditSelected(_gridDepartments, OpenDepartmentEditor),
            onDelete: () => DeleteSelected(_gridDepartments, "подразделение", id =>
            {
                DatabaseHelper.DeleteDepartment(id);
                LoadDepartmentFilter();
            }, LoadDepartments),
            onRefresh: LoadDepartments);

        return page;
    }

    private TabPage CreatePositionsTab()
    {
        var page = new TabPage("Должности");

        _txtPosSearch.Width = 260;
        _txtPosSearch.PlaceholderText = "Поиск по должности или категории...";
        _txtPosSearch.TextChanged += (_, _) => LoadPositions();

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtPosSearch
        };

        BuildTabLayout(
            page,
            _gridPositions,
            filterControls,
            onAdd: () => OpenPositionEditor(null),
            onEdit: () => EditSelected(_gridPositions, OpenPositionEditor),
            onDelete: () => DeleteSelected(_gridPositions, "должность", DatabaseHelper.DeletePosition, LoadPositions),
            onRefresh: LoadPositions);

        return page;
    }

    private TabPage CreateOrdersTab()
    {
        var page = new TabPage("Кадровые приказы");

        _txtOrderSearch.Width = 240;
        _txtOrderSearch.PlaceholderText = "Поиск по номеру, ФИО, основанию...";
        _txtOrderSearch.TextChanged += (_, _) => { if (!_suppressFilters) LoadOrders(); };

        _cmbOrderType.Width = 175;
        _cmbOrderType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbOrderType.Items.AddRange(new object[] { "Все", "Приём на работу", "Перевод", "Увольнение", "Поощрение", "Командировка" });
        _cmbOrderType.SelectedIndex = 0;
        _cmbOrderType.SelectedIndexChanged += (_, _) => { if (!_suppressFilters) LoadOrders(); };

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtOrderSearch,
            new Label { Text = "Тип приказа:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _cmbOrderType
        };

        BuildTabLayout(
            page,
            _gridOrders,
            filterControls,
            onAdd: () => OpenOrderEditor(null),
            onEdit: () => EditSelected(_gridOrders, OpenOrderEditor),
            onDelete: () => DeleteSelected(_gridOrders, "приказ", DatabaseHelper.DeleteOrder, LoadOrders),
            onRefresh: LoadOrders);

        return page;
    }

    private TabPage CreateLeavesTab()
    {
        var page = new TabPage("Отпуска и больничные");

        _txtLeaveSearch.Width = 240;
        _txtLeaveSearch.PlaceholderText = "Поиск по ФИО или примечанию...";
        _txtLeaveSearch.TextChanged += (_, _) => { if (!_suppressFilters) LoadLeaves(); };

        _cmbLeaveType.Width = 185;
        _cmbLeaveType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbLeaveType.Items.AddRange(new object[] { "Все", "Ежегодный отпуск", "Учебный отпуск", "Больничный", "Без сохранения з/п" });
        _cmbLeaveType.SelectedIndex = 0;
        _cmbLeaveType.SelectedIndexChanged += (_, _) => { if (!_suppressFilters) LoadLeaves(); };

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtLeaveSearch,
            new Label { Text = "Вид:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _cmbLeaveType
        };

        BuildTabLayout(
            page,
            _gridLeaves,
            filterControls,
            onAdd: () => OpenLeaveEditor(null),
            onEdit: () => EditSelected(_gridLeaves, OpenLeaveEditor),
            onDelete: () => DeleteSelected(_gridLeaves, "запись об отсутствии", DatabaseHelper.DeleteLeave, LoadLeaves),
            onRefresh: LoadLeaves);

        return page;
    }

    private TabPage CreateUsersTab()
    {
        var page = new TabPage("Пользователи системы");

        _txtUserSearch.Width = 240;
        _txtUserSearch.PlaceholderText = "Поиск по логину или ФИО...";
        _txtUserSearch.TextChanged += (_, _) => LoadUsers();

        var filterControls = new Control[]
        {
            new Label { Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) },
            _txtUserSearch
        };

        BuildTabLayout(
            page,
            _gridUsers,
            filterControls,
            onAdd: () => OpenUserEditor(null),
            onEdit: () => EditSelected(_gridUsers, OpenUserEditor),
            onDelete: () => DeleteSelected(_gridUsers, "пользователя", id =>
            {
                if (id == _session.Id)
                {
                    throw new InvalidOperationException("Нельзя удалить собственную активную учётную запись.");
                }
                DatabaseHelper.DeleteUser(id);
            }, LoadUsers),
            onRefresh: LoadUsers);

        return page;
    }

    private void BuildTabLayout(
        TabPage page,
        DataGridView grid,
        Control[] filterControls,
        Action onAdd,
        Action onEdit,
        Action onDelete,
        Action onRefresh)
    {
        page.BackColor = Color.FromArgb(245, 247, 250);
        page.Padding = new Padding(8);

        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(8, 7, 8, 7)
        };

        var leftFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        foreach (var ctrl in filterControls)
        {
            leftFlow.Controls.Add(ctrl);
        }

        var rightFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var btnRefresh = CreateActionButton("Обновить", Color.FromArgb(70, 110, 160), (_, _) => onRefresh());
        rightFlow.Controls.Add(btnRefresh);

        // Кнопки изменения данных доступны только администратору
        if (_session.IsAdmin)
        {
            var btnDelete = CreateActionButton("Удалить", Color.FromArgb(185, 55, 55), (_, _) => onDelete());
            var btnEdit = CreateActionButton("Изменить", Color.FromArgb(205, 130, 30), (_, _) => onEdit());
            var btnAdd = CreateActionButton("Добавить", Color.FromArgb(35, 135, 75), (_, _) => onAdd());

            rightFlow.Controls.Add(btnDelete);
            rightFlow.Controls.Add(btnEdit);
            rightFlow.Controls.Add(btnAdd);

            grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) onEdit();
            };
        }

        toolbar.Controls.Add(rightFlow);
        toolbar.Controls.Add(leftFlow);

        ConfigureGrid(grid);

        page.Controls.Add(grid);
        page.Controls.Add(toolbar);
    }

    private static Button CreateActionButton(string text, Color backColor, EventHandler onClick)
    {
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(86, 30),
            Height = 30,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(6, 0, 0, 0)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        return btn;
    }

    // Настройка единого поведения и внешнего вида таблиц DataGridView
    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 246);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(26, 45, 75);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 42;
        grid.RowTemplate.Height = 28;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
    }

    // ==================== ЗАГРУЗКА ДАННЫХ ====================

    private void LoadDepartmentFilter()
    {
        _suppressFilters = true;
        try
        {
            var dt = DatabaseHelper.GetDepartmentLookup();
            var list = new List<KeyValuePair<int, string>> { new(0, "Все подразделения") };
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new KeyValuePair<int, string>(Convert.ToInt32(row["Id"]), row["Name"].ToString() ?? ""));
            }

            _cmbEmpDept.DataSource = list;
            _cmbEmpDept.DisplayMember = "Value";
            _cmbEmpDept.ValueMember = "Key";
            _cmbEmpDept.SelectedIndex = 0;
        }
        finally
        {
            _suppressFilters = false;
        }
    }

    private void LoadAllTabs()
    {
        LoadEmployees();
        LoadDepartments();
        LoadPositions();
        if (_session.IsAdmin)
        {
            LoadOrders();
        }
        LoadLeaves();
        if (_session.IsAdmin)
        {
            LoadUsers();
        }
        UpdateStatusBar();
    }

    private void LoadEmployees()
    {
        int? deptId = _cmbEmpDept.SelectedValue is int id && id > 0 ? id : null;
        string? status = _cmbEmpStatus.SelectedItem?.ToString();
        _gridEmployees.DataSource = DatabaseHelper.GetEmployees(_txtEmpSearch.Text, deptId, status);
        HideIdColumn(_gridEmployees);
        UpdateStatusBar();
    }

    private void LoadDepartments()
    {
        _gridDepartments.DataSource = DatabaseHelper.GetDepartments(_txtDeptSearch.Text);
        HideIdColumn(_gridDepartments);
        UpdateStatusBar();
    }

    private void LoadPositions()
    {
        _gridPositions.DataSource = DatabaseHelper.GetPositions(_txtPosSearch.Text);
        HideIdColumn(_gridPositions);
        UpdateStatusBar();
    }

    private void LoadOrders()
    {
        _gridOrders.DataSource = DatabaseHelper.GetOrders(_txtOrderSearch.Text, _cmbOrderType.SelectedItem?.ToString());
        HideIdColumn(_gridOrders);
        UpdateStatusBar();
    }

    private void LoadLeaves()
    {
        _gridLeaves.DataSource = DatabaseHelper.GetLeaves(_txtLeaveSearch.Text, _cmbLeaveType.SelectedItem?.ToString());
        HideIdColumn(_gridLeaves);
        UpdateStatusBar();
    }

    private void LoadUsers()
    {
        _gridUsers.DataSource = DatabaseHelper.GetUsers(_txtUserSearch.Text);
        HideIdColumn(_gridUsers);
        UpdateStatusBar();
    }

    private void HideIdColumn(DataGridView grid)
    {
        if (grid.Columns["ID"] is DataGridViewColumn col)
        {
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.Width = 55;
        }

        // Скрываем конфиденциальные столбцы для обычного пользователя
        if (!_session.IsAdmin)
        {
            string[] hiddenForUser = ["Оклад (руб.)", "Базовый оклад (руб.)", "Телефон", "Примечание"];
            foreach (string columnName in hiddenForUser)
            {
                if (grid.Columns[columnName] is DataGridViewColumn hiddenCol)
                {
                    hiddenCol.Visible = false;
                }
            }
        }
    }

    // Обновление строки состояния: подсчёт количества записей на активной вкладке
    private void UpdateStatusBar()
    {
        var currentGrid = _tabControl.SelectedTab?.Controls.OfType<DataGridView>().FirstOrDefault();

        int count = currentGrid?.Rows.Count ?? 0;
        _statusCountLabel.Text = $"Записей в таблице: {count}";
    }

    // ==================== CRUD ОПЕРАЦИИ ====================

    private static int? GetSelectedId(DataGridView grid)
    {
        if (grid.CurrentRow is null) return null;
        var val = grid.CurrentRow.Cells["ID"].Value;
        return val is null || val == DBNull.Value ? null : Convert.ToInt32(val);
    }

    // Открытие окна редактирования для выбранной строки таблицы (только для администратора)
    private void EditSelected(DataGridView grid, Action<int?> openEditor)
    {
        if (!_session.IsAdmin) return;
        int? id = GetSelectedId(grid);
        if (id is null)
        {
            MessageBox.Show("Выберите запись в таблице для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        openEditor(id);
    }

    // Удаление выбранной записи с подтверждением и проверкой ссылочной целостности БД
    private void DeleteSelected(DataGridView grid, string entityName, Action<int> deleteAction, Action reloadAction)
    {
        if (!_session.IsAdmin) return;
        int? id = GetSelectedId(grid);
        if (id is null)
        {
            MessageBox.Show("Выберите запись в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"Вы действительно хотите удалить выбранную запись ({entityName})?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try
        {
            deleteAction(id.Value);
            reloadAction();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show(
                "Невозможно удалить запись, так как она используется в связанных таблицах (например, к ней привязаны сотрудники).",
                "Ограничение целостности БД",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenEmployeeEditor(int? id)
    {
        using var form = new EmployeeEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadEmployees();
            LoadLeaves();
        }
    }

    private void OpenDepartmentEditor(int? id)
    {
        using var form = new DepartmentEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadDepartmentFilter();
            LoadDepartments();
            LoadEmployees();
        }
    }

    private void OpenPositionEditor(int? id)
    {
        using var form = new PositionEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadPositions();
            LoadEmployees();
        }
    }

    private void OpenOrderEditor(int? id)
    {
        using var form = new OrderEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) LoadOrders();
    }

    private void OpenLeaveEditor(int? id)
    {
        using var form = new LeaveEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadLeaves();
            LoadEmployees();
        }
    }

    private void OpenUserEditor(int? id)
    {
        using var form = new UserEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
    }
}
