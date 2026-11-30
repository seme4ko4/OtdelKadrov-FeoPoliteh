namespace OtdelKadrov.Forms;

partial class EmployeeEditForm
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
        this.lblFullName = new System.Windows.Forms.Label();
        this._txtFullName = new System.Windows.Forms.TextBox();
        this.lblBirth = new System.Windows.Forms.Label();
        this._dtpBirth = new System.Windows.Forms.DateTimePicker();
        this.lblGender = new System.Windows.Forms.Label();
        this._cmbGender = new System.Windows.Forms.ComboBox();
        this.lblDepartment = new System.Windows.Forms.Label();
        this._cmbDepartment = new System.Windows.Forms.ComboBox();
        this.lblPosition = new System.Windows.Forms.Label();
        this._cmbPosition = new System.Windows.Forms.ComboBox();
        this.lblHire = new System.Windows.Forms.Label();
        this._dtpHire = new System.Windows.Forms.DateTimePicker();
        this.lblExperience = new System.Windows.Forms.Label();
        this._numExperience = new System.Windows.Forms.NumericUpDown();
        this.lblStatus = new System.Windows.Forms.Label();
        this._cmbStatus = new System.Windows.Forms.ComboBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this._txtPhone = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this._txtEmail = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this._numExperience)).BeginInit();
        this.SuspendLayout();
        // 
        // lblFullName
        // 
        this.lblFullName.Location = new System.Drawing.Point(20, 22);
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Size = new System.Drawing.Size(135, 22);
        this.lblFullName.TabIndex = 0;
        this.lblFullName.Text = "ФИО *:";
        // 
        // _txtFullName
        // 
        this._txtFullName.Location = new System.Drawing.Point(160, 18);
        this._txtFullName.Name = "_txtFullName";
        this._txtFullName.Size = new System.Drawing.Size(284, 24);
        this._txtFullName.TabIndex = 1;
        // 
        // lblBirth
        // 
        this.lblBirth.Location = new System.Drawing.Point(20, 60);
        this.lblBirth.Name = "lblBirth";
        this.lblBirth.Size = new System.Drawing.Size(135, 22);
        this.lblBirth.TabIndex = 2;
        this.lblBirth.Text = "Дата рождения:";
        // 
        // _dtpBirth
        // 
        this._dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpBirth.Location = new System.Drawing.Point(160, 56);
        this._dtpBirth.Name = "_dtpBirth";
        this._dtpBirth.Size = new System.Drawing.Size(284, 24);
        this._dtpBirth.TabIndex = 3;
        this._dtpBirth.Value = new System.DateTime(1990, 1, 1, 0, 0, 0, 0);
        // 
        // lblGender
        // 
        this.lblGender.Location = new System.Drawing.Point(20, 98);
        this.lblGender.Name = "lblGender";
        this.lblGender.Size = new System.Drawing.Size(135, 22);
        this.lblGender.TabIndex = 4;
        this.lblGender.Text = "Пол:";
        // 
        // _cmbGender
        // 
        this._cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbGender.Items.AddRange(new object[] { "Мужской", "Женский" });
        this._cmbGender.Location = new System.Drawing.Point(160, 94);
        this._cmbGender.Name = "_cmbGender";
        this._cmbGender.Size = new System.Drawing.Size(284, 25);
        this._cmbGender.TabIndex = 5;
        // 
        // lblDepartment
        // 
        this.lblDepartment.Location = new System.Drawing.Point(20, 136);
        this.lblDepartment.Name = "lblDepartment";
        this.lblDepartment.Size = new System.Drawing.Size(135, 22);
        this.lblDepartment.TabIndex = 6;
        this.lblDepartment.Text = "Подразделение *:";
        // 
        // _cmbDepartment
        // 
        this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbDepartment.Location = new System.Drawing.Point(160, 132);
        this._cmbDepartment.Name = "_cmbDepartment";
        this._cmbDepartment.Size = new System.Drawing.Size(284, 25);
        this._cmbDepartment.TabIndex = 7;
        // 
        // lblPosition
        // 
        this.lblPosition.Location = new System.Drawing.Point(20, 174);
        this.lblPosition.Name = "lblPosition";
        this.lblPosition.Size = new System.Drawing.Size(135, 22);
        this.lblPosition.TabIndex = 8;
        this.lblPosition.Text = "Должность *:";
        // 
        // _cmbPosition
        // 
        this._cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbPosition.Location = new System.Drawing.Point(160, 170);
        this._cmbPosition.Name = "_cmbPosition";
        this._cmbPosition.Size = new System.Drawing.Size(284, 25);
        this._cmbPosition.TabIndex = 9;
        // 
        // lblHire
        // 
        this.lblHire.Location = new System.Drawing.Point(20, 212);
        this.lblHire.Name = "lblHire";
        this.lblHire.Size = new System.Drawing.Size(135, 22);
        this.lblHire.TabIndex = 10;
        this.lblHire.Text = "Дата приёма:";
        // 
        // _dtpHire
        // 
        this._dtpHire.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpHire.Location = new System.Drawing.Point(160, 208);
        this._dtpHire.Name = "_dtpHire";
        this._dtpHire.Size = new System.Drawing.Size(284, 24);
        this._dtpHire.TabIndex = 11;
        // 
        // lblExperience
        // 
        this.lblExperience.Location = new System.Drawing.Point(20, 250);
        this.lblExperience.Name = "lblExperience";
        this.lblExperience.Size = new System.Drawing.Size(135, 22);
        this.lblExperience.TabIndex = 12;
        this.lblExperience.Text = "Стаж (лет):";
        // 
        // _numExperience
        // 
        this._numExperience.Location = new System.Drawing.Point(160, 246);
        this._numExperience.Maximum = new decimal(new int[] { 70, 0, 0, 0 });
        this._numExperience.Name = "_numExperience";
        this._numExperience.Size = new System.Drawing.Size(284, 24);
        this._numExperience.TabIndex = 13;
        // 
        // lblStatus
        // 
        this.lblStatus.Location = new System.Drawing.Point(20, 288);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(135, 22);
        this.lblStatus.TabIndex = 14;
        this.lblStatus.Text = "Статус:";
        // 
        // _cmbStatus
        // 
        this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbStatus.Items.AddRange(new object[] { "Работает", "В отпуске", "На больничном", "Уволен" });
        this._cmbStatus.Location = new System.Drawing.Point(160, 284);
        this._cmbStatus.Name = "_cmbStatus";
        this._cmbStatus.Size = new System.Drawing.Size(284, 25);
        this._cmbStatus.TabIndex = 15;
        // 
        // lblPhone
        // 
        this.lblPhone.Location = new System.Drawing.Point(20, 326);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(135, 22);
        this.lblPhone.TabIndex = 16;
        this.lblPhone.Text = "Телефон:";
        // 
        // _txtPhone
        // 
        this._txtPhone.Location = new System.Drawing.Point(160, 322);
        this._txtPhone.Name = "_txtPhone";
        this._txtPhone.Size = new System.Drawing.Size(284, 24);
        this._txtPhone.TabIndex = 17;
        // 
        // lblEmail
        // 
        this.lblEmail.Location = new System.Drawing.Point(20, 364);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(135, 22);
        this.lblEmail.TabIndex = 18;
        this.lblEmail.Text = "E-mail:";
        // 
        // _txtEmail
        // 
        this._txtEmail.Location = new System.Drawing.Point(160, 360);
        this._txtEmail.Name = "_txtEmail";
        this._txtEmail.Size = new System.Drawing.Size(284, 24);
        this._txtEmail.TabIndex = 19;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(236, 412);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(105, 34);
        this.btnSave.TabIndex = 20;
        this.btnSave.Text = "Сохранить";
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(349, 412);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 34);
        this.btnCancel.TabIndex = 21;
        this.btnCancel.Text = "Отмена";
        // 
        // EmployeeEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(470, 455);
        this.Controls.Add(this.lblFullName);
        this.Controls.Add(this._txtFullName);
        this.Controls.Add(this.lblBirth);
        this.Controls.Add(this._dtpBirth);
        this.Controls.Add(this.lblGender);
        this.Controls.Add(this._cmbGender);
        this.Controls.Add(this.lblDepartment);
        this.Controls.Add(this._cmbDepartment);
        this.Controls.Add(this.lblPosition);
        this.Controls.Add(this._cmbPosition);
        this.Controls.Add(this.lblHire);
        this.Controls.Add(this._dtpHire);
        this.Controls.Add(this.lblExperience);
        this.Controls.Add(this._numExperience);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this._cmbStatus);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this._txtPhone);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this._txtEmail);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "EmployeeEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Карточка сотрудника";
        ((System.ComponentModel.ISupportInitialize)(this._numExperience)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox _txtFullName;
    private System.Windows.Forms.Label lblBirth;
    private System.Windows.Forms.DateTimePicker _dtpBirth;
    private System.Windows.Forms.Label lblGender;
    private System.Windows.Forms.ComboBox _cmbGender;
    private System.Windows.Forms.Label lblDepartment;
    private System.Windows.Forms.ComboBox _cmbDepartment;
    private System.Windows.Forms.Label lblPosition;
    private System.Windows.Forms.ComboBox _cmbPosition;
    private System.Windows.Forms.Label lblHire;
    private System.Windows.Forms.DateTimePicker _dtpHire;
    private System.Windows.Forms.Label lblExperience;
    private System.Windows.Forms.NumericUpDown _numExperience;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox _cmbStatus;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox _txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox _txtEmail;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
