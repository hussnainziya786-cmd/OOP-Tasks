using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using BasketballDesktopApp.Models;
using BasketballDesktopApp.Services;

namespace BasketballDesktopApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly PlayerRepository _repo = new PlayerRepository();
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(dgvPlayers);
            SetupColumns();

            cmbPosition.Items.Add("All");
            cmbPosition.Items.AddRange(PlayerFactory.Positions);
            lblUser.Text = "Logged in as: admin";
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _repo.Load();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not read players.txt: " + ex.Message,
                    "File error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbPosition.SelectedIndex = 0;   
            RefreshStats();
        }

        private void SetupColumns()
        {
            dgvPlayers.Columns.Add("colJersey", "Jersey");
            dgvPlayers.Columns.Add("colName", "Name");
            dgvPlayers.Columns.Add("colPos", "Position");
            dgvPlayers.Columns.Add("colRole", "Role");
            dgvPlayers.Columns.Add("colGames", "Games");
            dgvPlayers.Columns.Add("colPoints", "Points");
            dgvPlayers.Columns.Add("colPpg", "PPG");
            dgvPlayers.Columns.Add("colReb", "Rebounds");
            dgvPlayers.Columns.Add("colAst", "Assists");
            dgvPlayers.Columns.Add("colRating", "Rating");

            dgvPlayers.Columns["colName"].FillWeight = 170;
            dgvPlayers.Columns["colRole"].FillWeight = 110;
            dgvPlayers.Columns["colPpg"].DefaultCellStyle.Format = "F1";
            dgvPlayers.Columns["colRating"].DefaultCellStyle.Format = "F1";

            foreach (DataGridViewColumn col in dgvPlayers.Columns)
            {
                if (col.Name != "colName" && col.Name != "colRole")
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void ShowPlayers(IEnumerable<Player> players)
        {
            dgvPlayers.Rows.Clear();
            foreach (Player p in players)
            {
              
                dgvPlayers.Rows.Add(p.JerseyNo, p.Name, p.Position, p.GetRole(),
                    p.GamesPlayed, p.TotalPoints, p.PointsPerGame,
                    p.Rebounds, p.Assists, p.CalculateRating());
            }
        }

        private void ApplyFilter()
        {
            string selected = cmbPosition.SelectedItem == null ? "All" : cmbPosition.SelectedItem.ToString();
            if (selected == "All")
                ShowPlayers(_repo.Players);
            else
                ShowPlayers(_repo.GetByPosition(selected));
        }

        private void RefreshStats()
        {
            lblTotalPlayers.Text = _repo.Players.Count.ToString();
            lblTotalPoints.Text = _repo.GetTotalPoints().ToString();

            Player best = _repo.GetBestScorer();
            lblBestScorer.Text = best == null ? "-" : best.Name + " (" + best.TotalPoints + " pts)";

            Player top = _repo.GetTopRated();
            lblTopRated.Text = top == null ? "-" : top.Name + " (" + top.CalculateRating().ToString("F1") + ")";
        }

        private void RefreshAll()
        {
            ApplyFilter();
            RefreshStats();
        }

        private void SaveData()
        {
            try
            {
                _repo.Save();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save data: " + ex.Message, "File error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Could not save data: " + ex.Message, "File error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Player GetSelectedPlayer()
        {
            if (dgvPlayers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a player from the table first.",
                    "No player selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            int jersey = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["colJersey"].Value);
            return _repo.FindByJersey(jersey);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (AddPlayerForm form = new AddPlayerForm(_repo))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    SaveData();
                    RefreshAll();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Player p = GetSelectedPlayer();
            if (p == null)
                return;

            using (UpdateStatsForm form = new UpdateStatsForm(p))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    SaveData();
                    RefreshAll();
                }
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            Player p = GetSelectedPlayer();
            if (p == null)
                return;

            MessageBox.Show(p.GetSummary(), "Player Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvPlayers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnDetails_Click(sender, EventArgs.Empty);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            Player p = GetSelectedPlayer();
            if (p == null)
                return;

            DialogResult answer = MessageBox.Show(
                "Remove " + p.Name + " (#" + p.JerseyNo + ") from the team?",
                "Confirm remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                _repo.Remove(p);
                SaveData();
                RefreshAll();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int jersey;
            if (!int.TryParse(txtSearch.Text.Trim(), out jersey))
            {
                MessageBox.Show("Please enter a valid jersey number.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSearch.Focus();
                return;
            }

            Player p = _repo.FindByJersey(jersey);
            if (p == null)
            {
                MessageBox.Show("No player found with jersey number " + jersey + ".", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowPlayers(new List<Player> { p });
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (cmbPosition.SelectedIndex != 0)
                cmbPosition.SelectedIndex = 0;     
            else
                ApplyFilter();
        }

        private void cmbPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ApplyFilter();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }
    }
}
