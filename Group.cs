using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public abstract class Group: IParticipant
    {
        private string _name;
        private bool _bot = true;
        private List<Member> _members = new List<Member>();
        protected List<Event<IParticipant>> _events = new List<Event<IParticipant>>();
        protected List<Competition> _competitions = new List<Competition>();
        public Group(string name)
        {
            _name = name;
            _bot = false;
        }

        public Group()
        {
            _name = RandomStringGenerator.GenerateRandomString(7);
        }

        public string Name { get { return this._name; } }
        public bool Bot { get { return this._bot; } set { this._bot = value; } }

        public virtual int GoalsScored { get; set; }
        public virtual int GoalsConceded { get; set; }
        public List<Member> Members { get { return this._members; } }
        public virtual List<Player> Players { get { return this._members.OfType<Player>().ToList(); } }
        public List<Event<IParticipant>> Events { get { return this._events; } }

        public virtual void AddMember(Member member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "Member cannot be null");
            }
            if (_members.Contains(member))
            {
                throw new InvalidOperationException("Member is already part of the group");
            }
            _members.Add(member);
        }

        public virtual void RemoveMember(Member member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "Member cannot be null");
            }
            _members.Remove(member);
        }

        public void RegisterEvent(Event<IParticipant> eventInstance)
        {
            if (eventInstance == null)
            {
                throw new ArgumentNullException(nameof(eventInstance), "Event cannot be null");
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
            throw new NotImplementedException("ScoreGoal method is not implemented for this member type.");
        }

        public virtual void ConcedeGoal()
        {
            throw new NotImplementedException("ConcedeGoal method is not implemented for this member type.");
        }
    }
}
