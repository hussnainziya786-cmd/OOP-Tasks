using System;

namespace BasketballDesktopApp.Models
{
    // INHERITANCE: Player is a Person.
    // INTERFACE: Player also promises to implement IFileSavable.
    // The class is abstract, so you create Guard / Forward / Center objects instead.
    public abstract class Player : Person, IFileSavable
    {
        // ENCAPSULATION: all data is private
        private int _jerseyNo;
        private int _gamesPlayed;
        private int _totalPoints;
        private int _rebounds;
        private int _assists;

        public string Position { get; private set; }     // can be read anywhere, set only inside the class

        protected Player(string name, string position, int jerseyNo,
                         int gamesPlayed, int totalPoints, int rebounds, int assists)
            : base(name)                                   // calls the Person constructor
        {
            Position = position;
            JerseyNo = jerseyNo;
            GamesPlayed = gamesPlayed;
            TotalPoints = totalPoints;
            Rebounds = rebounds;
            Assists = assists;
        }

        // Properties with validation (wrong values are rejected)
        public int JerseyNo
        {
            get { return _jerseyNo; }
            set
            {
                if (value < 0 || value > 99)
                    throw new ArgumentException("Jersey number must be between 0 and 99.");
                _jerseyNo = value;
            }
        }

        public int GamesPlayed
        {
            get { return _gamesPlayed; }
            set { _gamesPlayed = CheckNotNegative(value, "Games played"); }
        }

        public int TotalPoints
        {
            get { return _totalPoints; }
            set { _totalPoints = CheckNotNegative(value, "Total points"); }
        }

        public int Rebounds
        {
            get { return _rebounds; }
            set { _rebounds = CheckNotNegative(value, "Rebounds"); }
        }

        public int Assists
        {
            get { return _assists; }
            set { _assists = CheckNotNegative(value, "Assists"); }
        }

        // Read-only (calculated) properties: no set, so nobody can change them directly
        public double PointsPerGame
        {
            get { return GamesPlayed == 0 ? 0 : (double)TotalPoints / GamesPlayed; }
        }

        public double ReboundsPerGame
        {
            get { return GamesPlayed == 0 ? 0 : (double)Rebounds / GamesPlayed; }
        }

        public double AssistsPerGame
        {
            get { return GamesPlayed == 0 ? 0 : (double)Assists / GamesPlayed; }
        }

        private static int CheckNotNegative(int value, string fieldName)
        {
            if (value < 0)
                throw new ArgumentException(fieldName + " cannot be negative.");
            return value;
        }

        // POLYMORPHISM (method overloading): same method name, different parameters.
        public void UpdateStats(int games, int points, int rebounds, int assists)
        {
            GamesPlayed += games;
            TotalPoints += points;
            Rebounds += rebounds;
            Assists += assists;
        }

        public void UpdateStats(int games, int points)
        {
            UpdateStats(games, points, 0, 0);
        }

        // POLYMORPHISM (method overriding): each child class gives its own answer.
        public abstract double CalculateRating();
        public abstract string GetPlayStyle();

        // A virtual method: works for all players and uses the overridden methods above.
        public virtual string GetSummary()
        {
            return Name + "  (#" + JerseyNo + ")" + Environment.NewLine
                 + "Position: " + Position + "  -  " + GetRole() + Environment.NewLine
                 + Environment.NewLine
                 + "Games played: " + GamesPlayed + Environment.NewLine
                 + "Total points: " + TotalPoints + "  (" + PointsPerGame.ToString("F1") + " per game)" + Environment.NewLine
                 + "Rebounds: " + Rebounds + "  (" + ReboundsPerGame.ToString("F1") + " per game)" + Environment.NewLine
                 + "Assists: " + Assists + "  (" + AssistsPerGame.ToString("F1") + " per game)" + Environment.NewLine
                 + Environment.NewLine
                 + "Rating: " + CalculateRating().ToString("F1") + Environment.NewLine
                 + "Play style: " + GetPlayStyle();
        }

        // From IFileSavable
        public string ToFileLine()
        {
            return Name + "|" + Position + "|" + JerseyNo + "|" + GamesPlayed + "|"
                 + TotalPoints + "|" + Rebounds + "|" + Assists;
        }

        public override string ToString()
        {
            return "#" + JerseyNo + " " + Name + " (" + Position + ")";
        }
    }
}
