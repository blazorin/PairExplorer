using Model.Data;

namespace Model.Services;

public class PairServices : IPairServices
{
    public Task<IEnumerable<Pair>> GetPairs(string factoryAddr, int indexFrom, int indexTo)
    {
        throw new NotImplementedException();
    }

    public Task<int> GetPairsCount(string factoryAddr)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SavePairs(IEnumerable<Pair> pairsToSave)
    {
        throw new NotImplementedException();
    }
}