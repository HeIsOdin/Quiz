using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Timers;

namespace ClashOfProdigies
{
    public class Match
    {
        private struct Question
        {
            public string Text;
            public List<string> Options;
            public int CorrectOptionIndex;
            public int Points;
            public int Duration; // in seconds

            public Question(string text, List<string> options, int correctOptionIndex, int points, int duration)
            {
                Text = text;
                Options = options;
                CorrectOptionIndex = correctOptionIndex;
                Points = points;
                Duration = duration;
            }
        }

        private IParticipant _home;
        private IParticipant _away;
        private string _eventType;
        private List<int> _score = new List<int>(2);
        private string _status = "upcoming";
        private List<Question> _questions = new List<Question>(10);

        public Match(IParticipant home, IParticipant away, string eventType)
        {
            _home = home ?? throw new ArgumentNullException(nameof(home));
            _away = away ?? throw new ArgumentNullException(nameof(away));
            _score.AddRange(new int[] { 0, 0 });
            _eventType = eventType;
        }

        public IParticipant Home
        {
            get { return _home; }
        }

        public IParticipant Away
        {
            get { return _away; }
        }

        public List<int> Score
        {
            get { return _score; }
        }

        public string Status
        {
            get { return _status; }
        }

        /// <summary>
        /// Load questions from QuestionBank/{Home}_{Away}_questions.txt
        /// 
        /// Expected line format:
        /// QuestionText|Option1,Option2,Option3,Option4|CorrectIndex|Points|DurationSeconds
        /// 
        /// CorrectIndex is 0-based (0..Options.Count-1).
        /// </summary>
        private void InitializeMatch()
        {
            string directory = "QuestionBank";
            string fileName = $"{_home.Name}_{_away.Name}_questions.txt";
            string filePath = Path.Combine(directory, fileName);

            try
            {
                if (!Directory.Exists(directory))
                {
                    Console.WriteLine($"Question bank directory \"{directory}\" does not exist.");
                    return;
                }

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Question file \"{filePath}\" not found. Falling back to bot play.");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length == 5)
                    {
                        var question = new Question
                        {
                            Text = parts[0],
                            Options = parts[1].Split(',').ToList(),
                            CorrectOptionIndex = int.Parse(parts[2]),
                            Points = int.Parse(parts[3]),
                            Duration = int.Parse(parts[4])
                        };
                        _questions.Add(question);
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine($"Error reading file: {e.Message}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error initializing match: {e.Message}");
            }
        }

        public void StartMatch()
        {
            if (_status != "upcoming")
            {
                throw new InvalidOperationException("Match has already started or ended.");
            }

            _status = "active";

            // Pure bot vs bot: use random simulation
            if (_home.Bot && _away.Bot)
            {
                BotPlay();
                EndMatch();
                return;
            }

            // At least one human: use question-based play
            InitializeMatch();

            if (_questions.Count == 0)
            {
                // No questions available, fallback to bot logic
                Console.WriteLine("No questions available. Falling back to bot simulation for this match.");
                BotPlay();
                EndMatch();
                return;
            }

            PlayHumanMatch();
            EndMatch();
        }

        public void EndMatch()
        {
            if (_status != "active")
            {
                throw new InvalidOperationException("Match is not active.");
            }
            _status = "finished";

            if (_eventType == "tournament")
            {
                Console.WriteLine($"{_home.Name} {_score[0]}:{_score[1]} {_away.Name}");
            }
        }

        /// <summary>
        /// Random simulation for bot vs bot matches (your original behavior).
        /// </summary>
        private void BotPlay()
        {
            Random rand = new Random();

            _score[0] = rand.Next(0, 10);
            for (int i = 0; i < _score[0]; i++)
            {
                _home.ScoreGoal();
                _away.ConcedeGoal();
            }

            _score[1] = rand.Next(0, 10);
            for (int i = 0; i < _score[1]; i++)
            {
                _away.ScoreGoal();
                _home.ConcedeGoal();
            }
        }

        /// <summary>
        /// Question-based play for matches involving at least one human.
        /// 
        /// Logic used:
        /// - If both sides are human: questions alternate between home and away.
        /// - If only one side is human: that side answers all questions.
        /// - Each correctly answered question awards "Points" goals to that side.
        /// </summary>
        private void PlayHumanMatch()
        {
            Console.WriteLine($"\n=== {_home.Name} vs {_away.Name} ===");
            Console.WriteLine("This match will be decided by quiz questions.");
            Console.WriteLine("Enter the option number (1, 2, 3, ...) for your answer.\n");

            bool homeIsHuman = !_home.Bot;
            bool awayIsHuman = !_away.Bot;

            for (int i = 0; i < _questions.Count; i++)
            {
                Question q = _questions[i];

                int answeringSideIndex;   // 0 = home, 1 = away

                if (homeIsHuman && awayIsHuman)
                {
                    // Alternate: even questions -> home, odd -> away
                    answeringSideIndex = i % 2;
                }
                else if (homeIsHuman)
                {
                    answeringSideIndex = 0;
                }
                else
                {
                    answeringSideIndex = 1;
                }

                IParticipant currentParticipant = answeringSideIndex == 0 ? _home : _away;
                IParticipant otherParticipant = answeringSideIndex == 0 ? _away : _home;

                Console.WriteLine($"Question {i + 1} for {currentParticipant.Name}:");
                Console.WriteLine(q.Text);

                for (int optIndex = 0; optIndex < q.Options.Count; optIndex++)
                {
                    Console.WriteLine($"{optIndex + 1}. {q.Options[optIndex]}");
                }

                Console.Write($"You have {q.Duration} seconds. Your answer (1-{q.Options.Count}): ");

                // Simple synchronous input; Duration is informational here.
                string? input = Console.ReadLine();
                int chosenIndex;
                if (!int.TryParse(input, out chosenIndex))
                {
                    Console.WriteLine("Invalid input. Answer counted as incorrect.\n");
                    continue;
                }

                chosenIndex -= 1; // convert 1-based choice to 0-based index

                if (chosenIndex == q.CorrectOptionIndex)
                {
                    Console.WriteLine("Correct!\n");
                    // Award "Points" goals to the answering side
                    for (int p = 0; p < q.Points; p++)
                    {
                        if (answeringSideIndex == 0)
                        {
                            _score[0]++;
                            _home.ScoreGoal();
                            _away.ConcedeGoal();
                        }
                        else
                        {
                            _score[1]++;
                            _away.ScoreGoal();
                            _home.ConcedeGoal();
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Incorrect. The correct answer was option {q.CorrectOptionIndex + 1}.\n");
                    // No goals on incorrect answer (you can tweak this if you want penalties)
                }
            }

            Console.WriteLine($"End of questions. Final quiz score (goals):");
            Console.WriteLine($"{_home.Name} {_score[0]} - {_score[1]} {_away.Name}\n");
        }

        public void Summary()
        {
            Console.WriteLine("Match Summary:");
            Console.WriteLine($"{_home.Name} vs {_away.Name}");
            Console.WriteLine($"Final Score: {_home.Name} {_score[0]} - {_score[1]} {_away.Name}");
            Console.WriteLine($"Status: {_status}");
        }
    }
}
