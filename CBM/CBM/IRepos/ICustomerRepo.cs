using CBM.Dtos;

namespace CBM.IRepos
{
    public interface ICustomerRepo
    {
        public void AddNewCustomer(AddNewCustomerDto dto);
        public List<GetCustomer>  GetCustomer();
        public void Update(AddNewCustomerDto dto, int id, out bool isFound);
        public bool Delete(int id);
    }
}
