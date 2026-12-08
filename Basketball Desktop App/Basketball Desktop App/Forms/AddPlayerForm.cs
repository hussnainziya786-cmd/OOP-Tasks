using System;
using System.Windows.Forms;
using BasketballDesktopApp.Models;
using BasketballDesktopApp.Services;

namespace BasketballDesktopApp.Forms
{
    public partial class AddPlayerForm : Form
    {
        private readonly PlayerRepository _repo;

        public AddPlayerForm(PlayerRepository repo)
        {
            InitializeComponent();
            _repo = repo;
            cmbPosition.Items.AddRange(PlayerFactory.Positions);
            cmbPosition.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblError.Text = "Please enter the player name.";
                txtName.Focus();
                return;
            }

            try
            {
                // The factory creates a Guard, Forward or Center depending on the position
                Player player = PlayerFactory.Create(
                    txtName.Text,
                    cmbPosition.SelectedItem.ToString(),
                    (int)numJersey.Value,
                    (int)numGames.Value,
                    (int)numPoints.Value,
                    (int)numRebounds.Value,
                    (int)numAssists.Value);

                _repo.Add(player);                     // throws if the jersey number is already used
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                lblError.Text = ex.Message;
                numJersey.Focus();
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message;
            }
        }
    }
}
