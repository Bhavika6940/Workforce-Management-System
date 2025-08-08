using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.MasterCodes;
using Microsoft.Extensions.Logging;
using System.Reflection.Emit;

namespace JobPortal.Application.Services
{
    public class MasterCodeService : IMasterCodeService
    {
        private readonly ILogger<MasterCodeService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ICacheService _cache;
        private readonly IUserContextService _userContext;
        public MasterCodeService(ILogger<MasterCodeService> logger, IUnitOfWork uow, 
            IMapper mapper, ICacheService cache, IUserContextService userContext) 
        {
            _logger = logger;
            _uow = uow;
            _mapper = mapper;
            _cache = cache;
            _userContext = userContext;
        }

        public async Task<Result<List<MasterCodeDto>>> GetMasterCodesByTypeAsync(string codeType)
        {
            string cacheKey = $"MasterCodes_{codeType}";
            
            var result  = await _cache.GetOrAddAsync(cacheKey, async() =>
            {
                var masterCodes = await _uow.MasterCodes.GetByCodeTypeAsync(codeType);
                return _mapper.Map<List<MasterCodeDto>>(masterCodes); ; 
            });
            
            return Result<List<MasterCodeDto>>.Success(result, "Master code with type fetched successfully."); 
        }

        public async Task<Result<bool>> CheckValidMasterCodeAsync(int id, string codeType)
        {
            bool result = await _uow.MasterCodes.IsValidCodeIdAsync(id, codeType);

            if (!result)
            {
                _logger.LogWarning("No master code found with this id and type : {codeType}", codeType);
                return Result<bool>.Fail($"No master code found with this type {codeType}");
            }

            return Result<bool>.Success(result, "Master code with id and type fetched successfully.");
        }

        public async Task<Result<int>> AddMasterCodeAsync(CreateMasterCodeDto createMasterCodeDto)
        {
            var masterCode = _mapper.Map<MasterCode>(createMasterCodeDto);
            var currentUserId = _userContext.GetCurrentUserId();
            masterCode.CreatedBy = currentUserId;
            masterCode.ModifiedBy = currentUserId;

            await _uow.MasterCodes.AddAsync(masterCode);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(masterCode.Id, "Master code added successfully.");
        }

        public async Task<Result<int>>UpdateMasterCodeAsync(UpdateMasterCodeDto updateMasterCodeDto)
        {
            var masterCode = await _uow.MasterCodes.GetByIdAsync(updateMasterCodeDto.Id);
            if (masterCode == null)
            {
                _logger.LogWarning("Master code does not exist with same id : {id} ", updateMasterCodeDto.Id);
                return Result<int>.Fail($"Master code does not exist with same id : { updateMasterCodeDto.Id}");
            }

            _mapper.Map(updateMasterCodeDto, masterCode);
            var currentUserId = _userContext.GetCurrentUserId();
            masterCode.ModifiedBy = currentUserId;

            _uow.MasterCodes.Update(masterCode);
            await _uow.SaveChangesAsync();
            _cache.Remove($"MasterCodes_{masterCode.CodeType}");

            return Result<int>.Success(updateMasterCodeDto.Id, "Master code updated successfully.");
        }

        public async Task<Result<int>> DeleteMasterCodeAsync(int id)
        {
            var masterCode = await _uow.MasterCodes.GetByIdAsync(id);
            if (masterCode == null)
            {
                _logger.LogWarning("Master code does not exist with same id : {id} ", id);
                return Result<int>.Fail($"Master code does not exist with same id : {id}");
            }

            var currentUserId = _userContext.GetCurrentUserId();
            masterCode.ModifiedBy = currentUserId;
            masterCode.IsDeleted = true;

            _uow.MasterCodes.Delete(masterCode);
            await _uow.SaveChangesAsync();
            _cache.Remove($"MasterCodes_{masterCode.CodeType}");

            return Result<int>.Success(masterCode.Id, "Master code deleted successfully.");
        }
    }
}
