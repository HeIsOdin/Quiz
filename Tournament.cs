using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Tournament : Event<IParticipant>
    {
        private List<List<Dictionary<string, Dictionary<string, int>>>> _standings = new List<List<Dictionary<string, Dictionary<string, int>>>>(1);
        public Tournament(string name, string description, Manager manager) : base(name, description, manager)
        {
        }

        public override void AddParticipant(IParticipant participant)
        {
            base.AddParticipant(participant);
            Dictionary<string, Dictionary<string, int>> teamStats = new Dictionary<string, Dictionary<string, int>>();
            teamStats[participant.Name] = new Dictionary<string, int>
            {
                { "GoalsFor", 0 },
                { "GoalsAgainst", 0 },
                { "GoalDifference", 0 }
            };
            if (_standings.Count == 0)
            {
                _standings.Add(new List<Dictionary<string, Dictionary<string, int>>>());
            }
            _standings[0].Add(teamStats);
        }

        public override void GenerateSchedule()
        {
            GenerateTournamentSchedule();
        }

        protected override void UpdateEvent()
        {
            Console.WriteLine("Updating tournament standings...");
            var matches = this.Rounds[CurrentRound - 1];
            List<Dictionary<string, Dictionary<string, int>>> roundStandings = new List<Dictionary<string, Dictionary<string, int>>>();
            foreach (var match in matches)
            {
                if (match.Status != "finished") continue;

                var homeTeam = match.Home;
                var awayTeam = match.Away;
                var homeScore = match.Score[0];
                var awayScore = match.Score[1];
                var homeStatsDict = _standings[CurrentRound - 1].Find(s => s.ContainsKey(homeTeam.Name));
                var awayStatsDict = _standings[CurrentRound - 1].Find(s => s.ContainsKey(awayTeam.Name));
                if (homeStatsDict == null || awayStatsDict == null)
                {
                    throw new InvalidOperationException($"Team stats not found in standings for {homeTeam.Name} and {awayTeam.Name}");
                }
                var homeStats = homeStatsDict[homeTeam.Name];
                var awayStats = awayStatsDict[awayTeam.Name];

                homeStats["GoalsFor"] += homeScore;
                homeStats["GoalsAgainst"] += awayScore;
                awayStats["GoalsFor"] += awayScore;
                awayStats["GoalsAgainst"] += homeScore;
                homeStats["GoalDifference"] = homeStats["GoalsFor"] - homeStats["GoalsAgainst"];
                awayStats["GoalDifference"] = awayStats["GoalsFor"] - awayStats["GoalsAgainst"];

                if (homeScore > awayScore)
                {
                    roundStandings.Add(homeStatsDict);
                }
                else if (homeScore < awayScore)
                {
                    roundStandings.Add(awayStatsDict);
                }
                else
                {
                    throw new InvalidOperationException("Tournament matches cannot end in a draw.");
                }
            }
            _standings.Add(roundStandings);
            CurrentRound++;
            GenerateSchedule();
        }

        public override void DisplayStandings()
        {
            Console.WriteLine("Tournament Standings:");
            for (int round = 0; round < _standings.Count; round++)
            {
                Console.WriteLine($"\n-- After Round {round + 1} --");
                foreach (var teamStatsDict in _standings[round])
                {
                    foreach (var teamEntry in teamStatsDict)
                    {
                        var teamName = teamEntry.Key;
                        var stats = teamEntry.Value;
                        Console.WriteLine($"Team: {teamName}, Goals For: {stats["GoalsFor"]}, Goals Against: {stats["GoalsAgainst"]}, Goal Difference: {stats["GoalDifference"]}");
                    }
                }
            }
        }

        private void GenerateTournamentSchedule()
        {
            int numTeams = _standings[CurrentRound - 1].Count;
            if (numTeams < 2 && CurrentRound > 1)
            {
                Console.WriteLine("Tournament has concluded.");
                return;
            }
            if (Math.Log2(numTeams) % 1 != 0)
            {
                throw new InvalidOperationException("Number of participants must be a power of two for a tournament format.");
            }
            List<Match> RoundMatches = new List<Match>();
            Random random = new Random();
            var participantNames = Participants.FindAll(x => _standings[CurrentRound - 1].Any(s => s.ContainsKey(x.Name))).OrderBy(x => random.Next()).ToList();
            for (int i = 0; i < numTeams / 2; i++)
            {
                var homeTeam = participantNames[i];
                var awayTeam = participantNames[numTeams - 1 - i];
                RoundMatches.Add(new Match(homeTeam, awayTeam, "tournament"));
            }
            if (RoundMatches.Count > 0) Rounds.Add(RoundMatches);

        }
    }
}
