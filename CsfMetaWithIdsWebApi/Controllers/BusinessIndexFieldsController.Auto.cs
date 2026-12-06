/****************************
 * BusinessIndexFieldsController.Auto.cs
 ****************************/
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;
using CsfMetaWithIds.Services;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.WebApi.Controllers
{
    /// <summary>
    /// WebApi Controller class for the <see cref="BusinessIndexField" /> entity
    /// </summary>
    [Route("api/BusinessIndexFields")]
    [ApiController]
    public partial class BusinessIndexFieldsController
        : ControllerBase
    {

        #region Instance Variables

        // the mapper to be used when converting to Dtos
        private IMapper toDtoMapper;

        // the mapper to be used when converting from Dtos
        private IMapper fromDtoMapper;

        #endregion

        #region Constructors

        /// <summary>
        /// creates a new instance of the BusinessIndexFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public BusinessIndexFieldsController(CsfMetaWithIdsDbContext dbContext)
        {
            UnitOfWork = new CsfMetaWithIdsDbUnitOfWork(dbContext);
        }

        #endregion

        #region Static properties

        /// <summary>
        /// The LoggerFactory to be used within mappers
        /// </summary>
        public static ILoggerFactory LoggerFactory { get; set; } = new LoggerFactory();

        #endregion

        #region Instance properties

        /// <summary>
        /// the unit of work
        /// </summary>
        private ICsfMetaWithIdsDbUnitOfWork UnitOfWork { get; }

        /// <summary>
        /// the repository through which to access data
        /// </summary>
        private IBusinessIndexFieldRepository Repo
        {
            get
            {
                return UnitOfWork.BusinessIndexFields;
            }
        }

        /// <summary>
        /// the mapper to be used when converting to Dtos
        /// </summary>
        private IMapper ToDtoMapper
        {
            get
            {
                if (toDtoMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<DbEntities.BusinessIndexField, BusinessIndexFieldDto>();
                        },
                        LoggerFactory);
                    toDtoMapper = config.CreateMapper();    
                }
                return (toDtoMapper);
            }
        }

        /// <summary>
        /// the mapper to be used when converting from Dtos
        /// </summary>
        private IMapper FromDtoMapper
        {
            get
            {
                if (fromDtoMapper == null)
                {
                    MapperConfiguration config = new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<BusinessIndexFieldDto, DbEntities.BusinessIndexField>();
                        },
                        LoggerFactory);
                    fromDtoMapper = config.CreateMapper();
                }
                return (fromDtoMapper);
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        private BusinessIndexFieldDto MapToDto(DbEntities.BusinessIndexField businessIndexField)
        {
            return ToDtoMapper.Map<BusinessIndexFieldDto>(businessIndexField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="businessIndexFields"></param>
        /// <returns></returns>
        private IEnumerable<BusinessIndexFieldDto> MapToDto(IEnumerable<DbEntities.BusinessIndexField> businessIndexFields)
        {
            return ToDtoMapper.Map<IEnumerable<BusinessIndexFieldDto>>(businessIndexFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="businessIndexFieldDto"></param>
        /// <returns></returns>
        private DbEntities.BusinessIndexField MapFromDto(BusinessIndexFieldDto businessIndexFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.BusinessIndexField>(businessIndexFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="businessIndexFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.BusinessIndexField> MapFromDto(IEnumerable<BusinessIndexFieldDto> businessIndexFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.BusinessIndexField>>(businessIndexFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="businessIndexField"></param>
        /// <returns></returns>
        private ResponseWrapper<BusinessIndexFieldDto> BuildResponse(DbEntities.BusinessIndexField businessIndexField)
        {
            return new ResponseWrapper<BusinessIndexFieldDto>(MapToDto(businessIndexField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="businessIndexFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<BusinessIndexFieldDto>> BuildResponse(
            IEnumerable<DbEntities.BusinessIndexField> businessIndexFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<BusinessIndexFieldDto>>(
                    MapToDto(businessIndexFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        [HttpGet("{businessIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByBusinessIndexFieldIdAsync(int businessIndexFieldId)
        {
            DbEntities.BusinessIndexField businessIndexField = await (Repo.GetRichEntityByBusinessIndexFieldIdAsync(businessIndexFieldId));
            if (businessIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(businessIndexField)); // 200
            }
        }

        /// <summary>
        /// Gets all BusinessIndexField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.BusinessIndexField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.BusinessIndexField> businessIndexFields = await (Repo.FindAsync(
                    businessIndexField => true,
                    businessIndexField => businessIndexField.BusinessIndexFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (businessIndexFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(businessIndexFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new BusinessIndexField
        /// </summary>
        /// <param name="businessIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessIndexField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBusinessIndexFieldAsync(BusinessIndexFieldDto businessIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.BusinessIndexField businessIndexField = MapFromDto(businessIndexFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(businessIndexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + businessIndexField.BusinessIndexFieldId.ToString()),
                    BuildResponse(businessIndexField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <param name="businessIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{businessIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateBusinessIndexFieldAsync(
            int businessIndexFieldId,
            BusinessIndexFieldDto businessIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.BusinessIndexField businessIndexField = await (Repo.GetByBusinessIndexFieldIdAsync(businessIndexFieldId));
                if (businessIndexField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    businessIndexField = MapFromDto(businessIndexFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(businessIndexField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(businessIndexField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{businessIndexFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBusinessIndexFieldAsync(int businessIndexFieldId)
        {
            DbEntities.BusinessIndexField businessIndexField = await (Repo.GetByBusinessIndexFieldIdAsync(businessIndexFieldId));
            if (businessIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(businessIndexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return NoContent(); // 204
            }
        }

        #endregion
    }
}
