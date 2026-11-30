namespace OtdelKadrov.Forms;

partial class UserEditForm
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

    private void InitializeComponent()
    {
        this.lblLogin = new System.Windows.Forms.Label();
        this._txtLogin = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this._txtPassword = new System.Windows.Forms.TextBox();
        this.lblFullName = new System.Windows.Forms.Label();
        this._txtFullName = new System.Windows.Forms.TextBox();
        this.lblRole = new System.Windows.Forms.Label();
        this._cmbRole = new System.Windows.Forms.ComboBox();
        this._chkActive = new System.Windows.Forms.CheckBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblLogin
        // 
        this.lblLogin.Location = new System.Drawing.Point(20, 22);
        this.lblLogin.Name = "lblLogin";
        this.lblLogin.Size = new System.Drawing.Size(130, 22);
        this.lblLogin.TabIndex = 0;
        this.lblLogin.Text = "Логин *:";
        // 
        // _txtLogin
        // 
        this._txtLogin.Location = new System.Drawing.Point(155, 18);
        this._txtLogin.Name = "_txtLogin";
        this._txtLogin.Size = new System.Drawing.Size(279, 24);
        this._txtLogin.TabIndex = 1;
        // 
        // lblPassword
        // 
        this.lblPassword.Location = new System.Drawing.Point(20, 60);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(130, 22);
        this.lblPassword.TabIndex = 2;
        this.lblPassword.Text = "Пароль *:";
        // 
        // _txtPassword
        // 
        this._txtPassword.Location = new System.Drawing.Point(155, 56);
        this._txtPassword.Name = "_txtPassword";
        this._txtPassword.Size = new System.Drawing.Size(279, 24);
        this._txtPassword.TabIndex = 3;
        this._txtPassword.UseSystemPasswordChar = true;
        // 
        // lblFullName
        // 
        this.lblFullName.Location = new System.Drawing.Point(20, 98);
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Size = new System.Drawing.Size(130, 22);
        this.lblFullName.TabIndex = 4;
        this.lblFullName.Text = "ФИО *:";
        // 
        // _txtFullName
        // 
        this._txtFullName.Location = new System.Drawing.Point(155, 94);
        this._txtFullName.Name = "_txtFullName";
        this._txtFullName.Size = new System.Drawing.Size(279, 24);
        this._txtFullName.TabIndex = 5;
        // 
        // lblRole
        // 
        this.lblRole.Location = new System.Drawing.Point(20, 136);
        this.lblRole.Name = "lblRole";
        this.lblRole.Size = new System.Drawing.Size(130, 22);
        this.lblRole.TabIndex = 6;
        this.lblRole.Text = "Роль *:";
        // 
        // _cmbRole
        // 
        this._cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbRole.Items.AddRange(new object[] { "Администратор (Admin)", "Пользователь (User)" });
        this._cmbRole.Location = new System.Drawing.Point(155, 132);
        this._cmbRole.Name = "_cmbRole";
        this._cmbRole.Size = new System.Drawing.Size(279, 25);
        this._cmbRole.TabIndex = 7;
        // 
        // _chkActive
        // 
        this._chkActive.AutoSize = true;
        this._chkActive.Checked = true;
        this._chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
        this._chkActive.Location = new System.Drawing.Point(155, 172);
        this._chkActive.Name = "_chkActive";
        this._chkActive.Size = new System.Drawing.Size(172, 21);
        this._chkActive.TabIndex = 8;
        this._chkActive.Text = "Учётная запись активна";
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(226, 212);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(105, 34);
        this.btnSave.TabIndex = 9;
        this.btnSave.Text = "Сохранить";
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(339, 212);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 34);
        this.btnCancel.TabIndex = 10;
        this.btnCancel.Text = "Отмена";
        // 
        // UserEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(460, 265);
        this.Controls.Add(this.lblLogin);
        this.Controls.Add(this._txtLogin);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this._txtPassword);
        this.Controls.Add(this.lblFullName);
        this.Controls.Add(this._txtFullName);
        this.Controls.Add(this.lblRole);
        this.Controls.Add(this._cmbRole);
        this.Controls.Add(this._chkActive);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "UserEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Пользователь системы";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblLogin;
    private System.Windows.Forms.TextBox _txtLogin;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox _txtPassword;
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox _txtFullName;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox _cmbRole;
    private System.Windows.Forms.CheckBox _chkActive;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
