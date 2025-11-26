using System;
using System.Collections.Generic;
using System.Text;

namespace ClashOfProdigies
{
    public interface IParticipant
    {
        string Name { get; }
        bool Bot { get; }
        int GoalsScored { get; }
        int GoalsConceded { get; }
        List<Player> Players { get; }
        void RegisterEvent(Event<IParticipant> eventInstance);
        void UnregisterEvent(Event<IParticipant> eventInstance);
        void ScoreGoal();
        void ConcedeGoal();

    }
}
