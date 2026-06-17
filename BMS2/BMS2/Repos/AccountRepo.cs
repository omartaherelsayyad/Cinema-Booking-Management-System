using BMS2.DTOS;
using BMS2.IRepos;
using BMS2.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BMS2.Repos
{
    public class AccountRepo:IAccountRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public AccountRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }

        public (bool isSuccess, string message) AddAccount(AddAccountDto dto)
        {
           var customer=_context.customers.Any(x=>x.CustomerId==dto.CustomerId);
            if (!customer)
            {
                return (false,"CustomerId Not Found");
            }
            var add = new Account
            {
                CustomerId = dto.CustomerId,
                AccountBalance = dto.AccountBalance,
                AccountNumber = dto.AccountNumber,
                
            };
            _context.accounts.Add(add);
            _context.SaveChanges();
            return (true,"Account Created");
        }
        public List<GetAccount> getAccounts()
        {
            var get = _context.accounts.Select(x => new GetAccount
            {
                AccountBalance = x.AccountBalance,
                AccountId = x.AccountId,
                AccountNumber=x.AccountNumber,
                CustomerId = x.CustomerId,
            }).ToList();
            return get;
        }
        public void UpdateAccounts(int id, UpdateAccountDto dto)
        {
            var upd = _context.accounts.FirstOrDefault(x => x.AccountId == id);
            var customer = _context.customers.FirstOrDefault(x => x.CustomerId == dto.CustomerId);
            if (customer==null)
            {
                throw new Exception("CustomerId Is Invalid");
            }
            if (upd != null)
            {
                upd.AccountBalance = dto.AccountBalance;
                upd.AccountNumber = dto.AccountNumber;
                upd.CustomerId = dto.CustomerId;
            }
            _context.SaveChanges();
            
        }
        public void DeleteAccount(int id)
        {
            var account = _context.accounts
                .FirstOrDefault(a => a.AccountId == id);

            if (account == null)
            {
                throw new Exception("Account not found");
            }

            _context.accounts.Remove(account);

            _context.SaveChanges();
        }
    }
}
