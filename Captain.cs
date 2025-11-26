using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Captain: Player
    {
        public Captain(string playerName, string teamName) : base(playerName)
        {
            _team = new Team(this, teamName);
            _bot = false;
        }
        public Captain() : base()
        {
            _team = new Team(this);
        }
        public Captain(Player player, Team team) : base(player.Name)
        {
            _team = team;
        }
        public void SellPlayer(string playerName)
        {
            ActiveStatus();
            var player = Query(playerName);
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            if (_team.Members.Contains(player) == false)
            {
                throw new Exception("Player does not belong to your team.");
            }
            Console.WriteLine($"{_team.Name} sold {player.Name}");
            _team.RemoveMember(player);
        }
        public void BuyPlayer(Player player)
        {
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            if (_team.Members.Contains(player) == true)
            {
                throw new Exception("Player already belongs to your team.");
            }
            if (_team == null) throw new InvalidOperationException("Captain does not have a team.");
            Console.WriteLine($"{_team.Name} bought {player.Name}.");
            _team.AddMember(player);
        }

        public void TransferCaptaincy(string newCaptainName)
        {
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            var newCaptain = Query(newCaptainName);
            ActiveStatus();
            if (_team.Players.Contains(newCaptain) == false)
            {
                throw new Exception("New captain must be a player in the team.");
            }
            // Make current captain a regular player
            var oldCaptain = new Player(this.Name);
            // Make player a captain
            var updatedCaptain = new Captain(newCaptain, _team);
            // Update team members
            _team.RemoveMember(newCaptain);
            _team.AddMember(updatedCaptain);
            _team.RemoveMember(this);
            _team.AddMember(oldCaptain);

            // Update team captain reference
            _team.Captain = updatedCaptain;
        }

        public void JoinEvent(Manager manager, string eventName)
        {
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            if (manager == null)
            {
                throw new ArgumentNullException(nameof(manager), "Manager cannot be null.");
            }
            if (string.IsNullOrEmpty(eventName))
            {
                throw new ArgumentNullException(nameof(eventName), "Event name cannot be null or empty.");
            }
            manager.AddParticipantToEvent(eventName, _team);
        }

        public void LeaveEvent(Manager manager, string eventName)
        {
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            if (manager == null)
            {
                throw new ArgumentNullException(nameof(manager), "Manager cannot be null.");
            }
            if (string.IsNullOrEmpty(eventName))
            {
                throw new ArgumentNullException(nameof(eventName), "Event name cannot be null or empty.");
            }
            manager.RemoveParticipantFromEvent(eventName, _team);
        }

        private Player Query(string playerName)
        {
            if (string.IsNullOrEmpty(playerName))
            {
                throw new ArgumentNullException(nameof(playerName), "Player name cannot be null or empty.");
            }
            if (_team == null)
            {
                throw new InvalidOperationException("Captain does not have a team.");
            }
            foreach (var player in _team.Players)
            {
                if (player.Name == playerName)
                {
                    return player;
                }
            }
            throw new Exception($"{playerName} not found in team {Name}.");
        }
    }
}
