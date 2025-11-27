using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class PreferenceRepository : Repository<Preference>, IPreferenceRepository
{
    public PreferenceRepository(EatCraftDbContext context) : base(context)
    {
    }

}
