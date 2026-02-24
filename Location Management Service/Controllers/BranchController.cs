using Location_Management_Service.DTOs;
using Location_Management_Service.Helper;
using Location_Management_Service.Interface;
using Location_Management_Service.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Location_Management_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IBranchService _service;
        public BranchController(IBranchService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> SaveBranches(BranchDto dto)
        {
            await _service.AddBranchAsync(dto);
            return Ok(ApiResponse<String>.SuccessResponse("Branch Added", "success"));
        }

        [HttpGet]
        public async Task<IActionResult> getBranches()
        {
           var data = await _service.FetchBranch();
            return Ok(ApiResponse<List<FetchBranchDto>>.SuccessResponse(data,"success"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FetchBranchById(int id)
        {
            var data = await _service.FetchBranchById(id);
            return Ok(ApiResponse<FetchBranchDto>.SuccessResponse(data, "success"));
        }


    }
}
