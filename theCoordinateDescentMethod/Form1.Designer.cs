namespace CoordDescentFriend {
  partial class CoordinateDescent {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      this.menuMain = new System.Windows.Forms.MenuStrip();
      this.miSolve = new System.Windows.Forms.ToolStripMenuItem();
      this.miGenerate = new System.Windows.Forms.ToolStripMenuItem();
      this.miClear = new System.Windows.Forms.ToolStripMenuItem();
      this.miExit = new System.Windows.Forms.ToolStripMenuItem();
      this.pnlLeft = new System.Windows.Forms.Panel();
      this.gbResultInfo = new System.Windows.Forms.GroupBox();
      this.lblInfo = new System.Windows.Forms.Label();
      this.gbMinVector = new System.Windows.Forms.GroupBox();
      this.lvResult = new System.Windows.Forms.ListView();
      this.colVar = new System.Windows.Forms.ColumnHeader();
      this.colVal = new System.Windows.Forms.ColumnHeader();
      this.gbParams = new System.Windows.Forms.GroupBox();
      this.txtStep = new System.Windows.Forms.TextBox();
      this.lblStep = new System.Windows.Forms.Label();
      this.txtEps = new System.Windows.Forms.TextBox();
      this.lblEps = new System.Windows.Forms.Label();
      this.numSize = new System.Windows.Forms.NumericUpDown();
      this.lblSize = new System.Windows.Forms.Label();
      this.splitRight = new System.Windows.Forms.SplitContainer();
      this.gbMatrixA = new System.Windows.Forms.GroupBox();
      this.dgvA = new System.Windows.Forms.DataGridView();
      this.tblBottom = new System.Windows.Forms.TableLayoutPanel();
      this.gbVectors = new System.Windows.Forms.GroupBox();
      this.dgvBX0 = new System.Windows.Forms.DataGridView();
      this.gbSteps = new System.Windows.Forms.GroupBox();
      this.txtLog = new System.Windows.Forms.TextBox();
      this.menuMain.SuspendLayout();
      this.pnlLeft.SuspendLayout();
      this.gbResultInfo.SuspendLayout();
      this.gbMinVector.SuspendLayout();
      this.gbParams.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
      this.splitRight.Panel1.SuspendLayout();
      this.splitRight.Panel2.SuspendLayout();
      this.splitRight.SuspendLayout();
      this.gbMatrixA.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvA)).BeginInit();
      this.tblBottom.SuspendLayout();
      this.gbVectors.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvBX0)).BeginInit();
      this.gbSteps.SuspendLayout();
      this.SuspendLayout();

      this.menuMain.BackColor = System.Drawing.Color.FromArgb(236, 241, 247);
      this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miSolve,
            this.miGenerate,
            this.miClear,
            this.miExit});
      this.menuMain.Location = new System.Drawing.Point(0, 0);
      this.menuMain.Name = "menuMain";
      this.menuMain.Size = new System.Drawing.Size(1040, 24);
      this.menuMain.TabIndex = 0;

      this.miSolve.Name = "miSolve";
      this.miSolve.Size = new System.Drawing.Size(112, 20);
      this.miSolve.Text = "Найти минимум";
      this.miSolve.Click += new System.EventHandler(this.MiSolve_Click);

      this.miGenerate.Name = "miGenerate";
      this.miGenerate.Size = new System.Drawing.Size(102, 20);
      this.miGenerate.Text = "Сгенерировать";
      this.miGenerate.Click += new System.EventHandler(this.MiGenerate_Click);

      this.miClear.Name = "miClear";
      this.miClear.Size = new System.Drawing.Size(71, 20);
      this.miClear.Text = "Очистить";
      this.miClear.Click += new System.EventHandler(this.MiClear_Click);

      this.miExit.Name = "miExit";
      this.miExit.Size = new System.Drawing.Size(54, 20);
      this.miExit.Text = "Выход";
      this.miExit.Click += new System.EventHandler(this.MiExit_Click);

      this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(246, 248, 251);
      this.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.pnlLeft.Controls.Add(this.gbMinVector);
      this.pnlLeft.Controls.Add(this.gbResultInfo);
      this.pnlLeft.Controls.Add(this.gbParams);
      this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
      this.pnlLeft.Location = new System.Drawing.Point(0, 24);
      this.pnlLeft.Name = "pnlLeft";
      this.pnlLeft.Padding = new System.Windows.Forms.Padding(8);
      this.pnlLeft.Size = new System.Drawing.Size(290, 616);
      this.pnlLeft.TabIndex = 1;

      this.gbParams.Controls.Add(this.txtStep);
      this.gbParams.Controls.Add(this.lblStep);
      this.gbParams.Controls.Add(this.txtEps);
      this.gbParams.Controls.Add(this.lblEps);
      this.gbParams.Controls.Add(this.numSize);
      this.gbParams.Controls.Add(this.lblSize);
      this.gbParams.Dock = System.Windows.Forms.DockStyle.Top;
      this.gbParams.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbParams.Location = new System.Drawing.Point(8, 8);
      this.gbParams.Name = "gbParams";
      this.gbParams.Size = new System.Drawing.Size(272, 126);
      this.gbParams.TabIndex = 0;
      this.gbParams.TabStop = false;
      this.gbParams.Text = "Параметры задачи";

      this.lblSize.AutoSize = true;
      this.lblSize.Location = new System.Drawing.Point(10, 26);
      this.lblSize.Name = "lblSize";
      this.lblSize.Size = new System.Drawing.Size(128, 15);
      this.lblSize.Text = "Размерность N (2..9):";

      this.numSize.Location = new System.Drawing.Point(162, 23);
      this.numSize.Maximum = new decimal(new int[] { 9, 0, 0, 0 });
      this.numSize.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
      this.numSize.Name = "numSize";
      this.numSize.Size = new System.Drawing.Size(96, 23);
      this.numSize.Value = new decimal(new int[] { 8, 0, 0, 0 });
      this.numSize.ValueChanged += new System.EventHandler(this.NumSize_ValueChanged);

      this.lblEps.AutoSize = true;
      this.lblEps.Location = new System.Drawing.Point(10, 58);
      this.lblEps.Name = "lblEps";
      this.lblEps.Size = new System.Drawing.Size(74, 15);
      this.lblEps.Text = "Точность e:";

      this.txtEps.Location = new System.Drawing.Point(162, 55);
      this.txtEps.Name = "txtEps";
      this.txtEps.Size = new System.Drawing.Size(96, 23);
      this.txtEps.Text = "0,0001";

      this.lblStep.AutoSize = true;
      this.lblStep.Location = new System.Drawing.Point(10, 90);
      this.lblStep.Name = "lblStep";
      this.lblStep.Size = new System.Drawing.Size(112, 15);
      this.lblStep.Text = "Начальный шаг h:";

      this.txtStep.Location = new System.Drawing.Point(162, 87);
      this.txtStep.Name = "txtStep";
      this.txtStep.Size = new System.Drawing.Size(96, 23);
      this.txtStep.Text = "1";

      this.gbResultInfo.Controls.Add(this.lblInfo);
      this.gbResultInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.gbResultInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbResultInfo.Location = new System.Drawing.Point(8, 496);
      this.gbResultInfo.Name = "gbResultInfo";
      this.gbResultInfo.Size = new System.Drawing.Size(272, 110);
      this.gbResultInfo.TabIndex = 2;
      this.gbResultInfo.TabStop = false;
      this.gbResultInfo.Text = "Итоги расчёта";

      this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lblInfo.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
      this.lblInfo.ForeColor = System.Drawing.Color.Navy;
      this.lblInfo.Location = new System.Drawing.Point(3, 19);
      this.lblInfo.Name = "lblInfo";
      this.lblInfo.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
      this.lblInfo.Size = new System.Drawing.Size(266, 88);
      this.lblInfo.Text = "Нажмите «Сгенерировать» и «Найти минимум».";

      this.gbMinVector.Controls.Add(this.lvResult);
      this.gbMinVector.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbMinVector.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbMinVector.Location = new System.Drawing.Point(8, 134);
      this.gbMinVector.Name = "gbMinVector";
      this.gbMinVector.Padding = new System.Windows.Forms.Padding(6);
      this.gbMinVector.Size = new System.Drawing.Size(272, 362);
      this.gbMinVector.TabIndex = 1;
      this.gbMinVector.TabStop = false;
      this.gbMinVector.Text = "Найденная точка минимума X";

      this.lvResult.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colVar,
            this.colVal});
      this.lvResult.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lvResult.FullRowSelect = true;
      this.lvResult.GridLines = true;
      this.lvResult.Location = new System.Drawing.Point(6, 22);
      this.lvResult.Name = "lvResult";
      this.lvResult.Size = new System.Drawing.Size(260, 334);
      this.lvResult.UseCompatibleStateImageBehavior = false;
      this.lvResult.View = System.Windows.Forms.View.Details;

      this.colVar.Text = "Координата";
      this.colVar.Width = 95;
      this.colVal.Text = "Значение";
      this.colVal.Width = 155;

      this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitRight.Location = new System.Drawing.Point(290, 24);
      this.splitRight.Name = "splitRight";
      this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
      this.splitRight.Panel1.Controls.Add(this.gbMatrixA);
      this.splitRight.Panel1.Padding = new System.Windows.Forms.Padding(8);
      this.splitRight.Panel2.Controls.Add(this.tblBottom);
      this.splitRight.Panel2.Padding = new System.Windows.Forms.Padding(8);
      this.splitRight.Size = new System.Drawing.Size(750, 616);
      this.splitRight.SplitterDistance = 330;
      this.splitRight.TabIndex = 2;

      this.gbMatrixA.Controls.Add(this.dgvA);
      this.gbMatrixA.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbMatrixA.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbMatrixA.Location = new System.Drawing.Point(8, 8);
      this.gbMatrixA.Name = "gbMatrixA";
      this.gbMatrixA.Padding = new System.Windows.Forms.Padding(6);
      this.gbMatrixA.Size = new System.Drawing.Size(734, 314);
      this.gbMatrixA.TabStop = false;
      this.gbMatrixA.Text = "Матрица A (f(X) = 0.5 · X^T · A · X + B^T · X)";

      this.dgvA.AllowUserToAddRows = false;
      this.dgvA.AllowUserToDeleteRows = false;
      this.dgvA.BackgroundColor = System.Drawing.Color.White;
      this.dgvA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvA.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvA.Location = new System.Drawing.Point(6, 22);
      this.dgvA.Name = "dgvA";
      this.dgvA.RowHeadersWidth = 48;
      this.dgvA.Size = new System.Drawing.Size(722, 286);

      this.tblBottom.ColumnCount = 2;
      this.tblBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
      this.tblBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
      this.tblBottom.Controls.Add(this.gbVectors, 0, 0);
      this.tblBottom.Controls.Add(this.gbSteps, 1, 0);
      this.tblBottom.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tblBottom.Location = new System.Drawing.Point(8, 8);
      this.tblBottom.Name = "tblBottom";
      this.tblBottom.RowCount = 1;
      this.tblBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tblBottom.Size = new System.Drawing.Size(734, 266);

      this.gbVectors.Controls.Add(this.dgvBX0);
      this.gbVectors.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbVectors.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbVectors.Name = "gbVectors";
      this.gbVectors.Padding = new System.Windows.Forms.Padding(6);
      this.gbVectors.TabStop = false;
      this.gbVectors.Text = "Вектор B и старт X0";

      this.dgvBX0.AllowUserToAddRows = false;
      this.dgvBX0.AllowUserToDeleteRows = false;
      this.dgvBX0.BackgroundColor = System.Drawing.Color.White;
      this.dgvBX0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvBX0.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvBX0.Name = "dgvBX0";
      this.dgvBX0.RowHeadersWidth = 48;

      this.gbSteps.Controls.Add(this.txtLog);
      this.gbSteps.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gbSteps.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.gbSteps.Name = "gbSteps";
      this.gbSteps.Padding = new System.Windows.Forms.Padding(6);
      this.gbSteps.TabStop = false;
      this.gbSteps.Text = "Журнал спуска";

      this.txtLog.BackColor = System.Drawing.Color.White;
      this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
      this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
      this.txtLog.Multiline = true;
      this.txtLog.Name = "txtLog";
      this.txtLog.ReadOnly = true;
      this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1040, 640);
      this.Controls.Add(this.splitRight);
      this.Controls.Add(this.pnlLeft);
      this.Controls.Add(this.menuMain);
      this.MainMenuStrip = this.menuMain;
      this.MinimumSize = new System.Drawing.Size(860, 520);
      this.Name = "CoordinateDescent";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Метод покоординатного спуска";
      this.menuMain.ResumeLayout(false);
      this.menuMain.PerformLayout();
      this.pnlLeft.ResumeLayout(false);
      this.gbResultInfo.ResumeLayout(false);
      this.gbMinVector.ResumeLayout(false);
      this.gbParams.ResumeLayout(false);
      this.gbParams.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
      this.splitRight.Panel1.ResumeLayout(false);
      this.splitRight.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
      this.splitRight.ResumeLayout(false);
      this.gbMatrixA.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvA)).EndInit();
      this.tblBottom.ResumeLayout(false);
      this.gbVectors.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvBX0)).EndInit();
      this.gbSteps.ResumeLayout(false);
      this.gbSteps.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuMain;
    private System.Windows.Forms.ToolStripMenuItem miSolve;
    private System.Windows.Forms.ToolStripMenuItem miGenerate;
    private System.Windows.Forms.ToolStripMenuItem miClear;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.Panel pnlLeft;
    private System.Windows.Forms.GroupBox gbParams;
    private System.Windows.Forms.Label lblSize;
    private System.Windows.Forms.NumericUpDown numSize;
    private System.Windows.Forms.Label lblEps;
    private System.Windows.Forms.TextBox txtEps;
    private System.Windows.Forms.Label lblStep;
    private System.Windows.Forms.TextBox txtStep;
    private System.Windows.Forms.GroupBox gbMinVector;
    private System.Windows.Forms.ListView lvResult;
    private System.Windows.Forms.ColumnHeader colVar;
    private System.Windows.Forms.ColumnHeader colVal;
    private System.Windows.Forms.GroupBox gbResultInfo;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.SplitContainer splitRight;
    private System.Windows.Forms.GroupBox gbMatrixA;
    private System.Windows.Forms.DataGridView dgvA;
    private System.Windows.Forms.TableLayoutPanel tblBottom;
    private System.Windows.Forms.GroupBox gbVectors;
    private System.Windows.Forms.DataGridView dgvBX0;
    private System.Windows.Forms.GroupBox gbSteps;
    private System.Windows.Forms.TextBox txtLog;
  }
}

