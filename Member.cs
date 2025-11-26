using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public abstract class Member: IParticipant
    {
        private string _name;
        private Group? _group = null;
        private bool _suspended = false;
        protected bool _bot = true;
        protected List<Competition> _competitions = new List<Competition>();
        protected List<Event<IParticipant>> _events = new List<Event<IParticipant>>();

        public Member(string name)
        {
            _name = name;
            _bot = false;
        }

        public Member()
        {
            _name = RandomStringGenerator.GenerateRandomString(7);
        }

        public string Name { get { return this._name; } }
        public bool Suspended { get { return this._suspended; } set { this._suspended = value; } }

        public bool Bot { get { return this._bot; } protected set { this._bot = value; } }

        public virtual int GoalsScored { get; set; }
        public virtual int GoalsConceded { get; set; }
        public virtual List<Player> Players { get { return new List<Player>(); } }

        protected virtual void ActiveStatus()
        {
            if (this._suspended)
            {
                throw new Exception("Member is suspended.");
            }
        }

        public virtual void LeaveGroup()
        {
            ActiveStatus();
            if (this._group != null)
            {
                this._group = null;
            }
            else
            {
                throw new Exception("Member is not in a group.");
            }
        }

        public virtual void JoinGroup(Group group)
        {
            ActiveStatus();
            if (this._group != null)
            {
                throw new Exception("Member is already in a group.");
            }
            this._group = group;
        }

        public void RegisterEvent(Event<IParticipant> eventInstance)
        {
            if (eventInstance == null)
            {
                throw new ArgumentNullException(nameof(eventInstance), "Event cannot be null.");
            }
            _events.Add(eventInstance);
        }

        public void UnregisterEvent(Event<IParticipant> eventInstance)
        {
            if (eventInstance == null)
            {
                throw new ArgumentNullException(nameof(eventInstance), "Event cannot be null.");
            }
            _events.Remove(eventInstance);
        }

        public virtual void ScoreGoal()
        {
            ActiveStatus();
            throw new NotImplementedException("ScoreGoal method is not implemented for this member type.");
        }

        public virtual void ConcedeGoal()
        {
            ActiveStatus();
            throw new NotImplementedException("ConcedeGoal method is not implemented for this member type.");
        }
    }
}
