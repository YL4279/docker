using AutoMapper;
using server.BLL.Interface;
using server.DAL;
using server.DAL.Interface;
using server.Models;
using server.Models.DTO;
using server.Exceptions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace server.BLL
{
    public class DonorService : IDonorService
    {
        private readonly IDonorDAL donorDAL;
        private readonly IMapper mapper;
        public DonorService(IDonorDAL donorDAL, IMapper mapper)
        {
            this.donorDAL = donorDAL;
            this.mapper = mapper;
        }
        public async Task<List<DonorDTO>> GetDonors(string? name, string? email, string? giftName)
        {
            var donors = await donorDAL.GetDonors(name, email, giftName);
            return mapper.Map<List<DonorDTO>>(donors);
        }
        public async Task<DonorDTO?> GetById(int id)
        {
            var donor = await donorDAL.GetDonorById(id);
            if (donor == null)
            {
                throw new NotFoundException($"תורם עם מזהה {id} לא נמצא במערכת.");
            }
            return mapper.Map<DonorDTO>(donor);
        }

        public async Task Post(DonorDTO donorDto)
        { 

            if (donorDto == null)
                throw new ArgumentNullException(nameof(donorDto));

            if (string.IsNullOrWhiteSpace(donorDto.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(donorDto.IdentityNumber))
                throw new ArgumentException("IdentityNumber is required.");

            var existDonor = await donorDAL.GetByIdentity(donorDto.IdentityNumber);

            var existingEmail = await donorDAL.GetByEmail(donorDto.Email);
            if (existingEmail != null)
            {
                throw new ConflictException("תורם עם כתובת אימייל זו כבר קיים במערכת.");
            }

            if (existDonor != null)
            {
                throw new ConflictException("תורם עם כתובת ת.ז זו כבר קיים במערכת.");
            }


            var donor = mapper.Map<Donor>(donorDto);
            await donorDAL.Post(donor);
        }

        public async Task<DonorDTO> Put(int id, DonorDTO donorDto)
        {
            if (donorDto == null)
                throw new ArgumentNullException();

            var existingDonor = await donorDAL.GetDonorById(id);
            if (existingDonor == null)
                throw new NotFoundException("לא ניתן לעדכן תורם שלא קיים.");

            var donorToUpdate = mapper.Map<Donor>(donorDto);
            donorToUpdate.Id = id;
            

            var updated = await donorDAL.Put(donorToUpdate);
            return mapper.Map<DonorDTO>(updated);
        }

        public async Task Delete(int id)
        {
            var donor = await donorDAL.GetDonorById(id);
            if (donor == null)
            {
                throw new NotFoundException($"Donor {id} not found");
            }
            if (donor.Donations != null && donor.Donations.Any())
            {
                throw new BusinessException("לא ניתן למחוק תורם שיש לו מתנות במערכת. יש למחוק או להעביר את המתנות קודם לכן.");
            }
            await donorDAL.Delete(id);
        }
        public async Task<DonorDTO?> GetDonorById(int id)
        {
            var donor = await donorDAL.GetDonorById(id);
            if (donor == null)
            {
                throw new NotFoundException($"Donor {id} not found");
            }
            return mapper.Map<DonorDTO>(donor);
        }

    }

}