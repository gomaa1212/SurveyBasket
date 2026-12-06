using SurveyBasket.Api.Models;

namespace SurveyBasket.Api.Services
{
    public class PollService : IPollService
    {
        private readonly List<Poll> _polls = new List<Poll>
        {
            new Poll { Id = 1, Title = "Poll 1", Description = "Description for Poll 1" },
            new Poll { Id = 2, Title = "Poll 2", Description = "Description for Poll 2" },
            new Poll { Id = 3, Title = "Poll 3", Description = "Description for Poll 3" }
        };

        public Poll Add(Poll poll)
        {
            poll.Id = _polls.Max(p => p.Id) + 1;
            _polls.Add(poll);
            return poll;
        }

        public bool Delete(int id)
        {
            var poll = _polls.FirstOrDefault(p => p.Id == id);
            if (poll != null)
            {
                _polls.Remove(poll);
                return true;
            }
            return false;
        }

        public Poll GetPoll(int id)
        {
            return _polls.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Poll> GetPolls()
        {
            return _polls;
        }

        public bool Update(Poll poll)
        {
            var existingPoll = _polls.FirstOrDefault(p => p.Id == poll.Id);
            if (existingPoll != null)
            {
                existingPoll.Title = poll.Title;
                existingPoll.Description = poll.Description;
                return true;
            }
            return false;
        }
    }
}
