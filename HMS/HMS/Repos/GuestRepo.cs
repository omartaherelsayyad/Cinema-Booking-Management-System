using HMS.Dtos;
using HMS.IRepos;
using HMS.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace HMS.Repos
{
    public class GuestRepo:IGuestRepo
    {
        private readonly DBContextttttttttttt _context;
        public GuestRepo(DBContextttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewGuestDto dto)
        {
            Guest add = new Guest
            {
                GuestEmail = dto.GuestEmail,
                GuestName = dto.GuestName,
                
                room=new Room
                {
                    RoomNumber=dto.roomDto.RoomNumber,
                    RoomType=dto.roomDto.RoomType,
                }
                
            };
            if (dto.StaffId != null)
            {
                var staff = _context.staffs.FirstOrDefault(x => x.StaffId == dto.StaffId);
                if(staff != null)
                {
                    add.Staffs.Add(staff);
                }
            }
            _context.guests.Add(add);
            _context.SaveChanges();
        }
        public List<GetAllGuestsDto> GetAllGuests()
        {
            var get = _context.guests.Include(x => x.room)
                .Include(x => x.Staffs).Select(x => new GetAllGuestsDto
                {
                    GuestEmail = x.GuestEmail,
                    GuestName = x.GuestName,
                    roomDto = new RoomDto
                    {
                        RoomNumber = x.room.RoomNumber,
                        RoomType = x.room.RoomType,
                    },
                    staffDtos = x.Staffs.Select(x => new StaffDto
                    {
                        StaffEmail = x.StaffEmail,
                        StaffName = x.StaffName,
                        StaffPhone = x.StaffPhone,
                    }).ToList(),
                }).ToList();
           return get;
               
        }
        public bool Delete(int id)
        {
            var del = _context.guests.Include(x => x.room)
                .Include(x => x.Staffs)
                .FirstOrDefault(x => x.GuestId == id);
            if(del == null)
            {
                return false;
            }
           if(del.room!=null)
            {
                _context.rooms.Remove(del.room);
            }
            del.Staffs.Clear();
            _context.guests.Remove(del);
            _context.SaveChanges();
            return true;
        }
        public bool Update(UpdateGuestDto dto, int id)
        {
            var upd = _context.guests.Include(x => x.room)
            .Include(x => x.Staffs)
            .FirstOrDefault(x => x.GuestId == id);

            if (upd == null)
            {
                return false;
            }

            upd.GuestName = dto.GuestName;
            upd.GuestEmail = dto.GuestEmail;

            upd.room.RoomNumber = dto.roomDto.RoomNumber;
            upd.room.RoomType = dto.roomDto.RoomType;

            if (dto.StaffId > 0)
            {
                var staff = _context.staffs
                                    .FirstOrDefault(x => x.StaffId == dto.StaffId);

                if (staff != null)
                {
                    upd.Staffs.Clear();
                    upd.Staffs.Add(staff);
                }
            }
            _context.SaveChanges();
            return true;
        }
    }
}

