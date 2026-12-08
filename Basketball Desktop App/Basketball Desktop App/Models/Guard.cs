using System;

namespace BasketballDesktopApp.Models
{
    // INHERITANCE: Guard is a Player (positions PG and SG)
    public class Guard : Player
    {
        public Guard(string name, string position, int jerseyNo,
                     int gamesPlayed, int totalPoints, int rebounds, int assists)
            : base(name, position, jerseyNo, gamesPlayed, totalPoints, rebounds, assists)
        {
            if (position != "PG" && position != "SG")
                throw new ArgumentException("A Guard must be PG or SG.");
        }

        // POLYMORPHISM: Guard's own version of each method
        public override string GetRole()
        {
            return "Guard";
        }

        // For guards, assists matter most
        public override double CalculateRating()
        {
            return PointsPerGame * 1.0 + AssistsPerGame * 2.0 + ReboundsPerGame * 0.5;
        }

        public override string GetPlayStyle()
        {
            return "Ball handler and playmaker. Key stat: assists.";
        }
    }
}
