namespace OtdelKadrov.Forms;

partial class MainForm
{
    /// <summary>
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Освободить все используемые ресурсы.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    /// <summary>
    /// Требуемый метод для поддержки конструктора — не изменяйте 
    /// содержимое этого метода с помощью редактора кода.
    /// </summary>
    private void InitializeComponent()
    {
        this.header = new System.Windows.Forms.Panel();
        this.rightPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.btnLogout = new System.Windows.Forms.Button();
        this.btnTheme = new System.Windows.Forms.Button();
        this.lblUserInfo = new System.Windows.Forms.Label();
        this.lblHeaderTitle = new System.Windows.Forms.Label();
        this.linkSite = new System.Windows.Forms.LinkLabel();
        this.headerDivider = new System.Windows.Forms.Panel();
        this._tabControl = new System.Windows.Forms.TabControl();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this._statusCountLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this._statusRoleLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this.header.SuspendLayout();
        this.rightPanel.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        // 
        // header
        // 
        this.header.BackColor = System.Drawing.Color.White;
        this.header.Controls.Add(this.rightPanel);
        this.header.Controls.Add(this.lblHeaderTitle);
        this.header.Controls.Add(this.linkSite);
        this.header.Dock = System.Windows.Forms.DockStyle.Top;
        this.header.Location = new System.Drawing.Point(0, 0);
        this.header.Name = "header";
        this.header.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this.header.Size = new System.Drawing.Size(1204, 68);
        this.header.TabIndex = 0;
        // 
        // rightPanel
        // 
        this.rightPanel.AutoSize = true;
        this.rightPanel.BackColor = System.Drawing.Color.Transparent;
        this.rightPanel.Controls.Add(this.btnLogout);
        this.rightPanel.Controls.Add(this.btnTheme);
        this.rightPanel.Controls.Add(this.lblUserInfo);
        this.rightPanel.Dock = System.Windows.Forms.DockStyle.Right;
        this.rightPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.rightPanel.Location = new System.Drawing.Point(804, 10);
        this.rightPanel.Name = "rightPanel";
        this.rightPanel.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this.rightPanel.Size = new System.Drawing.Size(384, 48);
        this.rightPanel.TabIndex = 0;
        this.rightPanel.WrapContents = false;
        // 
        // btnLogout
        // 
        this.btnLogout.AutoSize = true;
        this.btnLogout.Height = 32;
        this.btnLogout.Location = new System.Drawing.Point(229, 8);
        this.btnLogout.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
        this.btnLogout.Name = "btnLogout";
        this.btnLogout.Size = new System.Drawing.Size(152, 32);
        this.btnLogout.TabIndex = 0;
        this.btnLogout.Text = "Сменить пользователя";
        // 
        // btnTheme
        // 
        this.btnTheme.AutoSize = true;
        this.btnTheme.Height = 32;
        this.btnTheme.Location = new System.Drawing.Point(108, 8);
        this.btnTheme.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
        this.btnTheme.Name = "btnTheme";
        this.btnTheme.Size = new System.Drawing.Size(113, 32);
        this.btnTheme.TabIndex = 1;
        this.btnTheme.Text = "Тёмный режим";
        // 
        // lblUserInfo
        // 
        this.lblUserInfo.AutoSize = true;
        this.lblUserInfo.Location = new System.Drawing.Point(3, 7);
        this.lblUserInfo.Margin = new System.Windows.Forms.Padding(0, 1, 8, 0);
        this.lblUserInfo.Name = "lblUserInfo";
        this.lblUserInfo.Size = new System.Drawing.Size(97, 34);
        this.lblUserInfo.TabIndex = 2;
        this.lblUserInfo.Text = "Пользователь\nРоль";
        this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblHeaderTitle
        // 
        this.lblHeaderTitle.AutoSize = true;
        this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        this.lblHeaderTitle.Location = new System.Drawing.Point(16, 10);
        this.lblHeaderTitle.Name = "lblHeaderTitle";
        this.lblHeaderTitle.Size = new System.Drawing.Size(526, 23);
        this.lblHeaderTitle.TabIndex = 1;
        this.lblHeaderTitle.Text = "ГБОУ ПО «Феодосийский политехнический техникум» — Отдел кадров";
        // 
        // linkSite
        // 
        this.linkSite.AutoSize = true;
        this.linkSite.Location = new System.Drawing.Point(17, 38);
        this.linkSite.Name = "linkSite";
        this.linkSite.Size = new System.Drawing.Size(80, 17);
        this.linkSite.TabIndex = 2;
        this.linkSite.TabStop = true;
        this.linkSite.Text = "feopoliteh.ru";
        // 
        // headerDivider
        // 
        this.headerDivider.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerDivider.Location = new System.Drawing.Point(0, 68);
        this.headerDivider.Name = "headerDivider";
        this.headerDivider.Size = new System.Drawing.Size(1204, 1);
        this.headerDivider.TabIndex = 1;
        this.headerDivider.Tag = "divider";
        // 
        // _tabControl
        // 
        this._tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this._tabControl.Location = new System.Drawing.Point(0, 69);
        this._tabControl.Name = "_tabControl";
        this._tabControl.Padding = new System.Drawing.Point(12, 6);
        this._tabControl.SelectedIndex = 0;
        this._tabControl.Size = new System.Drawing.Size(1204, 610);
        this._tabControl.TabIndex = 2;
        // 
        // statusStrip
        // 
        this.statusStrip.BackColor = System.Drawing.Color.White;
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this._statusCountLabel,
        this._statusRoleLabel});
        this.statusStrip.Location = new System.Drawing.Point(0, 679);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(1204, 22);
        this.statusStrip.TabIndex = 3;
        // 
        // _statusCountLabel
        // 
        this._statusCountLabel.Name = "_statusCountLabel";
        this._statusCountLabel.Size = new System.Drawing.Size(130, 17);
        this._statusCountLabel.Text = "Записей в таблице: 0";
        // 
        // _statusRoleLabel
        // 
        this._statusRoleLabel.Name = "_statusRoleLabel";
        this._statusRoleLabel.Size = new System.Drawing.Size(1059, 17);
        this._statusRoleLabel.Spring = true;
        this._statusRoleLabel.Text = "Пользователь";
        this._statusRoleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(1204, 701);
        this.Controls.Add(this._tabControl);
        this.Controls.Add(this.headerDivider);
        this.Controls.Add(this.header);
        this.Controls.Add(this.statusStrip);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.MinimumSize = new System.Drawing.Size(1050, 650);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Отдел кадров — Феодосийский политехнический техникум";
        this.header.ResumeLayout(false);
        this.header.PerformLayout();
        this.rightPanel.ResumeLayout(false);
        this.rightPanel.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel header;
    private System.Windows.Forms.FlowLayoutPanel rightPanel;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Button btnTheme;
    private System.Windows.Forms.Label lblUserInfo;
    private System.Windows.Forms.Label lblHeaderTitle;
    private System.Windows.Forms.LinkLabel linkSite;
    private System.Windows.Forms.Panel headerDivider;
    private System.Windows.Forms.TabControl _tabControl;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel _statusCountLabel;
    private System.Windows.Forms.ToolStripStatusLabel _statusRoleLabel;
}
