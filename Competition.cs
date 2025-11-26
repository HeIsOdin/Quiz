using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Competition
    {
        private string _name;
        private string _description;
        private double _season;
        private string _status = "upcoming";
        private DateTime _startDate;
        private DateTime _endDate;
        private List<Event<IParticipant>> _events = new List<Event<IParticipant>>();

        public Competition(string name, string description, double season)
        {
            _name = name;
            _description = description;
            _season = season;
        }

        public string Name
        {
            get { return this._name; }
            set { this._name = value; }
        }

        public string Description
        {
            get { return this._description; }
            set { this._description = value; }
        }

        public double Season
        {
            get { return this._season; }
            set { this._season = value; }
        }

        public string Status
        {
            get { return this._status; }
            set { this._status = value; }
        }

        public List<Event<IParticipant>> Events
        {
            get { return this._events; }
        }

        public void StartCompetition()
        {
            if (Status == "upcoming")
            {
                this._startDate = DateTime.UtcNow;
                Console.WriteLine($"Competition started at {this._startDate}");
                foreach (var e in Events)
                {
                    e.GenerateSchedule();
                }
                Status = "active";
            }
            else Console.WriteLine("Competition has already started");
        }

        public void EndCompetition()
        {
            if (Status == "active")
            {
                this._endDate = DateTime.UtcNow;
                Status = "finished";
                Console.WriteLine($"Competition ended at {this._endDate}");
            }
            else Console.WriteLine("Competition has already ended");
        }

        public void Summary()
        {
            int totalRounds = 0;
            int completedRounds = 0;
            foreach (var e in Events)
            {
                totalRounds += e.Rounds.Count;
                completedRounds += e.CurrentRound - 1;
            }
            int progress = totalRounds == 0 ? 0 : (completedRounds * 100) / totalRounds;
            Console.WriteLine($"" +
                $"==== {this.Name} Season {this.Season} ====\n" +
                $"Description: {this.Description}\n" +
                $"Status: {Status}\n" +
                $"Start Date: {(_startDate == default ? "N/A" : _startDate.ToString())}\n" +
                $"End Date: {(_endDate == default ? "N/A" : _endDate.ToString())}\n" +
                $"Progress: {progress}%\n" +
                $"Winners: ");
        }

        public void AddEvent(Event<IParticipant> eventInstance)
        {
            if (eventInstance == null)
            {
                throw new ArgumentNullException(nameof(eventInstance), "Event cannot be null.");
            }
            if (_events.Contains(eventInstance))
            {
                throw new InvalidOperationException("Event is already added to the competition.");
            }
            _events.Add(eventInstance);
        }

        public void RemoveEvent(Event<IParticipant> eventInstance)
        {
            if (eventInstance == null)
            {
                throw new ArgumentNullException(nameof(eventInstance), "Event cannot be null.");
            }
            _events.Remove(eventInstance);
        }
    }
}
