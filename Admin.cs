using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Admin: Member
    {
        public Admin(string name) : base(name)
        {
        }

        public void CreateCompetition(string name, string desc, double season)
        {
            foreach (var c in _competitions)
            {
                if (c.Name == name && c.Season == season)
                {
                    throw new Exception("Competition with the same name and season already exists");
                }
            }
            if (string.IsNullOrEmpty(name)) throw new Exception("Name cannot be empty");
            Competition competition = new Competition(name, desc, season)
            {
                Name = name,
                Description = desc,
                Season = season
            };
            _competitions.Add(competition);
        }

        public void DeleteCompetition(string name, double season)
        {
            if (string.IsNullOrEmpty(name)) throw new Exception("Name cannot be empty");
            if (season <= 0) throw new Exception("Season cannot be negative");
            Competition competition = Query(name, season);
            _competitions.Remove(competition);
        }

        public void AddEvent(string competitionName, double season, Manager manager, string eventName)
        {
            Competition competition = Query(competitionName, season);
            if (manager == null) throw new Exception("Manager cannot be null");
            manager.AddEventToCompetition(eventName, competition);
        }

        public void RemoveEvent(Manager manager, string eventName)
        {
            if (manager == null) throw new Exception("Manager cannot be null");
            manager.RemoveEventFromCompetition(eventName);
        }

        public void StartCompetition(string competitionName, double season, double offset=0)
        {
            Competition competition = Query(competitionName, season);
            competition.StartCompetition();
        }

        public void EndCompetition(string competitionName, double season, double offset=0)
        {
            Competition competition = Query(competitionName, season);
            competition.EndCompetition();
        }

        public void DisplayCompetitionInfo(string competitionName, double season, string query)
        {
            Competition competition = Query(competitionName, season);
            if (query == "summary") competition.Summary();
            else competition.Summary();
        }

        private Competition Query(string name, double season)
        {
            foreach (var c in _competitions)
            {
                if (c.Name == name && c.Season == season)
                {
                    return c;
                }
            }
            throw new Exception($"Competition '{name} {season}' not found");
        }
    }
}
