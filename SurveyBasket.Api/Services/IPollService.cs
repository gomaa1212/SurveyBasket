using SurveyBasket.Api.Models;

namespace SurveyBasket.Api.Services
{
    public interface IPollService
    {
        IEnumerable<Poll> GetPolls();
        Poll GetPoll(int id);
        Poll Add(Poll poll);
        bool Update(Poll poll);
        bool Delete(int id);
    }
}
