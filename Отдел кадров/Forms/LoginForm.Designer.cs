namespace OtdelKadrov.Forms;

partial class LoginForm
{
    /// <summary>
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Освободить все используемые ресурсы.
    /// </summary>
    /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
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
        this.headerPanel = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSub = new System.Windows.Forms.Label();
        this.headerDivider = new System.Windows.Forms.Panel();
        this.lblLogin = new System.Windows.Forms.Label();
        this._txtLogin = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this._txtPassword = new System.Windows.Forms.TextBox();
        this._chkShowPassword = new System.Windows.Forms.CheckBox();
        this._lblError = new System.Windows.Forms.Label();
        this._btnLogin = new System.Windows.Forms.Button();
        this.grpDemo = new System.Windows.Forms.GroupBox();
        this.btnFillAdmin = new System.Windows.Forms.Button();
        this.btnFillUser = new System.Windows.Forms.Button();
        this.linkSite = new System.Windows.Forms.LinkLabel();
        this.headerPanel.SuspendLayout();
        this.grpDemo.SuspendLayout();
        this.SuspendLayout();
        // 
        // headerPanel
        // 
        this.headerPanel.BackColor = System.Drawing.Color.White;
        this.headerPanel.Controls.Add(this.lblTitle);
        this.headerPanel.Controls.Add(this.lblSub);
        this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerPanel.Location = new System.Drawing.Point(0, 0);
        this.headerPanel.Name = "headerPanel";
        this.headerPanel.Padding = new System.Windows.Forms.Padding(18, 12, 18, 10);
        this.headerPanel.Size = new System.Drawing.Size(460, 82);
        this.headerPanel.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.Location = new System.Drawing.Point(18, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(156, 25);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "ОТДЕЛ КАДРОВ";
        // 
        // lblSub
        // 
        this.lblSub.AutoSize = true;
        this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSub.Location = new System.Drawing.Point(19, 44);
        this.lblSub.Name = "lblSub";
        this.lblSub.Size = new System.Drawing.Size(346, 17);
        this.lblSub.TabIndex = 1;
        this.lblSub.Tag = "muted";
        this.lblSub.Text = "ГБОУ ПО «Феодосийский политехнический техникум»";
        // 
        // headerDivider
        // 
        this.headerDivider.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerDivider.Location = new System.Drawing.Point(0, 82);
        this.headerDivider.Name = "headerDivider";
        this.headerDivider.Size = new System.Drawing.Size(460, 1);
        this.headerDivider.TabIndex = 1;
        this.headerDivider.Tag = "divider";
        // 
        // lblLogin
        // 
        this.lblLogin.AutoSize = true;
        this.lblLogin.Location = new System.Drawing.Point(32, 102);
        this.lblLogin.Name = "lblLogin";
        this.lblLogin.Size = new System.Drawing.Size(47, 17);
        this.lblLogin.TabIndex = 2;
        this.lblLogin.Text = "Логин:";
        // 
        // _txtLogin
        // 
        this._txtLogin.Location = new System.Drawing.Point(32, 125);
        this._txtLogin.Name = "_txtLogin";
        this._txtLogin.Size = new System.Drawing.Size(396, 24);
        this._txtLogin.TabIndex = 3;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new System.Drawing.Point(32, 164);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(57, 17);
        this.lblPassword.TabIndex = 4;
        this.lblPassword.Text = "Пароль:";
        // 
        // _txtPassword
        // 
        this._txtPassword.Location = new System.Drawing.Point(32, 187);
        this._txtPassword.Name = "_txtPassword";
        this._txtPassword.Size = new System.Drawing.Size(396, 24);
        this._txtPassword.TabIndex = 5;
        this._txtPassword.UseSystemPasswordChar = true;
        // 
        // _chkShowPassword
        // 
        this._chkShowPassword.AutoSize = true;
        this._chkShowPassword.Location = new System.Drawing.Point(32, 218);
        this._chkShowPassword.Name = "_chkShowPassword";
        this._chkShowPassword.Size = new System.Drawing.Size(132, 21);
        this._chkShowPassword.TabIndex = 6;
        this._chkShowPassword.Text = "Показать пароль";
        // 
        // _lblError
        // 
        this._lblError.ForeColor = System.Drawing.Color.Firebrick;
        this._lblError.Location = new System.Drawing.Point(32, 246);
        this._lblError.Name = "_lblError";
        this._lblError.Size = new System.Drawing.Size(396, 24);
        this._lblError.TabIndex = 7;
        // 
        // _btnLogin
        // 
        this._btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this._btnLogin.Location = new System.Drawing.Point(32, 272);
        this._btnLogin.Name = "_btnLogin";
        this._btnLogin.Size = new System.Drawing.Size(396, 36);
        this._btnLogin.TabIndex = 8;
        this._btnLogin.Text = "Войти в систему";
        // 
        // grpDemo
        // 
        this.grpDemo.Controls.Add(this.btnFillAdmin);
        this.grpDemo.Controls.Add(this.btnFillUser);
        this.grpDemo.Location = new System.Drawing.Point(32, 320);
        this.grpDemo.Name = "grpDemo";
        this.grpDemo.Size = new System.Drawing.Size(396, 62);
        this.grpDemo.TabIndex = 9;
        this.grpDemo.TabStop = false;
        this.grpDemo.Text = "Тестовые учётные записи (для проверки прав доступа)";
        // 
        // btnFillAdmin
        // 
        this.btnFillAdmin.Location = new System.Drawing.Point(12, 23);
        this.btnFillAdmin.Name = "btnFillAdmin";
        this.btnFillAdmin.Size = new System.Drawing.Size(180, 28);
        this.btnFillAdmin.TabIndex = 0;
        this.btnFillAdmin.Text = "Администратор (admin)";
        // 
        // btnFillUser
        // 
        this.btnFillUser.Location = new System.Drawing.Point(204, 23);
        this.btnFillUser.Name = "btnFillUser";
        this.btnFillUser.Size = new System.Drawing.Size(180, 28);
        this.btnFillUser.TabIndex = 1;
        this.btnFillUser.Text = "Пользователь (user)";
        // 
        // linkSite
        // 
        this.linkSite.AutoSize = true;
        this.linkSite.Location = new System.Drawing.Point(32, 392);
        this.linkSite.Name = "linkSite";
        this.linkSite.Size = new System.Drawing.Size(327, 17);
        this.linkSite.TabIndex = 10;
        this.linkSite.TabStop = true;
        this.linkSite.Text = "Официальный сайт техникума: https://feopoliteh.ru/";
        // 
        // LoginForm
        // 
        this.AcceptButton = this._btnLogin;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(460, 420);
        this.Controls.Add(this.lblLogin);
        this.Controls.Add(this._txtLogin);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this._txtPassword);
        this.Controls.Add(this._chkShowPassword);
        this.Controls.Add(this._lblError);
        this.Controls.Add(this._btnLogin);
        this.Controls.Add(this.grpDemo);
        this.Controls.Add(this.linkSite);
        this.Controls.Add(this.headerDivider);
        this.Controls.Add(this.headerPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Авторизация — Отдел кадров (Феодосийский политехнический техникум)";
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.grpDemo.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel headerDivider;
    private System.Windows.Forms.Label lblLogin;
    private System.Windows.Forms.TextBox _txtLogin;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox _txtPassword;
    private System.Windows.Forms.CheckBox _chkShowPassword;
    private System.Windows.Forms.Label _lblError;
    private System.Windows.Forms.Button _btnLogin;
    private System.Windows.Forms.GroupBox grpDemo;
    private System.Windows.Forms.Button btnFillAdmin;
    private System.Windows.Forms.Button btnFillUser;
    private System.Windows.Forms.LinkLabel linkSite;
}
