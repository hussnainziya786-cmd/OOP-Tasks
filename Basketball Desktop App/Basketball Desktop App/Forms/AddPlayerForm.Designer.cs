namespace BasketballDesktopApp.Forms
{
    partial class AddPlayerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.lblJersey = new System.Windows.Forms.Label();
            this.numJersey = new System.Windows.Forms.NumericUpDown();
            this.lblGames = new System.Windows.Forms.Label();
            this.numGames = new System.Windows.Forms.NumericUpDown();
            this.lblPoints = new System.Windows.Forms.Label();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lblRebounds = new System.Windows.Forms.Label();
            this.numRebounds = new System.Windows.Forms.NumericUpDown();
            this.lblAssists = new System.Windows.Forms.Label();
            this.numAssists = new System.Windows.Forms.NumericUpDown();
            this.lblError = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJersey)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRebounds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssists)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(400, 52);
            this.pnlHeader.TabIndex = 20;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(26, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(114, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add Player";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblName.Location = new System.Drawing.Point(28, 70);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(88, 17);
            this.lblName.TabIndex = 21;
            this.lblName.Text = "Player name";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtName.Location = new System.Drawing.Point(26, 92);
            this.txtName.MaxLength = 40;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(348, 26);
            this.txtName.TabIndex = 0;
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPosition.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPosition.Location = new System.Drawing.Point(28, 138);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(56, 17);
            this.lblPosition.TabIndex = 22;
            this.lblPosition.Text = "Position";
            // 
            // cmbPosition
            // 
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Location = new System.Drawing.Point(26, 160);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(160, 28);
            this.cmbPosition.TabIndex = 1;
            // 
            // lblJersey
            // 
            this.lblJersey.AutoSize = true;
            this.lblJersey.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblJersey.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblJersey.Location = new System.Drawing.Point(214, 138);
            this.lblJersey.Name = "lblJersey";
            this.lblJersey.Size = new System.Drawing.Size(88, 17);
            this.lblJersey.TabIndex = 23;
            this.lblJersey.Text = "Jersey number";
            // 
            // numJersey
            // 
            this.numJersey.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numJersey.Location = new System.Drawing.Point(214, 160);
            this.numJersey.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numJersey.Name = "numJersey";
            this.numJersey.Size = new System.Drawing.Size(160, 26);
            this.numJersey.TabIndex = 2;
            // 
            // lblGames
            // 
            this.lblGames.AutoSize = true;
            this.lblGames.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGames.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGames.Location = new System.Drawing.Point(28, 208);
            this.lblGames.Name = "lblGames";
            this.lblGames.Size = new System.Drawing.Size(81, 17);
            this.lblGames.TabIndex = 24;
            this.lblGames.Text = "Games played";
            // 
            // numGames
            // 
            this.numGames.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numGames.Location = new System.Drawing.Point(26, 230);
            this.numGames.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numGames.Name = "numGames";
            this.numGames.Size = new System.Drawing.Size(160, 26);
            this.numGames.TabIndex = 3;
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPoints.Location = new System.Drawing.Point(214, 208);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(73, 17);
            this.lblPoints.TabIndex = 25;
            this.lblPoints.Text = "Total points";
            // 
            // numPoints
            // 
            this.numPoints.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numPoints.Location = new System.Drawing.Point(214, 230);
            this.numPoints.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPoints.Name = "numPoints";
            this.numPoints.Size = new System.Drawing.Size(160, 26);
            this.numPoints.TabIndex = 4;
            // 
            // lblRebounds
            // 
            this.lblRebounds.AutoSize = true;
            this.lblRebounds.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRebounds.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRebounds.Location = new System.Drawing.Point(28, 278);
            this.lblRebounds.Name = "lblRebounds";
            this.lblRebounds.Size = new System.Drawing.Size(98, 17);
            this.lblRebounds.TabIndex = 26;
            this.lblRebounds.Text = "Total rebounds";
            // 
            // numRebounds
            // 
            this.numRebounds.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numRebounds.Location = new System.Drawing.Point(26, 300);
            this.numRebounds.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numRebounds.Name = "numRebounds";
            this.numRebounds.Size = new System.Drawing.Size(160, 26);
            this.numRebounds.TabIndex = 5;
            // 
            // lblAssists
            // 
            this.lblAssists.AutoSize = true;
            this.lblAssists.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAssists.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAssists.Location = new System.Drawing.Point(216, 278);
            this.lblAssists.Name = "lblAssists";
            this.lblAssists.Size = new System.Drawing.Size(81, 17);
            this.lblAssists.TabIndex = 27;
            this.lblAssists.Text = "Total assists";
            // 
            // numAssists
            // 
            this.numAssists.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numAssists.Location = new System.Drawing.Point(214, 300);
            this.numAssists.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAssists.Name = "numAssists";
            this.numAssists.Size = new System.Drawing.Size(160, 26);
            this.numAssists.TabIndex = 6;
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(28, 340);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(346, 20);
            this.lblError.TabIndex = 28;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(26, 372);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(168, 42);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Player";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCancel.Location = new System.Drawing.Point(206, 372);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(168, 42);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // AddPlayerForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(400, 436);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.numAssists);
            this.Controls.Add(this.lblAssists);
            this.Controls.Add(this.numRebounds);
            this.Controls.Add(this.lblRebounds);
            this.Controls.Add(this.numPoints);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.numGames);
            this.Controls.Add(this.lblGames);
            this.Controls.Add(this.numJersey);
            this.Controls.Add(this.lblJersey);
            this.Controls.Add(this.cmbPosition);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddPlayerForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Player";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numJersey)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGames)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRebounds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAssists)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.ComboBox cmbPosition;
        private System.Windows.Forms.Label lblJersey;
        private System.Windows.Forms.NumericUpDown numJersey;
        private System.Windows.Forms.Label lblGames;
        private System.Windows.Forms.NumericUpDown numGames;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lblRebounds;
        private System.Windows.Forms.NumericUpDown numRebounds;
        private System.Windows.Forms.Label lblAssists;
        private System.Windows.Forms.NumericUpDown numAssists;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
