using BMS2.DTOS;
using BMS2.IRepos;
using BMS2.Models;
using Microsoft.EntityFrameworkCore;

namespace BMS2.Repos
{
    public class CustomerRepo:ICustomerRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public CustomerRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }
        public void AddNewCustomer(AddCustomerDto dto)
        {
            var add = new Customer
            {
                CustomerEmail = dto.CustomerEmail,
                CustomerName = dto.CustomerName,
                CustomerPhone = dto.CustomerPhone,
                BankCardId = dto.BankCardId,
            };
            _context.customers.Add(add);
            _context.SaveChanges();
            
        }
        public List<GetAllCustomers> GetAllCustomer()
        {
            var get = _context.customers.Select(x => new GetAllCustomers
            {
                CustomerEmail = x.CustomerEmail,
                CustomerName = x.CustomerName,
                CustomerPhone = x.CustomerPhone,
                AccountList = x.accounts.Select(s => new AccountDto
                {
                    AccountNumber = s.AccountNumber,
                    AccountBalance = s.AccountBalance,
                }).ToList(),
                BankCardDto = new BankCardDto
                {
                    BankCardExpiryDate = x.bankCard.BankCardExpiryDate,
                    BankCardNumber=x.bankCard.BankCardNumber,
                }
                
            }).ToList();
           return get;

        }
        public GetCustomerById GetCustomersById(int id)
        {
            var customer = _context.customers
                .Include(c => c.bankCard)
                .Include(k=>k.accounts)
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
                return null;

            return new GetCustomerById
            {
                CustomerEmail = customer.CustomerEmail,
                CustomerName = customer.CustomerName,
                CustomerPhone = customer.CustomerPhone,
                
                AccountDtos = customer.accounts.Select(s => new AccountDto
                {
                     AccountNumber = s.AccountNumber,
                     AccountBalance = s.AccountBalance,
                }).ToList(),
                
                BankCardDto = customer.bankCard == null ? null : new BankCardDto
                {
                    BankCardExpiryDate = customer.bankCard.BankCardExpiryDate.Date,
                    BankCardNumber = customer.bankCard.BankCardNumber
                }


            };
        }




    }
}
