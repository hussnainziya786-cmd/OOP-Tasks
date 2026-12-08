using System;

namespace BasketballDesktopApp.Models
{
    // INHERITANCE: Forward is a Player (positions SF and PF)
    public class Forward : Player
    {
        public Forward(string name, string position, int jerseyNo,
                       int gamesPlayed, int totalPoints, int rebounds, int assists)
            : base(name, position, jerseyNo, gamesPlayed, totalPoints, rebounds, assists)
        {
            if (position != "SF" && position != "PF")
                throw new ArgumentException("A Forward must be SF or PF.");
        }

        public override string GetRole()
        {
            return "Forward";
        }

        // For forwards, scoring and rebounds both matter
        public override double CalculateRating()
        {
            return PointsPerGame * 1.0 + ReboundsPerGame * 1.5 + AssistsPerGame * 1.0;
        }

        public override string GetPlayStyle()
        {
            return "All-round scorer who attacks the basket. Key stats: points and rebounds.";
        }
    }
}
