using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface ICoachRepository
{
    Coach? GetByAspNetUserId(string aspNetUserId);
    void Create(Coach coach);
    void Update(Coach coach);
}
