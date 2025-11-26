using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Team : Group, IParticipant
    {
        private Captain? _captain = null;
        private int _goalsScored = 0;
        private int _goalsConceded = 0;

        public Team(Captain captain) : base()
        {
            _captain = captain;
            AddMember(_captain);
        }
        public Team(Captain captain, string name) : base(name)
        {
            _captain = captain;
            AddMember(_captain);
        }

        public override int GoalsScored { get { return _goalsScored; } }

        public override int GoalsConceded { get { return _goalsConceded; } }
        public override List<Player> Players { get { return Members.OfType<Player>().ToList(); } }
        public Captain? Captain { get { return _captain; } set { _captain = value; } }

        public override void AddMember(Member member)
        {
            if (member == null) throw new ArgumentNullException(nameof(member));
            if (member is not Player player) throw new Exception("Only players can be added to the team.");

            if (Members.Contains(player)) throw new Exception("Player is already in the team.");
            base.AddMember(player);              // updates _members
            player.JoinGroup(this);              // links player to this team
        }

        public override void RemoveMember(Member member)
        {
            if (member == null) throw new ArgumentNullException(nameof(member));
            if (member is not Player player) throw new Exception("Only players can be removed from the team.");
            if (!Members.Contains(player)) throw new Exception("Player is not in the team.");

            base.RemoveMember(player);           // updates _members
            player.LeaveGroup();                 // clears player._team
        }

        public void ScoreGoal(Player scorer)
        {
            if (scorer == null)
            {
                throw new ArgumentNullException(nameof(scorer), "Scorer cannot be null.");
            }
            if (!Players.Contains(scorer))
            {
                throw new Exception("Scorer must be a player in the team.");
            }
            _goalsScored++;
            scorer.ScoreGoal();
        }

        public override void ScoreGoal()
        {
            _goalsScored++;
            Random randScorer = new Random();
            try
            {
                Player scorer = Players[randScorer.Next(Players.Count)];
                scorer.ScoreGoal();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error selecting scorer: {ex.Message}");
                Console.WriteLine($"{Players.Count} players are in the team: {this.Name}");
                foreach (var member in Players) Console.WriteLine($"{member.Name}");
                
            }
        }

        public override void ConcedeGoal()
        {
            _goalsConceded++;
        }
    }
}
