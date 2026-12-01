namespace OtdelKadrov;

/// <summary>
/// Менеджер оформления приложения: полностью белый (светлый) и тёмный режимы, единый стиль кнопок.
/// </summary>
public static class ThemeManager
{
    // Флаг текущего режима оформления: false — светлый (белый), true — тёмный
    public static bool IsDark { get; set; }

    // Палитра цветов, автоматически подстраиваемая под выбранную тему
    public static Color WindowBack => IsDark ? Color.FromArgb(28, 28, 30) : Color.White;
    public static Color SurfaceBack => IsDark ? Color.FromArgb(36, 36, 39) : Color.White;
    public static Color InputBack => IsDark ? Color.FromArgb(48, 48, 52) : Color.White;
    public static Color ButtonBack => IsDark ? Color.FromArgb(56, 56, 60) : Color.FromArgb(242, 242, 242);
    public static Color ButtonBorder => IsDark ? Color.FromArgb(88, 88, 94) : Color.FromArgb(204, 204, 204);
    public static Color TextPrimary => IsDark ? Color.FromArgb(238, 238, 240) : Color.FromArgb(30, 30, 30);
    public static Color TextMuted => IsDark ? Color.FromArgb(175, 175, 182) : Color.FromArgb(100, 100, 100);
    public static Color LinkColor => IsDark ? Color.FromArgb(130, 180, 245) : Color.FromArgb(35, 90, 165);
    public static Color DividerColor => IsDark ? Color.FromArgb(58, 58, 62) : Color.FromArgb(224, 224, 224);

    /// <summary>
    /// Применяет текущую тему ко всем элементам формы.
    /// </summary>
    public static void Apply(Form form)
    {
        // Задаём базовый фон и цвет текста самой формы, затем рекурсивно обходим все дочерние элементы
        form.BackColor = WindowBack;
        form.ForeColor = TextPrimary;
        ApplyToCollection(form.Controls);
    }

