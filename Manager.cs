using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ClashOfProdigies
{
    public class Manager : Member
    {
        public Manager(string name) : base(name)
        {
        }

        public void CreateEvent(string name, string desc, string type)
        {
            foreach (var e in _events)
            {
                if (e.Name == name) throw new Exception($"Event with name {name} already exists");
            }
            if (string.IsNullOrEmpty(name)) throw new Exception("Name cannot be empty");
            if (type.Equals("league"))
            {
                var e = new League(name, desc, this) { Name = name, Description = desc, Manager = this };
                _events.Add(e);
            }
            else if (type.Equals("tournament"))
            {
                var e = new Tournament(name, desc, this) { Name = name, Description = desc, Manager = this };
                _events.Add(e);
            }
            else throw new Exception("Event Type is not supported");
        }

        public void DeleteEvent(string name)
        {
            var e = Query(name);
            if (e == null) throw new Exception($"Unable to find event with name {name}");
            _events.Remove(e);
            e.SelfDestruct();
        }

        public void AddEventToCompetition(string eventName, Competition competition)
        {
            if (competition == null)
            {
                throw new ArgumentNullException(nameof(competition), "Competition cannot be null.");
            }
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            e.Competition = competition;
            var eventAsIParticipant = e as Event<IParticipant>;
            if (eventAsIParticipant == null || eventAsIParticipant.Competition == null)
            {
                throw new InvalidOperationException("Event type is not compatible with IParticipant.");
            }
            eventAsIParticipant.Competition.Events.Add(eventAsIParticipant);
        }

        public void RemoveEventFromCompetition(string eventName)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            if (e.Competition == null)
            {
                throw new InvalidOperationException("Event is not part of any competition.");
            }
            var competition = e.Competition;
            var eventAsIParticipant = e as Event<IParticipant>;
            if (eventAsIParticipant == null || eventAsIParticipant.Competition == null)
            {
                throw new InvalidOperationException("Event type is not compatible with IParticipant.");
            }
            eventAsIParticipant.Competition.Events.Remove(eventAsIParticipant);
            e.Competition = null;
        }

        public void AddParticipantToEvent(string eventName, IParticipant participant)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            if (e.Participants.Contains(participant))
            {
                throw new Exception($"Participant {participant.Name} is already registered in event {eventName}");
            }
            if (e.Competition != null && e.Competition.Status == "active")
            {
                throw new Exception("The competition is already active.");
            }
            e.AddParticipant(participant);
            if (e is Event<IParticipant> eventAsIParticipant) participant.RegisterEvent(eventAsIParticipant);
            else throw new InvalidOperationException("Event type is not compatible with IParticipant.");
        }

        public void RemoveParticipantFromEvent(string eventName, IParticipant participant)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            if (!e.Participants.Contains(participant))
            {
                throw new Exception($"Participant {participant.Name} is not registered in event {eventName}");
            }
            if (e.Competition != null && e.Competition.Status == "finished")
            {
                throw new Exception("The competition is already finished.");
            }
            e.RemoveParticipant(participant);
            if (e is Event<IParticipant> eventAsIParticipant)
            {
                participant.UnregisterEvent(eventAsIParticipant);
            }
            else
            {
                throw new InvalidOperationException("Event type is not compatible with IParticipant.");
            }
        }

        public void GenerateSchedule(string eventName)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            e.GenerateSchedule();
        }

        public void DisplayEventInformation(string eventName, string query)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            if (string.IsNullOrEmpty(query)) throw new Exception("Query cannot be empty");
            if (query.Equals("top-performers")) e.DisplayTopPerformers();
            else if (query.ToLower().Contains("round"))
            {
                int round = int.Parse(query.Split().ToList()[1]);
                e.DisplayRoundInfo(round);
            }
            else e.DisplayStandings();
        }

        public void PlayRoundOfEvent(string eventName)
        {
            var e = Query(eventName);
            if (e == null) throw new Exception($"Unable to find event with name {eventName}");
            if (e.Competition != null && e.Competition.Status != "active")
            {
                throw new Exception("The competition is not active.");
            }
            e.PlayRound();
        }

        private Event<IParticipant>? Query(string name)
        {
            if (string.IsNullOrEmpty(name)) throw new Exception("Name cannot be empty");
            foreach (var e in this._events)
            {
                if (e.Name == name)
                {
                    return e;
                }
            }
            throw new Exception($"Event '{name}' was not found");
        }
    }
}
