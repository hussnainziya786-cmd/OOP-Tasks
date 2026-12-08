using System;
using System.Collections.Generic;
using System.IO;
using BasketballDesktopApp.Models;

namespace BasketballDesktopApp.Services
{
    // Keeps the list of players and saves / loads them from players.txt
    public class PlayerRepository
    {
        // ENCAPSULATION: the list is private. Other classes can only read it
        // through Players and change it through Add / Remove.
        private readonly List<Player> _players = new List<Player>();
        private readonly string _filePath;

        // Constructor overloading (two constructors)
        public PlayerRepository()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "players.txt"))
        {
        }

        public PlayerRepository(string filePath)
        {
            _filePath = filePath;
        }

        public IReadOnlyList<Player> Players
        {
            get { return _players.AsReadOnly(); }
        }

        public void Add(Player player)
        {
            if (FindByJersey(player.JerseyNo) != null)
                throw new InvalidOperationException("Jersey number " + player.JerseyNo + " is already taken!");
            _players.Add(player);
        }

        public void Remove(Player player)
        {
            _players.Remove(player);
        }

        public Player FindByJersey(int jerseyNo)
        {
            foreach (Player p in _players)
            {
                if (p.JerseyNo == jerseyNo)
                    return p;
            }
            return null;
        }

        public List<Player> GetByPosition(string position)
        {
            List<Player> result = new List<Player>();
            foreach (Player p in _players)
            {
                if (p.Position == position)
                    result.Add(p);
            }
            return result;
        }

        public Player GetBestScorer()
        {
            Player best = null;
            foreach (Player p in _players)
            {
                if (best == null || p.TotalPoints > best.TotalPoints)
                    best = p;
            }
            return best;
        }

        // POLYMORPHISM in action: CalculateRating() runs the Guard, Forward or Center version
        public Player GetTopRated()
        {
            Player top = null;
            foreach (Player p in _players)
            {
                if (top == null || p.CalculateRating() > top.CalculateRating())
                    top = p;
            }
            return top;
        }

        public int GetTotalPoints()
        {
            int total = 0;
            foreach (Player p in _players)
                total += p.TotalPoints;
            return total;
        }

        public void Save()
        {
            using (StreamWriter writer = new StreamWriter(_filePath))
            {
                foreach (IFileSavable item in _players)      // works with the interface type
                    writer.WriteLine(item.ToFileLine());
            }
        }

        public void Load()
        {
            _players.Clear();
            if (!File.Exists(_filePath))
                return;

            using (StreamReader reader = new StreamReader(_filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    Player p = PlayerFactory.FromFileLine(line);
                    if (p != null && FindByJersey(p.JerseyNo) == null)
                        _players.Add(p);
                }
            }
        }
    }
}
