namespace OtdelKadrov.Forms;

partial class PositionEditForm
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
        this.lblTitle = new System.Windows.Forms.Label();
        this._txtTitle = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this._cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblSalary = new System.Windows.Forms.Label();
        this._numSalary = new System.Windows.Forms.NumericUpDown();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this._numSalary)).BeginInit();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.Location = new System.Drawing.Point(20, 22);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(125, 22);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Должность *:";
        // 
        // _txtTitle
        // 
        this._txtTitle.Location = new System.Drawing.Point(150, 18);
        this._txtTitle.Name = "_txtTitle";
        this._txtTitle.Size = new System.Drawing.Size(274, 24);
        this._txtTitle.TabIndex = 1;
        // 
        // lblCategory
        // 
        this.lblCategory.Location = new System.Drawing.Point(20, 60);
        this.lblCategory.Name = "lblCategory";
        this.lblCategory.Size = new System.Drawing.Size(125, 22);
        this.lblCategory.TabIndex = 2;
        this.lblCategory.Text = "Категория *:";
        // 
        // _cmbCategory
        // 
        this._cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cmbCategory.Items.AddRange(new object[] { "Администрация", "Преподаватели", "Учебно-вспомогательный персонал", "Обслуживающий персонал" });
        this._cmbCategory.Location = new System.Drawing.Point(150, 56);
        this._cmbCategory.Name = "_cmbCategory";
        this._cmbCategory.Size = new System.Drawing.Size(274, 25);
        this._cmbCategory.TabIndex = 3;
        // 
        // lblSalary
        // 
        this.lblSalary.Location = new System.Drawing.Point(20, 98);
        this.lblSalary.Name = "lblSalary";
        this.lblSalary.Size = new System.Drawing.Size(125, 22);
        this.lblSalary.TabIndex = 4;
        this.lblSalary.Text = "Базовый оклад:";
        // 
        // _numSalary
        // 
        this._numSalary.DecimalPlaces = 2;
        this._numSalary.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        this._numSalary.Location = new System.Drawing.Point(150, 94);
        this._numSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this._numSalary.Name = "_numSalary";
        this._numSalary.Size = new System.Drawing.Size(274, 24);
        this._numSalary.TabIndex = 5;
        this._numSalary.Value = new decimal(new int[] { 35000, 0, 0, 0 });
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(216, 144);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(105, 34);
        this.btnSave.TabIndex = 6;
        this.btnSave.Text = "Сохранить";
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(329, 144);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 34);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Отмена";
        // 
        // PositionEditForm
        // 
        this.AcceptButton = this.btnSave;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(450, 195);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this._txtTitle);
        this.Controls.Add(this.lblCategory);
        this.Controls.Add(this._cmbCategory);
        this.Controls.Add(this.lblSalary);
        this.Controls.Add(this._numSalary);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "PositionEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Должность";
        ((System.ComponentModel.ISupportInitialize)(this._numSalary)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox _txtTitle;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox _cmbCategory;
    private System.Windows.Forms.Label lblSalary;
    private System.Windows.Forms.NumericUpDown _numSalary;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
