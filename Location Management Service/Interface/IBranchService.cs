using Location_Management_Service.DTOs;

namespace Location_Management_Service.Interface
{
    public interface IBranchService
    {
        Task AddBranchAsync(BranchDto dto);
        Task<List<FetchBranchDto>> FetchBranch();

        Task<FetchBranchDto> FetchBranchById(int branchid);
    }
}
