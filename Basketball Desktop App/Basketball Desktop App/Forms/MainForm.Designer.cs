namespace BasketballDesktopApp.Forms
{
    partial class MainForm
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
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlCardPlayers = new System.Windows.Forms.Panel();
            this.pnlStrip1 = new System.Windows.Forms.Panel();
            this.lblPlayersTitle = new System.Windows.Forms.Label();
            this.lblTotalPlayers = new System.Windows.Forms.Label();
            this.pnlCardPoints = new System.Windows.Forms.Panel();
            this.pnlStrip2 = new System.Windows.Forms.Panel();
            this.lblPointsTitle = new System.Windows.Forms.Label();
            this.lblTotalPoints = new System.Windows.Forms.Label();
            this.pnlCardBest = new System.Windows.Forms.Panel();
            this.pnlStrip3 = new System.Windows.Forms.Panel();
            this.lblBestTitle = new System.Windows.Forms.Label();
            this.lblBestScorer = new System.Windows.Forms.Label();
            this.pnlCardTop = new System.Windows.Forms.Panel();
            this.pnlStrip4 = new System.Windows.Forms.Panel();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.lblTopRated = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvPlayers = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlCardPlayers.SuspendLayout();
            this.pnlCardPoints.SuspendLayout();
            this.pnlCardBest.SuspendLayout();
            this.pnlCardTop.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlayers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 64);
            this.pnlHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 0);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Basketball Desktop App";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.lblUser.Location = new System.Drawing.Point(845, 23);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(0, 0);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Logged in as: admin";
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.Location = new System.Drawing.Point(985, 16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(95, 32);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.pnlStats.Controls.Add(this.pnlCardTop);
            this.pnlStats.Controls.Add(this.pnlCardBest);
            this.pnlStats.Controls.Add(this.pnlCardPoints);
            this.pnlStats.Controls.Add(this.pnlCardPlayers);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Location = new System.Drawing.Point(0, 64);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(1100, 100);
            this.pnlStats.TabIndex = 2;
            // 
            // pnlCardPlayers
            // 
            this.pnlCardPlayers.BackColor = System.Drawing.Color.White;
            this.pnlCardPlayers.Controls.Add(this.lblTotalPlayers);
            this.pnlCardPlayers.Controls.Add(this.lblPlayersTitle);
            this.pnlCardPlayers.Controls.Add(this.pnlStrip1);
            this.pnlCardPlayers.Location = new System.Drawing.Point(20, 16);
            this.pnlCardPlayers.Name = "pnlCardPlayers";
            this.pnlCardPlayers.Size = new System.Drawing.Size(250, 72);
            this.pnlCardPlayers.TabIndex = 0;
            // 
            // pnlStrip1
            // 
            this.pnlStrip1.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.pnlStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip1.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip1.Name = "pnlStrip1";
            this.pnlStrip1.Size = new System.Drawing.Size(5, 72);
            this.pnlStrip1.TabIndex = 2;
            // 
            // lblPlayersTitle
            // 
            this.lblPlayersTitle.AutoSize = true;
            this.lblPlayersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPlayersTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPlayersTitle.Location = new System.Drawing.Point(16, 10);
            this.lblPlayersTitle.Name = "lblPlayersTitle";
            this.lblPlayersTitle.Size = new System.Drawing.Size(0, 0);
            this.lblPlayersTitle.TabIndex = 0;
            this.lblPlayersTitle.Text = "TOTAL PLAYERS";
            // 
            // lblTotalPlayers
            // 
            this.lblTotalPlayers.AutoEllipsis = true;
            this.lblTotalPlayers.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalPlayers.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotalPlayers.Location = new System.Drawing.Point(14, 32);
            this.lblTotalPlayers.Name = "lblTotalPlayers";
            this.lblTotalPlayers.Size = new System.Drawing.Size(226, 32);
            this.lblTotalPlayers.TabIndex = 1;
            this.lblTotalPlayers.Text = "0";
            this.lblTotalPlayers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardPoints
            // 
            this.pnlCardPoints.BackColor = System.Drawing.Color.White;
            this.pnlCardPoints.Controls.Add(this.lblTotalPoints);
            this.pnlCardPoints.Controls.Add(this.lblPointsTitle);
            this.pnlCardPoints.Controls.Add(this.pnlStrip2);
            this.pnlCardPoints.Location = new System.Drawing.Point(290, 16);
            this.pnlCardPoints.Name = "pnlCardPoints";
            this.pnlCardPoints.Size = new System.Drawing.Size(250, 72);
            this.pnlCardPoints.TabIndex = 1;
            // 
            // pnlStrip2
            // 
            this.pnlStrip2.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.pnlStrip2.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip2.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip2.Name = "pnlStrip2";
            this.pnlStrip2.Size = new System.Drawing.Size(5, 72);
            this.pnlStrip2.TabIndex = 2;
            // 
            // lblPointsTitle
            // 
            this.lblPointsTitle.AutoSize = true;
            this.lblPointsTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPointsTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPointsTitle.Location = new System.Drawing.Point(16, 10);
            this.lblPointsTitle.Name = "lblPointsTitle";
            this.lblPointsTitle.Size = new System.Drawing.Size(0, 0);
            this.lblPointsTitle.TabIndex = 0;
            this.lblPointsTitle.Text = "TEAM POINTS";
            // 
            // lblTotalPoints
            // 
            this.lblTotalPoints.AutoEllipsis = true;
            this.lblTotalPoints.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalPoints.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTotalPoints.Location = new System.Drawing.Point(14, 32);
            this.lblTotalPoints.Name = "lblTotalPoints";
            this.lblTotalPoints.Size = new System.Drawing.Size(226, 32);
            this.lblTotalPoints.TabIndex = 1;
            this.lblTotalPoints.Text = "0";
            this.lblTotalPoints.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardBest
            // 
            this.pnlCardBest.BackColor = System.Drawing.Color.White;
            this.pnlCardBest.Controls.Add(this.lblBestScorer);
            this.pnlCardBest.Controls.Add(this.lblBestTitle);
            this.pnlCardBest.Controls.Add(this.pnlStrip3);
            this.pnlCardBest.Location = new System.Drawing.Point(560, 16);
            this.pnlCardBest.Name = "pnlCardBest";
            this.pnlCardBest.Size = new System.Drawing.Size(250, 72);
            this.pnlCardBest.TabIndex = 2;
            // 
            // pnlStrip3
            // 
            this.pnlStrip3.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.pnlStrip3.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip3.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip3.Name = "pnlStrip3";
            this.pnlStrip3.Size = new System.Drawing.Size(5, 72);
            this.pnlStrip3.TabIndex = 2;
            // 
            // lblBestTitle
            // 
            this.lblBestTitle.AutoSize = true;
            this.lblBestTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBestTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblBestTitle.Location = new System.Drawing.Point(16, 10);
            this.lblBestTitle.Name = "lblBestTitle";
            this.lblBestTitle.Size = new System.Drawing.Size(0, 0);
            this.lblBestTitle.TabIndex = 0;
            this.lblBestTitle.Text = "BEST SCORER";
            // 
            // lblBestScorer
            // 
            this.lblBestScorer.AutoEllipsis = true;
            this.lblBestScorer.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBestScorer.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblBestScorer.Location = new System.Drawing.Point(14, 32);
            this.lblBestScorer.Name = "lblBestScorer";
            this.lblBestScorer.Size = new System.Drawing.Size(226, 32);
            this.lblBestScorer.TabIndex = 1;
            this.lblBestScorer.Text = "-";
            this.lblBestScorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardTop
            // 
            this.pnlCardTop.BackColor = System.Drawing.Color.White;
            this.pnlCardTop.Controls.Add(this.lblTopRated);
            this.pnlCardTop.Controls.Add(this.lblTopTitle);
            this.pnlCardTop.Controls.Add(this.pnlStrip4);
            this.pnlCardTop.Location = new System.Drawing.Point(830, 16);
            this.pnlCardTop.Name = "pnlCardTop";
            this.pnlCardTop.Size = new System.Drawing.Size(250, 72);
            this.pnlCardTop.TabIndex = 3;
            // 
            // pnlStrip4
            // 
            this.pnlStrip4.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.pnlStrip4.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip4.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip4.Name = "pnlStrip4";
            this.pnlStrip4.Size = new System.Drawing.Size(5, 72);
            this.pnlStrip4.TabIndex = 2;
            // 
            // lblTopTitle
            // 
            this.lblTopTitle.AutoSize = true;
            this.lblTopTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTopTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTopTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTopTitle.Name = "lblTopTitle";
            this.lblTopTitle.Size = new System.Drawing.Size(0, 0);
            this.lblTopTitle.TabIndex = 0;
            this.lblTopTitle.Text = "TOP RATED";
            // 
            // lblTopRated
            // 
            this.lblTopRated.AutoEllipsis = true;
            this.lblTopRated.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTopRated.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTopRated.Location = new System.Drawing.Point(14, 32);
            this.lblTopRated.Name = "lblTopRated";
            this.lblTopRated.Size = new System.Drawing.Size(226, 32);
            this.lblTopRated.TabIndex = 1;
            this.lblTopRated.Text = "-";
            this.lblTopRated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.pnlToolbar.Controls.Add(this.btnRemove);
            this.pnlToolbar.Controls.Add(this.btnDetails);
            this.pnlToolbar.Controls.Add(this.btnUpdate);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.cmbPosition);
            this.pnlToolbar.Controls.Add(this.lblFilter);
            this.pnlToolbar.Controls.Add(this.btnShowAll);
            this.pnlToolbar.Controls.Add(this.btnSearch);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.lblSearch);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 164);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1100, 58);
            this.pnlToolbar.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSearch.Location = new System.Drawing.Point(20, 19);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(0, 0);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Jersey No:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(92, 15);
            this.txtSearch.MaxLength = 3;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(70, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSearch.Location = new System.Drawing.Point(170, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 30);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnShowAll.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnShowAll.Location = new System.Drawing.Point(251, 13);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(80, 30);
            this.btnShowAll.TabIndex = 3;
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblFilter.Location = new System.Drawing.Point(362, 19);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(0, 0);
            this.lblFilter.TabIndex = 4;
            this.lblFilter.Text = "Position:";
            // 
            // cmbPosition
            // 
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Location = new System.Drawing.Point(430, 14);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(90, 25);
            this.cmbPosition.TabIndex = 5;
            this.cmbPosition.SelectedIndexChanged += new System.EventHandler(this.cmbPosition_SelectedIndexChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAdd.Location = new System.Drawing.Point(560, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(115, 32);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "+ Add Player";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnUpdate.Location = new System.Drawing.Point(681, 12);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(115, 32);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update Stats";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDetails
            // 
            this.btnDetails.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetails.FlatAppearance.BorderSize = 0;
            this.btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDetails.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnDetails.Location = new System.Drawing.Point(802, 12);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(105, 32);
            this.btnDetails.TabIndex = 8;
            this.btnDetails.Text = "View Details";
            this.btnDetails.UseVisualStyleBackColor = false;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnRemove.Location = new System.Drawing.Point(913, 12);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(90, 32);
            this.btnRemove.TabIndex = 9;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.pnlGrid.Controls.Add(this.dgvPlayers);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(0, 222);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.pnlGrid.Size = new System.Drawing.Size(1100, 438);
            this.pnlGrid.TabIndex = 0;
            // 
            // dgvPlayers
            // 
            this.dgvPlayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPlayers.Location = new System.Drawing.Point(20, 0);
            this.dgvPlayers.Name = "dgvPlayers";
            this.dgvPlayers.Size = new System.Drawing.Size(1060, 418);
            this.dgvPlayers.TabIndex = 0;
            this.dgvPlayers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlayers_CellDoubleClick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1116, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Basketball Desktop App";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlCardPlayers.ResumeLayout(false);
            this.pnlCardPoints.ResumeLayout(false);
            this.pnlCardBest.ResumeLayout(false);
            this.pnlCardTop.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlayers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlCardPlayers;
        private System.Windows.Forms.Panel pnlStrip1;
        private System.Windows.Forms.Label lblPlayersTitle;
        private System.Windows.Forms.Label lblTotalPlayers;
        private System.Windows.Forms.Panel pnlCardPoints;
        private System.Windows.Forms.Panel pnlStrip2;
        private System.Windows.Forms.Label lblPointsTitle;
        private System.Windows.Forms.Label lblTotalPoints;
        private System.Windows.Forms.Panel pnlCardBest;
        private System.Windows.Forms.Panel pnlStrip3;
        private System.Windows.Forms.Label lblBestTitle;
        private System.Windows.Forms.Label lblBestScorer;
        private System.Windows.Forms.Panel pnlCardTop;
        private System.Windows.Forms.Panel pnlStrip4;
        private System.Windows.Forms.Label lblTopTitle;
        private System.Windows.Forms.Label lblTopRated;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbPosition;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvPlayers;
    }
}
