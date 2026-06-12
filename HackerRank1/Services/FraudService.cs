using HackerRank1.Entities;
using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HackerRank1.Services
{
    public interface IFraudService
    {
        Task<List<Fraud>> GetAllAsync();
        Task AddAsync(Fraud fraud);
    }

    public class FraudService : IFraudService
    {
        private readonly LibraryContext _context;

        public FraudService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<List<Fraud>> GetAllAsync()
        {
            return await _context.Frauds.ToListAsync();
        }

        public async Task AddAsync(Fraud fraud)
        {
            _context.Frauds.Add(fraud);
            await _context.SaveChangesAsync();
        }
    }
}