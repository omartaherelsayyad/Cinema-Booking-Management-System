using BMS2.DTOS;
using BMS2.IRepos;
using BMS2.Models;

namespace BMS2.Repos
{
    public class BankCardRepo:IBankCardRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public BankCardRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }
        public void AddBankCard(AddBankCardDto dto)
        {
            var add = new BankCard
            {
                BankCardNumber = dto.BankCardNumber,
                BankCardExpiryDate = dto.BankCardExpiryDate,
                
            };
            _context.bankCards.Add(add);
            _context.SaveChanges();
        }
    }
}
