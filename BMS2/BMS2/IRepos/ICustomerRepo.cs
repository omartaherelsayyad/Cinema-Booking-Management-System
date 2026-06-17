using BMS2.DTOS;
using BMS2.Models;

namespace BMS2.IRepos
{
    public interface ICustomerRepo
    {
        public void AddNewCustomer(AddCustomerDto dto);
        public List<GetAllCustomers> GetAllCustomer();
        public GetCustomerById GetCustomersById(int id);
    }
}
