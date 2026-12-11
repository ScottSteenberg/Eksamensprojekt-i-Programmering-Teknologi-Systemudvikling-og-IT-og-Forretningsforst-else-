using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;

namespace Ironmanclasslib.Repositories;

public class CoachRepository(IronmanDBContext context) : ICoachRepository
{
    public Coach? GetByAspNetUserId(string aspNetUserId)
    {
        return context.Coaches.FirstOrDefault(coach => coach.AspNetUserId == aspNetUserId);
    }

    public Coach? GetById(int coachId)
    {
        return context.Coaches.FirstOrDefault(coach => coach.Id == coachId);
    }

    public void Create(Coach coach)
    {
        context.Coaches.Add(coach);
        context.SaveChanges();
    }

    public void Update(Coach coach)
    {
        context.Coaches.Update(coach);
        context.SaveChanges();
    }
}
