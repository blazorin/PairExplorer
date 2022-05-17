using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Model.Data;
using Shared.Dto;

namespace Model.Services;

public class PairServices : IPairServices
{

    private readonly ExplorerContext _context;
    private readonly IMapper _mapper;
    public PairServices(ExplorerContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<PairDto>> GetPairs(string factoryAddr, int indexFrom, int positionTo)
    {
        List<Pair> pairs = await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr)
            .Skip(indexFrom).Take(positionTo).ToListAsync();

        return _mapper.Map<List<PairDto>>(pairs) ?? new List<PairDto>();
    }

    public async Task<int> GetPairsCount(string factoryAddr)
    {
        return await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr).CountAsync();
    }

    public async Task<bool> SavePairs(IEnumerable<Pair> pairsToSave)
    {
        var toSave = pairsToSave as Pair[] ?? pairsToSave.ToArray();
        if (pairsToSave is null || toSave.Any())
            return false;

        await _context.Pairs.AddRangeAsync(toSave);
        await _context.SaveChangesAsync();

        return true;
    }
}