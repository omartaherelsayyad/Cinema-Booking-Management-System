using HMS.Dtos;

namespace HMS.IRepos
{
    public interface IGuestRepo
    {
        public void Add(AddNewGuestDto dto);
        public List<GetAllGuestsDto> GetAllGuests();
        public bool Delete(int id);
        public bool Update(UpdateGuestDto dto,int id);
    }
}
