using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class MasterCodeService : IMasterCodeService
    {
        private readonly ILogger<MasterCodeService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public MasterCodeService(ILogger<MasterCodeService> logger, IUnitOfWork uow, IMapper mapper) 
        {
            _logger = logger;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Result<List<MasterCodeDto>>> GetMasterCodesByTypeAsync(string codeType)
        {
            var masterCodes = await _uow.MasterCodes.GetByCodeTypeAsync(codeType);
            if (masterCodes == null)
            {
                _logger.LogWarning("No master code found with this type : {codeType}", codeType);
                return Result<List<MasterCodeDto>>.Fail($"No master code found with this type {codeType}"); 
            }

            var result = _mapper.Map<List<MasterCodeDto>>(masterCodes);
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
    }
}
