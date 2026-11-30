namespace OtdelKadrov.Forms;

partial class DepartmentEditForm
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
        this.lblCode = new System.Windows.Forms.Label();
        this._txtCode = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this._txtName = new System.Windows.Forms.TextBox();
        this.lblHead = new System.Windows.Forms.Label();
        this._txtHead = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this._txtPhone = new System.Windows.Forms.TextBox();
        this.lblRoom = new System.Windows.Forms.Label();
        this._txtRoom = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblCode
        // 
        this.lblCode.Location = new System.Drawing.Point(20, 22);
        this.lblCode.Name = "lblCode";
        this.lblCode.Size = new System.Drawing.Size(130, 22);
        this.lblCode.TabIndex = 0;
        this.lblCode.Text = "Код *:";
        // 
        // _txtCode
        // 
        this._txtCode.Location = new System.Drawing.Point(155, 18);
        this._txtCode.Name = "_txtCode";
        this._txtCode.Size = new System.Drawing.Size(279, 24);
        this._txtCode.TabIndex = 1;
        // 
        // lblName
        // 
        this.lblName.Location = new System.Drawing.Point(20, 60);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(130, 22);
        this.lblName.TabIndex = 2;
        this.lblName.Text = "Наименование *:";
        // 
        // _txtName
        // 
        this._txtName.Location = new System.Drawing.Point(155, 56);
        this._txtName.Name = "_txtName";
        this._txtName.Size = new System.Drawing.Size(279, 24);
        this._txtName.TabIndex = 3;
        // 
        // lblHead
        // 
        this.lblHead.Location = new System.Drawing.Point(20, 98);
        this.lblHead.Name = "lblHead";
        this.lblHead.Size = new System.Drawing.Size(130, 22);
        this.lblHead.TabIndex = 4;
        this.lblHead.Text = "Руководитель *:";
        // 
        // _txtHead
        // 
        this._txtHead.Location = new System.Drawing.Point(155, 94);
        this._txtHead.Name = "_txtHead";
        this._txtHead.Size = new System.Drawing.Size(279, 24);
        this._txtHead.TabIndex = 5;
        // 
        // lblPhone
        // 
        this.lblPhone.Location = new System.Drawing.Point(20, 136);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(130, 22);
        this.lblPhone.TabIndex = 6;
        this.lblPhone.Text = "Телефон:";
        // 
        // _txtPhone
        // 
        this._txtPhone.Location = new System.Drawing.Point(155, 132);
        this._txtPhone.Name = "_txtPhone";
        this._txtPhone.Size = new System.Drawing.Size(279, 24);
        this._txtPhone.TabIndex = 7;
        // 
        // lblRoom
        // 
        this.lblRoom.Location = new System.Drawing.Point(20, 174);
        this.lblRoom.Name = "lblRoom";
        this.lblRoom.Size = new System.Drawing.Size(130, 22);
        this.lblRoom.TabIndex = 8;
        this.lblRoom.Text = "Кабинет:";
        // 
        // _txtRoom
        // 
        this._txtRoom.Location = new System.Drawing.Point(155, 170);
        this._txtRoom.Name = "_txtRoom";
        this._txtRoom.Size = new System.Drawing.Size(279, 24);
        this._txtRoom.TabIndex = 9;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(226, 218);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(105, 34);
        this.btnSave.TabIndex = 10;
        this.btnSave.Text = "Сохранить";
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(339, 218);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 34);
        this.btnCancel.TabIndex = 11;
        this.btnCancel.Text = "Отмена";
        // 
        // DepartmentEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(460, 265);
        this.Controls.Add(this.lblCode);
        this.Controls.Add(this._txtCode);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this._txtName);
        this.Controls.Add(this.lblHead);
        this.Controls.Add(this._txtHead);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this._txtPhone);
        this.Controls.Add(this.lblRoom);
        this.Controls.Add(this._txtRoom);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "DepartmentEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Подразделение";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblCode;
    private System.Windows.Forms.TextBox _txtCode;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox _txtName;
    private System.Windows.Forms.Label lblHead;
    private System.Windows.Forms.TextBox _txtHead;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox _txtPhone;
    private System.Windows.Forms.Label lblRoom;
    private System.Windows.Forms.TextBox _txtRoom;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
