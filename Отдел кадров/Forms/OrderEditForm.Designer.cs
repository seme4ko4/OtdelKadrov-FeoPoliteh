namespace OtdelKadrov.Forms;

partial class OrderEditForm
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
        this.lblNumber = new System.Windows.Forms.Label();
        this._txtNumber = new System.Windows.Forms.TextBox();
        this.lblDate = new System.Windows.Forms.Label();
        this._dtpDate = new System.Windows.Forms.DateTimePicker();
        this.lblType = new System.Windows.Forms.Label();
        this._cmbType = new System.Windows.Forms.ComboBox();
        this.lblEmployee = new System.Windows.Forms.Label();
        this._cmbEmployee = new System.Windows.Forms.ComboBox();
        this.lblReason = new System.Windows.Forms.Label();
        this._txtReason = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblNumber
        // 
        this.lblNumber.Location = new System.Drawing.Point(20, 22);
        this.lblNumber.Name = "lblNumber";
        this.lblNumber.Size = new System.Drawing.Size(130, 22);
        this.lblNumber.TabIndex = 0;
        this.lblNumber.Text = "Номер приказа *:";
        // 
        // _txtNumber
        // 
        this._txtNumber.Location = new System.Drawing.Point(155, 18);
        this._txtNumber.Name = "_txtNumber";
        this._txtNumber.Size = new System.Drawing.Size(284, 24);
        this._txtNumber.TabIndex = 1;
        // 
        // lblDate
        // 
        this.lblDate.Location = new System.Drawing.Point(20, 60);
        this.lblDate.Name = "lblDate";
        this.lblDate.Size = new System.Drawing.Size(130, 22);
        this.lblDate.TabIndex = 2;
        this.lblDate.Text = "Дата приказа:";
        // 
        // _dtpDate
        // 
        this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpDate.Location = new System.Drawing.Point(155, 56);
        this._dtpDate.Name = "_dtpDate";
        this._dtpDate.Size = new System.Drawing.Size(284, 24);
        this._dtpDate.TabIndex = 3;
        // 
        // lblType
        // 
        this.lblType.Location = new System.Drawing.Point(20, 98);
        this.lblType.Name = "lblType";
        this.lblType.Size = new System.Drawing.Size(130, 22);
        this.lblType.TabIndex = 4;
        this.lblType.Text = "Тип приказа *:";
        // 
        // _cmbType
        // 
        this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbType.Items.AddRange(new object[] { "Приём на работу", "Перевод", "Увольнение", "Поощрение", "Командировка" });
        this._cmbType.Location = new System.Drawing.Point(155, 94);
        this._cmbType.Name = "_cmbType";
        this._cmbType.Size = new System.Drawing.Size(284, 25);
        this._cmbType.TabIndex = 5;
        // 
        // lblEmployee
        // 
        this.lblEmployee.Location = new System.Drawing.Point(20, 136);
        this.lblEmployee.Name = "lblEmployee";
        this.lblEmployee.Size = new System.Drawing.Size(130, 22);
        this.lblEmployee.TabIndex = 6;
        this.lblEmployee.Text = "Сотрудник *:";
        // 
        // _cmbEmployee
        // 
        this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbEmployee.Location = new System.Drawing.Point(155, 132);
        this._cmbEmployee.Name = "_cmbEmployee";
        this._cmbEmployee.Size = new System.Drawing.Size(284, 25);
        this._cmbEmployee.TabIndex = 7;
        // 
        // lblReason
        // 
        this.lblReason.Location = new System.Drawing.Point(20, 174);
        this.lblReason.Name = "lblReason";
        this.lblReason.Size = new System.Drawing.Size(130, 22);
        this.lblReason.TabIndex = 8;
        this.lblReason.Text = "Основание:";
        // 
        // _txtReason
        // 
        this._txtReason.Location = new System.Drawing.Point(155, 170);
        this._txtReason.Multiline = true;
        this._txtReason.Name = "_txtReason";
        this._txtReason.Size = new System.Drawing.Size(284, 56);
        this._txtReason.TabIndex = 9;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(231, 240);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(105, 34);
        this.btnSave.TabIndex = 10;
        this.btnSave.Text = "Сохранить";
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(344, 240);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 34);
        this.btnCancel.TabIndex = 11;
        this.btnCancel.Text = "Отмена";
        // 
        // OrderEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(465, 295);
        this.Controls.Add(this.lblNumber);
        this.Controls.Add(this._txtNumber);
        this.Controls.Add(this.lblDate);
        this.Controls.Add(this._dtpDate);
        this.Controls.Add(this.lblType);
        this.Controls.Add(this._cmbType);
        this.Controls.Add(this.lblEmployee);
        this.Controls.Add(this._cmbEmployee);
        this.Controls.Add(this.lblReason);
        this.Controls.Add(this._txtReason);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "OrderEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Кадровый приказ";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNumber;
    private System.Windows.Forms.TextBox _txtNumber;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker _dtpDate;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.ComboBox _cmbType;
    private System.Windows.Forms.Label lblEmployee;
    private System.Windows.Forms.ComboBox _cmbEmployee;
    private System.Windows.Forms.Label lblReason;
    private System.Windows.Forms.TextBox _txtReason;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
