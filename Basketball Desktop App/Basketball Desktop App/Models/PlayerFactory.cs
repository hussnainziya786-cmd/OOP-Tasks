using System;

namespace BasketballDesktopApp.Models
{
    // Decides which child class to create from the position text.
    // The rest of the program only sees "Player" - it does not care if it is a Guard, Forward or Center.
    public static class PlayerFactory
    {
        public static readonly string[] Positions = { "PG", "SG", "SF", "PF", "C" };

        public static Player Create(string name, string position, int jerseyNo,
                                    int games, int points, int rebounds, int assists)
        {
            switch (position)
            {
                case "PG":
                case "SG":
                    return new Guard(name, position, jerseyNo, games, points, rebounds, assists);
                case "SF":
                case "PF":
                    return new Forward(name, position, jerseyNo, games, points, rebounds, assists);
                case "C":
                    return new Center(name, position, jerseyNo, games, points, rebounds, assists);
                default:
                    throw new ArgumentException("Unknown position: " + position);
            }
        }

        // Same file format as the old console app:
        // Name|Position|JerseyNo|Games|Points|Rebounds|Assists
        public static Player FromFileLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 7)
                return null;

            int jersey, games, points, rebounds, assists;
            if (!int.TryParse(parts[2], out jersey) ||
                !int.TryParse(parts[3], out games) ||
                !int.TryParse(parts[4], out points) ||
                !int.TryParse(parts[5], out rebounds) ||
                !int.TryParse(parts[6], out assists))
                return null;

            try
            {
                return Create(parts[0], parts[1], jersey, games, points, rebounds, assists);
            }
            catch (ArgumentException)
            {
                return null;   // bad line in the file, skip it
            }
        }
    }
}
