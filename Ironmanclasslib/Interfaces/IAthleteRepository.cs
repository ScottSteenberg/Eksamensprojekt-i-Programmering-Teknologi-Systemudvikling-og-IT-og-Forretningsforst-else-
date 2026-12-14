using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;

namespace Ironmanclasslib.Interfaces;

public interface IAthleteRepository
{
    public Athlete? GetByAspNetUserId(string aspNetUserId);
    public void Create(Athlete athlete);
    public void Update(Athlete athlete);
}
