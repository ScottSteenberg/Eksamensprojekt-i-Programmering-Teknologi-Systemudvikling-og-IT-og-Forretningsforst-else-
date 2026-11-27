using Ironmanclasslib.Data;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class CoachProfileRepository
{
    private IronmanDbContext _db;

    public CoachProfileRepository(IronmanDbContext db)
    {
        _db = db;
    }

    
}
