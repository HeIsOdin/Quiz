using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public class Player: Member, IParticipant
    {
        protected Team? _team = null;
        private int _goalsScored = 0;
        private int _goalsConceded = 0;
        public Player(string name) : base(name)
        {
        }

        public Player() : base()
        {
        }

        public override int GoalsScored { get { return _goalsScored; } }

        public override int GoalsConceded { get { return _goalsConceded; } }
        public override List<Player> Players
        {
            get
            {
                return new List<Player> { this };
            }
        }

        public override void ScoreGoal()
        {
            ActiveStatus();
            _goalsScored++;
            //Console.WriteLine($"{Name} scores for {_team!.Name}!");
        }

        public override void ConcedeGoal()
        {
            ActiveStatus();
            _goalsConceded++;
            //Console.WriteLine($"{Name} concedes a goal for {_team!.Name}!");
        }

        public override void LeaveGroup()
        {
            ActiveStatus();
            if (_team != null)
            {
                _team = null;
                //Console.WriteLine($"{Name} has left the team.");
            }
            else
            {
                throw new Exception("Player is not assigned to any team.");
            }
        }

        public override void JoinGroup(Group group)
        {
            base.ActiveStatus();
            if (group is Team team)
            {
                _team = team;
                //Console.WriteLine($"{Name} has joined the team {team.Name}.");
            }
            else throw new Exception("Player can only join a Team group.");
        }

        protected override void ActiveStatus()
        {
            string errorMessage = "Player is either suspended or not assigned to a team.";
            try
            {
                base.ActiveStatus();
                if (_team == null) throw new Exception(errorMessage);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }  
        }
    }
}
