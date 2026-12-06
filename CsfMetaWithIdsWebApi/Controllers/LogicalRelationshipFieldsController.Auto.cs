/****************************
 * LogicalRelationshipFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="LogicalRelationshipField" /> entity
    /// </summary>
    [Route("api/LogicalRelationshipFields")]
    [ApiController]
    public partial class LogicalRelationshipFieldsController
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
        /// creates a new instance of the LogicalRelationshipFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public LogicalRelationshipFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private ILogicalRelationshipFieldRepository Repo
        {
            get
            {
                return UnitOfWork.LogicalRelationshipFields;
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
                            cfg.CreateMap<DbEntities.LogicalRelationshipField, LogicalRelationshipFieldDto>();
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
                            cfg.CreateMap<LogicalRelationshipFieldDto, DbEntities.LogicalRelationshipField>();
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
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        private LogicalRelationshipFieldDto MapToDto(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return ToDtoMapper.Map<LogicalRelationshipFieldDto>(logicalRelationshipField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="logicalRelationshipFields"></param>
        /// <returns></returns>
        private IEnumerable<LogicalRelationshipFieldDto> MapToDto(IEnumerable<DbEntities.LogicalRelationshipField> logicalRelationshipFields)
        {
            return ToDtoMapper.Map<IEnumerable<LogicalRelationshipFieldDto>>(logicalRelationshipFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalRelationshipFieldDto"></param>
        /// <returns></returns>
        private DbEntities.LogicalRelationshipField MapFromDto(LogicalRelationshipFieldDto logicalRelationshipFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.LogicalRelationshipField>(logicalRelationshipFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="logicalRelationshipFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.LogicalRelationshipField> MapFromDto(IEnumerable<LogicalRelationshipFieldDto> logicalRelationshipFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.LogicalRelationshipField>>(logicalRelationshipFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        private ResponseWrapper<LogicalRelationshipFieldDto> BuildResponse(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return new ResponseWrapper<LogicalRelationshipFieldDto>(MapToDto(logicalRelationshipField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="logicalRelationshipFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<LogicalRelationshipFieldDto>> BuildResponse(
            IEnumerable<DbEntities.LogicalRelationshipField> logicalRelationshipFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<LogicalRelationshipFieldDto>>(
                    MapToDto(logicalRelationshipFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpGet("{logicalRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByLogicalRelationshipFieldIdAsync(int logicalRelationshipFieldId)
        {
            DbEntities.LogicalRelationshipField logicalRelationshipField = await (Repo.GetRichEntityByLogicalRelationshipFieldIdAsync(logicalRelationshipFieldId));
            if (logicalRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalRelationshipField)); // 200
            }
        }

        /// <summary>
        /// Gets all LogicalRelationshipField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.LogicalRelationshipField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.LogicalRelationshipField> logicalRelationshipFields = await (Repo.FindAsync(
                    logicalRelationshipField => true,
                    logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (logicalRelationshipFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(logicalRelationshipFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new LogicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalRelationshipField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLogicalRelationshipFieldAsync(LogicalRelationshipFieldDto logicalRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalRelationshipField logicalRelationshipField = MapFromDto(logicalRelationshipFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(logicalRelationshipField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + logicalRelationshipField.LogicalRelationshipFieldId.ToString()),
                    BuildResponse(logicalRelationshipField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <param name="logicalRelationshipFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{logicalRelationshipFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.LogicalRelationshipField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLogicalRelationshipFieldAsync(
            int logicalRelationshipFieldId,
            LogicalRelationshipFieldDto logicalRelationshipFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.LogicalRelationshipField logicalRelationshipField = await (Repo.GetByLogicalRelationshipFieldIdAsync(logicalRelationshipFieldId));
                if (logicalRelationshipField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    logicalRelationshipField = MapFromDto(logicalRelationshipFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(logicalRelationshipField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(logicalRelationshipField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{logicalRelationshipFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLogicalRelationshipFieldAsync(int logicalRelationshipFieldId)
        {
            DbEntities.LogicalRelationshipField logicalRelationshipField = await (Repo.GetByLogicalRelationshipFieldIdAsync(logicalRelationshipFieldId));
            if (logicalRelationshipField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(logicalRelationshipField);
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
