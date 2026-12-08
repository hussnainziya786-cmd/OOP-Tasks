namespace BasketballDesktopApp.Forms
{
    partial class UpdateStatsForm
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
            this.lblPlayer = new System.Windows.Forms.Label();
            this.lblGames = new System.Windows.Forms.Label();
            this.numGames = new System.Windows.Forms.NumericUpDown();
            this.lblPoints = new System.Windows.Forms.Label();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lblRebounds = new System.Windows.Forms.Label();
            this.numRebounds = new System.Windows.Forms.NumericUpDown();
            this.lblAssists = new System.Windows.Forms.Label();
            this.numAssists = new System.Windows.Forms.NumericUpDown();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(126, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Update Stats";
            // 
            // lblPlayer
            // 
            this.lblPlayer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPlayer.ForeColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.lblPlayer.Location = new System.Drawing.Point(26, 66);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(348, 24);
            this.lblPlayer.TabIndex = 21;
            this.lblPlayer.Text = "Player";
            // 
            // lblGames
            // 
            this.lblGames.AutoSize = true;
            this.lblGames.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGames.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGames.Location = new System.Drawing.Point(28, 106);
            this.lblGames.Name = "lblGames";
            this.lblGames.Size = new System.Drawing.Size(122, 17);
            this.lblGames.TabIndex = 22;
            this.lblGames.Text = "Games in this update";
            // 
            // numGames
            // 
            this.numGames.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numGames.Location = new System.Drawing.Point(26, 128);
            this.numGames.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numGames.Name = "numGames";
            this.numGames.Size = new System.Drawing.Size(160, 26);
            this.numGames.TabIndex = 0;
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPoints.Location = new System.Drawing.Point(216, 106);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(81, 17);
            this.lblPoints.TabIndex = 23;
            this.lblPoints.Text = "Points scored";
            // 
            // numPoints
            // 
            this.numPoints.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numPoints.Location = new System.Drawing.Point(214, 128);
            this.numPoints.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPoints.Name = "numPoints";
            this.numPoints.Size = new System.Drawing.Size(160, 26);
            this.numPoints.TabIndex = 1;
            // 
            // lblRebounds
            // 
            this.lblRebounds.AutoSize = true;
            this.lblRebounds.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRebounds.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblRebounds.Location = new System.Drawing.Point(28, 176);
            this.lblRebounds.Name = "lblRebounds";
            this.lblRebounds.Size = new System.Drawing.Size(61, 17);
            this.lblRebounds.TabIndex = 24;
            this.lblRebounds.Text = "Rebounds";
            // 
            // numRebounds
            // 
            this.numRebounds.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numRebounds.Location = new System.Drawing.Point(26, 198);
            this.numRebounds.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numRebounds.Name = "numRebounds";
            this.numRebounds.Size = new System.Drawing.Size(160, 26);
            this.numRebounds.TabIndex = 2;
            // 
            // lblAssists
            // 
            this.lblAssists.AutoSize = true;
            this.lblAssists.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAssists.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblAssists.Location = new System.Drawing.Point(216, 176);
            this.lblAssists.Name = "lblAssists";
            this.lblAssists.Size = new System.Drawing.Size(44, 17);
            this.lblAssists.TabIndex = 25;
            this.lblAssists.Text = "Assists";
            // 
            // numAssists
            // 
            this.numAssists.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numAssists.Location = new System.Drawing.Point(214, 198);
            this.numAssists.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAssists.Name = "numAssists";
            this.numAssists.Size = new System.Drawing.Size(160, 26);
            this.numAssists.TabIndex = 3;
            // 
            // lblNote
            // 
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblNote.Location = new System.Drawing.Point(28, 240);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(346, 20);
            this.lblNote.TabIndex = 26;
            this.lblNote.Text = "These numbers are added to the player's current stats.";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(26, 274);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(168, 42);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Update";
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
            this.btnCancel.Location = new System.Drawing.Point(206, 274);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(168, 42);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // UpdateStatsForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(400, 338);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.numAssists);
            this.Controls.Add(this.lblAssists);
            this.Controls.Add(this.numRebounds);
            this.Controls.Add(this.lblRebounds);
            this.Controls.Add(this.numPoints);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.numGames);
            this.Controls.Add(this.lblGames);
            this.Controls.Add(this.lblPlayer);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateStatsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Update Stats";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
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
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.Label lblGames;
        private System.Windows.Forms.NumericUpDown numGames;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lblRebounds;
        private System.Windows.Forms.NumericUpDown numRebounds;
        private System.Windows.Forms.Label lblAssists;
        private System.Windows.Forms.NumericUpDown numAssists;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
