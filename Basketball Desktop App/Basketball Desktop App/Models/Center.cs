using System;

namespace BasketballDesktopApp.Models
{
    // INHERITANCE: Center is a Player (position C)
    public class Center : Player
    {
        public Center(string name, string position, int jerseyNo,
                      int gamesPlayed, int totalPoints, int rebounds, int assists)
            : base(name, position, jerseyNo, gamesPlayed, totalPoints, rebounds, assists)
        {
            if (position != "C")
                throw new ArgumentException("A Center must be C.");
        }

        public override string GetRole()
        {
            return "Center";
        }

        // For centers, rebounds matter most
        public override double CalculateRating()
        {
            return PointsPerGame * 1.0 + ReboundsPerGame * 2.0 + AssistsPerGame * 0.5;
        }

        public override string GetPlayStyle()
        {
            return "Plays near the basket. Key stat: rebounds and inside scoring.";
        }
    }
}
