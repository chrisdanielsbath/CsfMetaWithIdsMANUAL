/****************************
 * LogicalIndexFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="LogicalIndexField" /> entity
    /// </summary>
    [Route("api/LogicalIndexFields")]
    [ApiController]
    public partial class LogicalIndexFieldsController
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
        /// creates a new instance of the LogicalIndexFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public LogicalIndexFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private ILogicalIndexFieldRepository Repo
        {
            get
            {
                return UnitOfWork.LogicalIndexFields;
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
                            cfg.CreateMap<DbEntities.LogicalIndexField, LogicalIndexFieldDto>();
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
                            cfg.CreateMap<LogicalIndexFieldDto, DbEntities.LogicalIndexField>();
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
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        private LogicalIndexFieldDto MapToDto(DbEntities.LogicalIndexField logicalIndexField)
        {
            return ToDtoMapper.Map<LogicalIndexFieldDto>(logicalIndexField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="logicalIndexFields"></param>
        /// <returns></returns>
        private IEnumerable<LogicalIndexFieldDto> MapToDto(IEnumerable<DbEntities.LogicalIndexField> logicalIndexFields)
        {
            return ToDtoMapper.Map<IEnumerable<LogicalIndexFieldDto>>(logicalIndexFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalIndexFieldDto"></param>
        /// <returns></returns>
        private DbEntities.LogicalIndexField MapFromDto(LogicalIndexFieldDto logicalIndexFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.LogicalIndexField>(logicalIndexFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalIndexFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.LogicalIndexField> MapFromDto(IEnumerable<LogicalIndexFieldDto> logicalIndexFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.LogicalIndexField>>(logicalIndexFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        private ResponseWrapper<LogicalIndexFieldDto> BuildResponse(DbEntities.LogicalIndexField logicalIndexField)
        {
            return new ResponseWrapper<LogicalIndexFieldDto>(MapToDto(logicalIndexField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalIndexFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<LogicalIndexFieldDto>> BuildResponse(
            IEnumerable<DbEntities.LogicalIndexField> logicalIndexFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<LogicalIndexFieldDto>>(
                    MapToDto(logicalIndexFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        [HttpGet("{logicalIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByLogicalIndexFieldIdAsync(int logicalIndexFieldId)
        {
            DbEntities.LogicalIndexField logicalIndexField = await (Repo.GetRichEntityByLogicalIndexFieldIdAsync(logicalIndexFieldId));
            if (logicalIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalIndexField)); // 200
            }
        }

        /// <summary>
        /// Gets all LogicalIndexField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.LogicalIndexField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.LogicalIndexField> logicalIndexFields = await (Repo.FindAsync(
                    logicalIndexField => true,
                    logicalIndexField => logicalIndexField.LogicalIndexFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (logicalIndexFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalIndexFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new LogicalIndexField
        /// </summary>
        /// <param name="logicalIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalIndexField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLogicalIndexFieldAsync(LogicalIndexFieldDto logicalIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalIndexField logicalIndexField = MapFromDto(logicalIndexFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(logicalIndexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + logicalIndexField.LogicalIndexFieldId.ToString()),
                    BuildResponse(logicalIndexField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <param name="logicalIndexFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{logicalIndexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalIndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLogicalIndexFieldAsync(
            int logicalIndexFieldId,
            LogicalIndexFieldDto logicalIndexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalIndexField logicalIndexField = await (Repo.GetByLogicalIndexFieldIdAsync(logicalIndexFieldId));
                if (logicalIndexField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    logicalIndexField = MapFromDto(logicalIndexFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(logicalIndexField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(logicalIndexField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{logicalIndexFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLogicalIndexFieldAsync(int logicalIndexFieldId)
        {
            DbEntities.LogicalIndexField logicalIndexField = await (Repo.GetByLogicalIndexFieldIdAsync(logicalIndexFieldId));
            if (logicalIndexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(logicalIndexField);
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
