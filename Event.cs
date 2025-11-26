using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public abstract class Event<T> where T : IParticipant
    {
        private string _name;
        private string _description;
        private Manager _manager;
        protected int _currentRound = 1;
        protected List<T> _participants = new List<T>();
        private List<List<Match>> _rounds = new List<List<Match>>();
        private Competition? _competition = null;
        public Event(string name, string description, Manager manager)
        {
            _name = name;
            _description = description;
            _manager = manager;
        }

        public string Name { get { return this._name; } set { this._name = value; } }
        public string Description { get { return this._description; } set { this._description = value; } }
        public Manager Manager { get { return this._manager; } set { this._manager = value; } }
        public List<T> Participants { get { return this._participants; } set { this._participants = value; } }
        public List<List<Match>> Rounds { get { return this._rounds; } set { this._rounds = value; } }

        public int CurrentRound { get { return this._currentRound; } set { this._currentRound = value; } }

        public Competition? Competition
        {
            get { return _competition; }
            set
            {
                if (value == null)
                {
                    _competition = null;
                    return;
                }
                if (_competition != null)
                {
                    throw new InvalidOperationException("Event is already part of a competition.");
                }
                _competition = value;
            }
        }

        public virtual void AddParticipant(T participant)
        {
            if (participant == null)
            {
                throw new ArgumentNullException(nameof(participant), "Participant cannot be null.");
            }
            if (_participants.Contains(participant))
            {
                throw new InvalidOperationException("Participant is already registered for the event.");
            }
            _participants.Add(participant);
        }

        public virtual void GenerateSchedule()
        {
            // To be overridden in derived classes for specific schedule generation logic
        }

        public virtual void RemoveParticipant(T participant)
        {
            if (participant == null)
            {
                throw new ArgumentNullException(nameof(participant), "Participant cannot be null.");
            }
            if (!_participants.Contains(participant))
            {
                throw new InvalidOperationException("Participant is not registered for the event.");
            }
            _participants.Remove(participant);
        }

        public virtual void DisplayStandings()
        {
            // To be overridden in derived classes for specific standings display logic
        }

        public void DisplayRoundInfo(int round)
        {
            if (round < 1 || round > this.Rounds.Count)
            {
                round = _currentRound;
            }
            Console.WriteLine($"Round {round} Matches:");
            var matches = this.Rounds[round - 1];
            foreach (var match in matches)
            {
                string status = match.Status == "finished" ? $"{match.Score[0]} : {match.Score[1]}" : "vs";
                Console.WriteLine($"{match.Home.Name} {status} {match.Away.Name}");
            }
        }

        public void DisplayTopPerformers(int topN = 5)
        {
            Console.WriteLine($"\n==== Top {topN} Performers ====\n");
            List<T> scorers = _participants;

            Console.WriteLine($"\nTop {topN} Scorers");
            Console.WriteLine("Name\t\tGoals Scored");
            scorers.Sort((a, b) => b.GoalsScored.CompareTo(a.GoalsScored));
            foreach (var scorer in scorers.Take(topN))
            {
                Console.WriteLine($"{scorer.Name}\t\t{scorer.GoalsScored}");
            }

            Console.WriteLine($"\nTop {topN} Defenders");
            Console.WriteLine("Name\t\tGoals Conceded");
            scorers.Sort((a, b) => a.GoalsConceded.CompareTo(b.GoalsConceded));
            foreach (var scorer in scorers.Take(topN))
            {
                Console.WriteLine($"{scorer.Name}\t\t{scorer.GoalsConceded}");
            }

            Console.WriteLine($"\nTop {topN} Players");
            Console.WriteLine("Name\t\tGoals Scored");
            List<Player> players = new List<Player>();
            foreach (var scorer in scorers)
            {
                players.AddRange(scorer.Players);
            }
            players.Sort((a, b) => a.GoalsScored.CompareTo(b.GoalsScored));
            foreach (var player in players.Take(topN))
            {
                Console.WriteLine($"{player.Name}\t\t{player.GoalsScored}");
            }
        }

        public void PlayRound()
        {
            if (CurrentRound > _rounds.Count)
            {
                throw new InvalidOperationException("All rounds have already been played.");
            }
            foreach (var match in _rounds[CurrentRound - 1])
            {
                match.StartMatch();
            }
            UpdateEvent();
        }

        public void SelfDestruct()
        {
            foreach (var participant in _participants)
            {
                var eventAsIParticipant = this as Event<IParticipant>;
                if (eventAsIParticipant != null)
                {
                    participant.UnregisterEvent(eventAsIParticipant);
                }
            }
            _participants.Clear();
            _rounds.Clear();
            _competition = null;
        }

        protected virtual void UpdateEvent()
        {
            // To be overridden in derived classes for specific event update logic
        }
    }
}