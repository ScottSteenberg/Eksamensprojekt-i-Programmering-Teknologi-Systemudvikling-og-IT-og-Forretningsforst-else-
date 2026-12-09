using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;

namespace Ironmanclasslib.Repositories;

public class AthleteRepository(IronmanDBContext context) : IAthleteRepository
{
   public Athlete? GetByAspNetUserId(string aspNetUserId)
    {
        return context.Athletes.FirstOrDefault(athlete => athlete.AspNetUserId == aspNetUserId);
    }

    public void Create(Athlete athlete)
    {
        context.Athletes.Add(athlete);
        context.SaveChanges();
    }

    public void Update(Athlete athlete)
    {
        context.Athletes.Update(athlete);
        context.SaveChanges();
    }
}

