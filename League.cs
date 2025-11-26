using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class League : Event<IParticipant>
    {
        private List<Dictionary<string, Dictionary<string, int>>> _standings = new List<Dictionary<string, Dictionary<string, int>>>(1);
        public League(string name, string description, Manager manager) : base(name, description, manager)
        {
        }

        public override void AddParticipant(IParticipant participant)
        {
            base.AddParticipant(participant);
            Dictionary<string, Dictionary<string, int>> teamStats = new Dictionary<string, Dictionary<string, int>>();
            teamStats[participant.Name] = new Dictionary<string, int>
            {
                { "Points", 0 },
                { "MatchesPlayed", 0 },
                { "Wins", 0 },
                { "Draws", 0 },
                { "Losses", 0 },
                { "GoalsFor", 0 },
                { "GoalsAgainst", 0 },
                { "GoalDifference", 0 }
            };
            _standings.Add(teamStats);
        }

        public override void RemoveParticipant(IParticipant participant)
        {
            base.RemoveParticipant(participant);
            var statsToBeRemoved = _standings.Find(p => p.ContainsKey(participant.Name));
            if (statsToBeRemoved is null) throw new Exception($"{participant.Name} was not found");
            _standings.Remove(statsToBeRemoved);
        }

        public override void GenerateSchedule()
        {
            GenerateRoundRobinSchedule();
        }

        protected override void UpdateEvent()
        {
            Console.WriteLine("Updating league standings...");
            var matches = this.Rounds[_currentRound - 1];
            foreach (var match in matches)
            {
                if (match.Status != "finished") continue;

                var homeTeam = match.Home;
                var awayTeam = match.Away;
                var homeScore = match.Score[0];
                var awayScore = match.Score[1];
                var homeStatsDict = _standings.Find(s => s.ContainsKey(homeTeam.Name));
                var awayStatsDict = _standings.Find(s => s.ContainsKey(awayTeam.Name));
                if (homeStatsDict == null || awayStatsDict == null)
                {
                    throw new InvalidOperationException($"Team stats not found in standings for {homeTeam.Name} and {awayTeam.Name}");
                }
                var homeStats = homeStatsDict[homeTeam.Name];
                var awayStats = awayStatsDict[awayTeam.Name];
                homeStats["MatchesPlayed"] += 1;
                awayStats["MatchesPlayed"] += 1;
                homeStats["GoalsFor"] += homeScore;
                homeStats["GoalsAgainst"] += awayScore;
                awayStats["GoalsFor"] += awayScore;
                awayStats["GoalsAgainst"] += homeScore;
                if (homeScore > awayScore)
                {
                    homeStats["Wins"] += 1;
                    homeStats["Points"] += 3;
                    awayStats["Losses"] += 1;
                }
                else if (homeScore < awayScore)
                {
                    awayStats["Wins"] += 1;
                    awayStats["Points"] += 3;
                    homeStats["Losses"] += 1;
                }
                else
                {
                    homeStats["Draws"] += 1;
                    awayStats["Draws"] += 1;
                    homeStats["Points"] += 1;
                    awayStats["Points"] += 1;
                }
                homeStats["GoalDifference"] = homeStats["GoalsFor"] - homeStats["GoalsAgainst"];
                awayStats["GoalDifference"] = awayStats["GoalsFor"] - awayStats["GoalsAgainst"];
            }
            _currentRound++;
        }

        public override void DisplayStandings()
        {
            _standings.Sort((a, b) => b.Values.First()["Points"].CompareTo(a.Values.First()["Points"]));
            Console.WriteLine("\n==== League Standings ====");
            Console.WriteLine("Team\tPoints\tMP\tW\tD\tL\tGF\tGA\tGD");
            
            foreach (var teamStatsDict in _standings)
            {
                foreach (var teamEntry in teamStatsDict)
                {
                    var teamName = teamEntry.Key;
                    var stats = teamEntry.Value;
                    Console.WriteLine($"{teamName}\t{stats["Points"]}\t{stats["MatchesPlayed"]}\t{stats["Wins"]}\t{stats["Draws"]}\t{stats["Losses"]}\t{stats["GoalsFor"]}\t{stats["GoalsAgainst"]}\t{stats["GoalDifference"]}");
                }
            }
        }

        private void GenerateRoundRobinSchedule()
        {
            int numTeams = Participants.Count;
            if (numTeams % 2 != 0)
            {
                throw new InvalidOperationException("Number of teams must be even to generate a round-robin schedule.");
            }
            for (int round = 0; round < numTeams - 1; round++)
            {
                List<Match> roundMatches = new List<Match>();
                for (int match = 0; match < numTeams / 2; match++)
                {
                    int homeIndex = (round + match) % (numTeams - 1);
                    int awayIndex = (numTeams - 1 - match + round) % (numTeams - 1);
                    if (match == 0)
                    {
                        awayIndex = numTeams - 1;
                    }
                    IParticipant homeTeam = Participants[homeIndex];
                    IParticipant awayTeam = Participants[awayIndex];
                    Match newMatch = new Match(homeTeam, awayTeam, "league");
                    roundMatches.Add(newMatch);
                }
                this.Rounds.Add(roundMatches);
            }
        }
    }
}
