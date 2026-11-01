namespace BasketballManagementSystem
{
    class Player
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int JerseyNo { get; set; }
        public int GamesPlayed { get; set; }
        public int TotalPoints { get; set; }
        public int Rebounds { get; set; }
        public int Assists { get; set; }

        public double PointsPerGame
        {
            get { return GamesPlayed == 0 ? 0 : (double)TotalPoints / GamesPlayed; }
        }

        public void Display()
        {
            Console.WriteLine($"{JerseyNo,-8}{Name,-20}{Position,-10}{GamesPlayed,-8}{TotalPoints,-8}{PointsPerGame,-8:F1}{Rebounds,-10}{Assists,-8}");
        }
        public string ToFileLine()
        {
            return $"{Name}|{Position}|{JerseyNo}|{GamesPlayed}|{TotalPoints}|{Rebounds}|{Assists}";
        }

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

            return new Player
            {
                Name = parts[0],
                Position = parts[1],
                JerseyNo = jersey,
                GamesPlayed = games,
                TotalPoints = points,
                Rebounds = rebounds,
                Assists = assists
            };
        }
    }

    class Program
    {
        static List<Player> players = new List<Player>();
        static string[] positions = { "PG", "SG", "SF", "PF", "C" };
        const string FilePath = "players.txt";

        static void Main(string[] args)
        {
            LoadFromFile();

            int choice;
            do
            {
                Console.WriteLine("\n===== BASKETBALL MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Player");
                Console.WriteLine("2. Display All Players & Stats");
                Console.WriteLine("3. Update Player Stats");
                Console.WriteLine("4. Search Player by Jersey No");
                Console.WriteLine("5. Show Best Scorer");
                Console.WriteLine("6. Show Players by Position");
                Console.WriteLine("7. Remove Player");
                Console.WriteLine("0. Save & Exit");
                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddPlayer(); break;
                    case 2: DisplayAll(); break;
                    case 3: UpdateStats(); break;
                    case 4: SearchByJersey(); break;
                    case 5: BestScorer(); break;
                    case 6: ShowByPosition(); break;
                    case 7: RemovePlayer(); break;
                    case 0:
                        SaveToFile();
                        Console.WriteLine("Data saved. Goodbye!");
                        break;
                    default: Console.WriteLine("Invalid choice, try again."); break;
                }
            } while (choice != 0);
        }

        static void SaveToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    foreach (Player p in players)
                        writer.WriteLine(p.ToFileLine());
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error saving file: " + ex.Message);
            }
        }

        static void LoadFromFile()
        {
            if (!File.Exists(FilePath))
                return; 

            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        Player p = Player.FromFileLine(line);
                        if (p != null)
                            players.Add(p);
                    }
                }
                Console.WriteLine($"{players.Count} player(s) loaded from {FilePath}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message);
            }
        }
        static int ReadInt(string message, int min = 0)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value) || value < min)
            {
                Console.Write($"Invalid input. {message}");
            }
            return value;
        }

        static Player FindByJersey(int jersey)
        {
            return players.FirstOrDefault(p => p.JerseyNo == jersey);
        }

        static void PrintHeader()
        {
            Console.WriteLine($"\n{"Jersey",-8}{"Name",-20}{"Pos",-10}{"Games",-8}{"Points",-8}{"PPG",-8}{"Rebounds",-10}{"Assists",-8}");
            Console.WriteLine(new string('-', 80));
        }
        static void AddPlayer()
        {
            Player p = new Player();

            Console.Write("Enter player name: ");
            p.Name = (Console.ReadLine() ?? "").Replace("|", " ").Trim();

            Console.WriteLine("Positions: 1.PG  2.SG  3.SF  4.PF  5.C");
            int pos;
            do
            {
                pos = ReadInt("Select position (1-5): ", 1);
            } while (pos > 5);
            p.Position = positions[pos - 1];

            int jersey = ReadInt("Enter jersey number: ");
            while (FindByJersey(jersey) != null)
            {
                Console.WriteLine("This jersey number is already taken!");
                jersey = ReadInt("Enter a different jersey number: ");
            }
            p.JerseyNo = jersey;

            p.GamesPlayed = ReadInt("Games played: ");
            p.TotalPoints = ReadInt("Total points scored: ");
            p.Rebounds = ReadInt("Total rebounds: ");
            p.Assists = ReadInt("Total assists: ");

            players.Add(p);
            SaveToFile();
            Console.WriteLine("Player added and saved successfully!");
        }
        static void DisplayAll()
        {
            if (players.Count == 0)
            {
                Console.WriteLine("No players added yet.");
                return;
            }
            PrintHeader();
            foreach (Player p in players)
                p.Display();
        }
        static void UpdateStats()
        {
            int jersey = ReadInt("Enter jersey number of player: ");
            Player p = FindByJersey(jersey);
            if (p == null)
            {
                Console.WriteLine("Player not found.");
                return;
            }

            Console.WriteLine($"Updating stats for {p.Name} (added to existing values)");
            p.GamesPlayed += ReadInt("Games played in this update: ");
            p.TotalPoints += ReadInt("Points scored: ");
            p.Rebounds += ReadInt("Rebounds: ");
            p.Assists += ReadInt("Assists: ");

            SaveToFile();
            Console.WriteLine("Stats updated and saved!");
        }
        static void SearchByJersey()
        {
            int jersey = ReadInt("Enter jersey number: ");
            Player p = FindByJersey(jersey);
            if (p == null)
            {
                Console.WriteLine("Player not found.");
                return;
            }
            PrintHeader();
            p.Display();
        }
        static void BestScorer()
        {
            if (players.Count == 0)
            {
                Console.WriteLine("No players added yet.");
                return;
            }

            Player best = players[0];
            foreach (Player p in players)
            {
                if (p.TotalPoints > best.TotalPoints)
                    best = p;
            }

            Console.WriteLine("\n*** BEST SCORER ***");
            PrintHeader();
            best.Display();
        }
        static void ShowByPosition()
        {
            Console.WriteLine("Positions: 1.PG  2.SG  3.SF  4.PF  5.C");
            int pos;
            do
            {
                pos = ReadInt("Select position (1-5): ", 1);
            } while (pos > 5);

            string selected = positions[pos - 1];
            var list = players.Where(p => p.Position == selected).ToList();

            if (list.Count == 0)
            {
                Console.WriteLine($"No players found at position {selected}.");
                return;
            }
            PrintHeader();
            foreach (Player p in list)
                p.Display();
        }
        static void RemovePlayer()
        {
            int jersey = ReadInt("Enter jersey number to remove: ");
            Player p = FindByJersey(jersey);
            if (p == null)
            {
                Console.WriteLine("Player not found.");
                return;
            }
            players.Remove(p);
            SaveToFile();
            Console.WriteLine("Player removed and file updated.");
        }
    }
}
