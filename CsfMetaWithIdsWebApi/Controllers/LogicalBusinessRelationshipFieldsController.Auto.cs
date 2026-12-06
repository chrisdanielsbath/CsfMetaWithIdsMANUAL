/****************************
 * LogicalBusinessRelationshipFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="LogicalBusinessRelationshipField" /> entity
    /// </summary>
    [Route("api/LogicalBusinessRelationshipFields")]
    [ApiController]
    public partial class LogicalBusinessRelationshipFieldsController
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
        /// creates a new instance of the LogicalBusinessRelationshipFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public LogicalBusinessRelationshipFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private ILogicalBusinessRelationshipFieldRepository Repo
        {
            get
            {
                return UnitOfWork.LogicalBusinessRelationshipFields;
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
                            cfg.CreateMap<DbEntities.LogicalBusinessRelationshipField, LogicalBusinessRelationshipFieldDto>();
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
                            cfg.CreateMap<LogicalBusinessRelationshipFieldDto, DbEntities.LogicalBusinessRelationshipField>();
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
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        private LogicalBusinessRelationshipFieldDto MapToDto(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return ToDtoMapper.Map<LogicalBusinessRelationshipFieldDto>(logicalBusinessRelationshipField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="logicalBusinessRelationshipFields"></param>
        /// <returns></returns>
        private IEnumerable<LogicalBusinessRelationshipFieldDto> MapToDto(IEnumerable<DbEntities.LogicalBusinessRelationshipField> logicalBusinessRelationshipFields)
        {
            return ToDtoMapper.Map<IEnumerable<LogicalBusinessRelationshipFieldDto>>(logicalBusinessRelationshipFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldDto"></param>
        /// <returns></returns>
        private DbEntities.LogicalBusinessRelationshipField MapFromDto(LogicalBusinessRelationshipFieldDto logicalBusinessRelationshipFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.LogicalBusinessRelationshipField>(logicalBusinessRelationshipFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.LogicalBusinessRelationshipField> MapFromDto(IEnumerable<LogicalBusinessRelationshipFieldDto> logicalBusinessRelationshipFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.LogicalBusinessRelationshipField>>(logicalBusinessRelationshipFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        private ResponseWrapper<LogicalBusinessRelationshipFieldDto> BuildResponse(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return new ResponseWrapper<LogicalBusinessRelationshipFieldDto>(MapToDto(logicalBusinessRelationshipField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalBusinessRelationshipFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<LogicalBusinessRelationshipFieldDto>> BuildResponse(
            IEnumerable<DbEntities.LogicalBusinessRelationshipField> logicalBusinessRelationshipFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<LogicalBusinessRelationshipFieldDto>>(
                    MapToDto(logicalBusinessRelationshipFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpGet("{logicalBusinessRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByLogicalBusinessRelationshipFieldIdAsync(int logicalBusinessRelationshipFieldId)
        {
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField = await (Repo.GetRichEntityByLogicalBusinessRelationshipFieldIdAsync(logicalBusinessRelationshipFieldId));
            if (logicalBusinessRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalBusinessRelationshipField)); // 200
            }
        }

        /// <summary>
        /// Gets all LogicalBusinessRelationshipField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.LogicalBusinessRelationshipField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.LogicalBusinessRelationshipField> logicalBusinessRelationshipFields = await (Repo.FindAsync(
                    logicalBusinessRelationshipField => true,
                    logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (logicalBusinessRelationshipFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalBusinessRelationshipFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new LogicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessRelationshipField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLogicalBusinessRelationshipFieldAsync(LogicalBusinessRelationshipFieldDto logicalBusinessRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField = MapFromDto(logicalBusinessRelationshipFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(logicalBusinessRelationshipField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId.ToString()),
                    BuildResponse(logicalBusinessRelationshipField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <param name="logicalBusinessRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{logicalBusinessRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalBusinessRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLogicalBusinessRelationshipFieldAsync(
            int logicalBusinessRelationshipFieldId,
            LogicalBusinessRelationshipFieldDto logicalBusinessRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField = await (Repo.GetByLogicalBusinessRelationshipFieldIdAsync(logicalBusinessRelationshipFieldId));
                if (logicalBusinessRelationshipField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    logicalBusinessRelationshipField = MapFromDto(logicalBusinessRelationshipFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(logicalBusinessRelationshipField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(logicalBusinessRelationshipField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{logicalBusinessRelationshipFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLogicalBusinessRelationshipFieldAsync(int logicalBusinessRelationshipFieldId)
        {
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField = await (Repo.GetByLogicalBusinessRelationshipFieldIdAsync(logicalBusinessRelationshipFieldId));
            if (logicalBusinessRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(logicalBusinessRelationshipField);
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
