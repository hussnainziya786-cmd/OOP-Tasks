using System;
using System.Windows.Forms;
using BasketballDesktopApp.Models;

namespace BasketballDesktopApp.Forms
{
    public partial class UpdateStatsForm : Form
    {
        private readonly Player _player;

        public UpdateStatsForm(Player player)
        {
            InitializeComponent();
            _player = player;
            lblPlayer.Text = player.Name + "   |   #" + player.JerseyNo + "   |   " + player.Position;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int games = (int)numGames.Value;
            int points = (int)numPoints.Value;
            int rebounds = (int)numRebounds.Value;
            int assists = (int)numAssists.Value;

            // Method overloading: two versions of UpdateStats exist in Player
            if (rebounds == 0 && assists == 0)
                _player.UpdateStats(games, points);
            else
                _player.UpdateStats(games, points, rebounds, assists);

            DialogResult = DialogResult.OK;
        }
    }
}
