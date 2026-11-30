namespace OtdelKadrov.Forms;

partial class LeaveEditForm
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
        this.lblEmployee = new System.Windows.Forms.Label();
        this._cmbEmployee = new System.Windows.Forms.ComboBox();
        this.lblType = new System.Windows.Forms.Label();
        this._cmbType = new System.Windows.Forms.ComboBox();
        this.lblStart = new System.Windows.Forms.Label();
        this._dtpStart = new System.Windows.Forms.DateTimePicker();
        this.lblEnd = new System.Windows.Forms.Label();
        this._dtpEnd = new System.Windows.Forms.DateTimePicker();
        this.lblNote = new System.Windows.Forms.Label();
        this._txtNote = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblEmployee
        // 
        this.lblEmployee.Location = new System.Drawing.Point(20, 22);
        this.lblEmployee.Name = "lblEmployee";
        this.lblEmployee.Size = new System.Drawing.Size(130, 22);
        this.lblEmployee.TabIndex = 0;
        this.lblEmployee.Text = "Сотрудник *:";
        // 
        // _cmbEmployee
        // 
        this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbEmployee.Location = new System.Drawing.Point(155, 18);
        this._cmbEmployee.Name = "_cmbEmployee";
        this._cmbEmployee.Size = new System.Drawing.Size(284, 25);
        this._cmbEmployee.TabIndex = 1;
        // 
        // lblType
        // 
        this.lblType.Location = new System.Drawing.Point(20, 60);
        this.lblType.Name = "lblType";
        this.lblType.Size = new System.Drawing.Size(130, 22);
        this.lblType.TabIndex = 2;
        this.lblType.Text = "Вид отсутствия *:";
        // 
        // _cmbType
        // 
        this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbType.Items.AddRange(new object[] { "Ежегодный отпуск", "Учебный отпуск", "Больничный", "Без сохранения з/п" });
        this._cmbType.Location = new System.Drawing.Point(155, 56);
        this._cmbType.Name = "_cmbType";
        this._cmbType.Size = new System.Drawing.Size(284, 25);
        this._cmbType.TabIndex = 3;
        // 
        // lblStart
        // 
        this.lblStart.Location = new System.Drawing.Point(20, 98);
        this.lblStart.Name = "lblStart";
        this.lblStart.Size = new System.Drawing.Size(130, 22);
        this.lblStart.TabIndex = 4;
        this.lblStart.Text = "Дата начала:";
        // 
        // _dtpStart
        // 
        this._dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpStart.Location = new System.Drawing.Point(155, 94);
        this._dtpStart.Name = "_dtpStart";
        this._dtpStart.Size = new System.Drawing.Size(284, 24);
        this._dtpStart.TabIndex = 5;
        // 
        // lblEnd
        // 
        this.lblEnd.Location = new System.Drawing.Point(20, 136);
        this.lblEnd.Name = "lblEnd";
        this.lblEnd.Size = new System.Drawing.Size(130, 22);
        this.lblEnd.TabIndex = 6;
        this.lblEnd.Text = "Дата окончания:";
        // 
        // _dtpEnd
        // 
        this._dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpEnd.Location = new System.Drawing.Point(155, 132);
        this._dtpEnd.Name = "_dtpEnd";
        this._dtpEnd.Size = new System.Drawing.Size(284, 24);
        this._dtpEnd.TabIndex = 7;
        // 
        // lblNote
        // 
        this.lblNote.Location = new System.Drawing.Point(20, 174);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(130, 22);
        this.lblNote.TabIndex = 8;
        this.lblNote.Text = "Примечание:";
        // 
        // _txtNote
        // 
        this._txtNote.Location = new System.Drawing.Point(155, 170);
        this._txtNote.Multiline = true;
        this._txtNote.Name = "_txtNote";
        this._txtNote.Size = new System.Drawing.Size(284, 56);
        this._txtNote.TabIndex = 9;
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
        // LeaveEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(465, 295);
        this.Controls.Add(this.lblEmployee);
        this.Controls.Add(this._cmbEmployee);
        this.Controls.Add(this.lblType);
        this.Controls.Add(this._cmbType);
        this.Controls.Add(this.lblStart);
        this.Controls.Add(this._dtpStart);
        this.Controls.Add(this.lblEnd);
        this.Controls.Add(this._dtpEnd);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this._txtNote);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LeaveEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Отпуск / больничный";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblEmployee;
    private System.Windows.Forms.ComboBox _cmbEmployee;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.ComboBox _cmbType;
    private System.Windows.Forms.Label lblStart;
    private System.Windows.Forms.DateTimePicker _dtpStart;
    private System.Windows.Forms.Label lblEnd;
    private System.Windows.Forms.DateTimePicker _dtpEnd;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.TextBox _txtNote;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
