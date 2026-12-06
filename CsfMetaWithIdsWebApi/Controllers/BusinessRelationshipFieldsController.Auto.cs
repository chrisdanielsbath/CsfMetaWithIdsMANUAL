/****************************
 * BusinessRelationshipFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="BusinessRelationshipField" /> entity
    /// </summary>
    [Route("api/BusinessRelationshipFields")]
    [ApiController]
    public partial class BusinessRelationshipFieldsController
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
        /// creates a new instance of the BusinessRelationshipFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public BusinessRelationshipFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private IBusinessRelationshipFieldRepository Repo
        {
            get
            {
                return UnitOfWork.BusinessRelationshipFields;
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
                            cfg.CreateMap<DbEntities.BusinessRelationshipField, BusinessRelationshipFieldDto>();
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
                            cfg.CreateMap<BusinessRelationshipFieldDto, DbEntities.BusinessRelationshipField>();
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
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        private BusinessRelationshipFieldDto MapToDto(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return ToDtoMapper.Map<BusinessRelationshipFieldDto>(businessRelationshipField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="businessRelationshipFields"></param>
        /// <returns></returns>
        private IEnumerable<BusinessRelationshipFieldDto> MapToDto(IEnumerable<DbEntities.BusinessRelationshipField> businessRelationshipFields)
        {
            return ToDtoMapper.Map<IEnumerable<BusinessRelationshipFieldDto>>(businessRelationshipFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="businessRelationshipFieldDto"></param>
        /// <returns></returns>
        private DbEntities.BusinessRelationshipField MapFromDto(BusinessRelationshipFieldDto businessRelationshipFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.BusinessRelationshipField>(businessRelationshipFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="businessRelationshipFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.BusinessRelationshipField> MapFromDto(IEnumerable<BusinessRelationshipFieldDto> businessRelationshipFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.BusinessRelationshipField>>(businessRelationshipFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        private ResponseWrapper<BusinessRelationshipFieldDto> BuildResponse(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return new ResponseWrapper<BusinessRelationshipFieldDto>(MapToDto(businessRelationshipField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="businessRelationshipFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<BusinessRelationshipFieldDto>> BuildResponse(
            IEnumerable<DbEntities.BusinessRelationshipField> businessRelationshipFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<BusinessRelationshipFieldDto>>(
                    MapToDto(businessRelationshipFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpGet("{businessRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByBusinessRelationshipFieldIdAsync(int businessRelationshipFieldId)
        {
            DbEntities.BusinessRelationshipField businessRelationshipField = await (Repo.GetRichEntityByBusinessRelationshipFieldIdAsync(businessRelationshipFieldId));
            if (businessRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(businessRelationshipField)); // 200
            }
        }

        /// <summary>
        /// Gets all BusinessRelationshipField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.BusinessRelationshipField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.BusinessRelationshipField> businessRelationshipFields = await (Repo.FindAsync(
                    businessRelationshipField => true,
                    businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (businessRelationshipFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(businessRelationshipFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new BusinessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessRelationshipField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBusinessRelationshipFieldAsync(BusinessRelationshipFieldDto businessRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.BusinessRelationshipField businessRelationshipField = MapFromDto(businessRelationshipFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(businessRelationshipField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + businessRelationshipField.BusinessRelationshipFieldId.ToString()),
                    BuildResponse(businessRelationshipField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <param name="businessRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{businessRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.BusinessRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateBusinessRelationshipFieldAsync(
            int businessRelationshipFieldId,
            BusinessRelationshipFieldDto businessRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.BusinessRelationshipField businessRelationshipField = await (Repo.GetByBusinessRelationshipFieldIdAsync(businessRelationshipFieldId));
                if (businessRelationshipField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    businessRelationshipField = MapFromDto(businessRelationshipFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(businessRelationshipField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(businessRelationshipField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{businessRelationshipFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBusinessRelationshipFieldAsync(int businessRelationshipFieldId)
        {
            DbEntities.BusinessRelationshipField businessRelationshipField = await (Repo.GetByBusinessRelationshipFieldIdAsync(businessRelationshipFieldId));
            if (businessRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(businessRelationshipField);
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
