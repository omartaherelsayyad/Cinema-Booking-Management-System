using BMS2.DTOS;

namespace BMS2.IRepos
{
    public interface IAccountRepo
    {
        public (bool isSuccess, string message) AddAccount(AddAccountDto dto);
        public List<GetAccount> getAccounts();
        public void UpdateAccounts(int id,UpdateAccountDto dto);
        public void DeleteAccount(int id);
    }
}
