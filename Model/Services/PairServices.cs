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
    
    public async Task<IEnumerable<PairDto>> GetPairs(string factoryAddr, int positionFrom, int ammounToTake)
    {
        List<Pair> pairs = await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr)
            .Skip(positionFrom).Take(ammounToTake).ToListAsync();

        return _mapper.Map<List<PairDto>>(pairs) ?? new List<PairDto>();
    }

    public async Task<int> GetPairsCount(string factoryAddr)
    {
        int result;

        try
        {
            result = await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr).CountAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"PairsCount for Factory: {factoryAddr} coulnt be obtained, so we assume its 0. \n");
            result = 0;
        }
        
        return result;
    }

    public async Task<bool> SavePairs(IEnumerable<Pair> pairsToSave)
    {
        var toSave = pairsToSave as Pair[] ?? pairsToSave.ToArray();
        if (pairsToSave is null || !toSave.Any())
            return false;

        await _context.Pairs.AddRangeAsync(toSave);
        await _context.SaveChangesAsync();

        return true;
    }
}