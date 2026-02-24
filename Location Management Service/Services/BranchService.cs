using AutoMapper;
using Location_Management_Service.Data;
using Location_Management_Service.DTOs;
using Location_Management_Service.Exceptions;
using Location_Management_Service.Interface;
using Location_Management_Service.Models;
using Microsoft.EntityFrameworkCore;

namespace Location_Management_Service.Services
{
    public class BranchService : IBranchService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public BranchService(ApplicationDbContext dbcontext , IMapper mapper)
        {
            _dbContext = dbcontext;
            _mapper = mapper;
        }
        public async Task AddBranchAsync(BranchDto dto)
        {
           var data = _mapper.Map<Branch>(dto);
           await _dbContext.branches.AddAsync(data);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<FetchBranchDto>> FetchBranch()
        {
          var data= await _dbContext.branches.Include(e => e.City).Where(e => e.DeletedAt == null).ToListAsync();
            if (data == null)
                throw new NotFoundException("Branch Not found");
           return _mapper.Map<List<FetchBranchDto>>(data);
        }

        public async Task<FetchBranchDto> FetchBranchById(int branchid)
        {
            var data = await _dbContext.branches.Include(e => e.City).FirstOrDefaultAsync(e => e.Id == branchid);

            if (data == null)
                throw new NotFoundException("branch Not found");
            return _mapper.Map<FetchBranchDto>(data);
        }
    }
}