    // Рекурсивный обход всех вложенных контейнеров и элементов управления
    private static void ApplyToCollection(Control.ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            ApplyToControl(c);
            if (c.HasChildren)
            {
                ApplyToCollection(c.Controls);
            }
        }
    }

    // Настройка внешнего вида конкретного элемента управления в зависимости от его типа
    private static void ApplyToControl(Control c)
    {
        switch (c)
        {
            case DataGridView grid:
                ApplyGridTheme(grid);
                break;

            case StatusStrip status:
                status.BackColor = SurfaceBack;
                status.ForeColor = TextPrimary;
                foreach (ToolStripItem item in status.Items)
                {
                    item.ForeColor = TextPrimary;
                }
                break;

            case Button btn:
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = ButtonBack;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = ButtonBorder;
                btn.Cursor = Cursors.Hand;
                break;

            case LinkLabel link:
                link.LinkColor = LinkColor;
                link.ActiveLinkColor = TextPrimary;
                link.BackColor = Color.Transparent;
                break;

            case Label lbl when lbl.ForeColor == Color.Firebrick:
                // Сохраняем красный цвет для текста ошибок на форме входа
                break;

            case Label lbl:
                lbl.ForeColor = lbl.Tag as string == "muted" ? TextMuted : TextPrimary;
                break;

            case TextBox txt:
                txt.BackColor = InputBack;
                txt.ForeColor = TextPrimary;
                txt.BorderStyle = BorderStyle.FixedSingle;
                break;

            case ComboBox cmb:
                cmb.BackColor = InputBack;
                cmb.ForeColor = TextPrimary;
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.DrawMode = DrawMode.OwnerDrawFixed;
                cmb.DrawItem -= ComboBox_DrawItem;
                cmb.DrawItem += ComboBox_DrawItem;
                cmb.Invalidate();
                break;

            case NumericUpDown num:
                num.BackColor = InputBack;
                num.ForeColor = TextPrimary;
                break;

            case TabPage page:
                page.BackColor = WindowBack;
                page.ForeColor = TextPrimary;
                break;

            case TabControl tab:
                tab.BackColor = WindowBack;
                tab.ForeColor = TextPrimary;
                tab.Invalidate();
                break;

            case Panel panel when panel.Tag as string == "divider":
                panel.BackColor = DividerColor;
                break;

            case Panel or GroupBox:
                c.BackColor = SurfaceBack;
                c.ForeColor = TextPrimary;
                break;

            default:
                c.ForeColor = TextPrimary;
                break;
        }
    }

    // Настройка цветовой схемы для таблиц DataGridView (заголовки, строки, чередование и выделение)
    private static void ApplyGridTheme(DataGridView grid)
    {
        grid.BackgroundColor = WindowBack;
        grid.GridColor = DividerColor;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersDefaultCellStyle.BackColor = IsDark ? Color.FromArgb(46, 46, 50) : Color.FromArgb(245, 245, 245);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextPrimary;

        grid.DefaultCellStyle.BackColor = IsDark ? Color.FromArgb(32, 32, 35) : Color.White;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.SelectionBackColor = IsDark ? Color.FromArgb(68, 88, 118) : Color.FromArgb(224, 234, 246);
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;

        grid.AlternatingRowsDefaultCellStyle.BackColor = IsDark ? Color.FromArgb(39, 39, 43) : Color.FromArgb(249, 249, 249);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = grid.DefaultCellStyle.SelectionBackColor;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;
    }

    // Пользовательская отрисовка ComboBox, чтобы фон и текст оставались тёмными в тёмной теме
    private static void ComboBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox cmb || e.Index < 0) return;

        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color back = selected
            ? (IsDark ? Color.FromArgb(68, 88, 118) : Color.FromArgb(224, 234, 246))
            : InputBack;

        using var bgBrush = new SolidBrush(back);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        string text = cmb.GetItemText(cmb.Items[e.Index]);
        TextRenderer.DrawText(
            e.Graphics,
            text,
            cmb.Font,
            e.Bounds,
            TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>
/// TabControl с поддержкой светлой и тёмной темы без белых системных полос.
/// </summary>
public sealed class ThemedTabControl : TabControl
{
    public ThemedTabControl()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Заливаем весь фон контрола (включая область справа от вкладок) цветом текущей темы
        using var windowBrush = new SolidBrush(ThemeManager.WindowBack);
        e.Graphics.FillRectangle(windowBrush, ClientRectangle);

        if (TabCount == 0) return;

        // Рисуем линию под вкладками
        var firstRect = GetTabRect(0);
        int lineY = firstRect.Bottom;
        using var borderPen = new Pen(ThemeManager.DividerColor);
        e.Graphics.DrawLine(borderPen, 0, lineY, Width, lineY);

        // Отрисовываем каждый корешок вкладки
        for (int i = 0; i < TabCount; i++)
        {
            var rect = GetTabRect(i);
            bool isSelected = SelectedIndex == i;

            Color tabBack = isSelected
                ? (ThemeManager.IsDark ? Color.FromArgb(52, 54, 58) : Color.White)
                : (ThemeManager.IsDark ? Color.FromArgb(34, 34, 38) : Color.FromArgb(242, 242, 242));

            using var tabBrush = new SolidBrush(tabBack);
            e.Graphics.FillRectangle(tabBrush, rect);
            e.Graphics.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);

            if (isSelected)
            {
                // Скрываем нижнюю границу у активной вкладки
                using var hideBottomPen = new Pen(tabBack);
                e.Graphics.DrawLine(hideBottomPen, rect.X + 1, rect.Bottom, rect.Right - 1, rect.Bottom);
            }

            using var tabFont = isSelected ? new Font(Font, FontStyle.Bold) : new Font(Font, FontStyle.Regular);
            TextRenderer.DrawText(
                e.Graphics,
                TabPages[i].Text,
                tabFont,
                rect,
                ThemeManager.TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
