/****************************
 * FieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Field" /> entity
    /// </summary>
    [Route("api/Fields")]
    [ApiController]
    public partial class FieldsController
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
        /// creates a new instance of the FieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public FieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private IFieldRepository Repo
        {
            get
            {
                return UnitOfWork.Fields;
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
                            cfg.CreateMap<DbEntities.Field, FieldDto>();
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
                            cfg.CreateMap<FieldDto, DbEntities.Field>();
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
        /// <param name="field"></param>
        /// <returns></returns>
        private FieldDto MapToDto(DbEntities.Field field)
        {
            return ToDtoMapper.Map<FieldDto>(field);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="fields"></param>
        /// <returns></returns>
        private IEnumerable<FieldDto> MapToDto(IEnumerable<DbEntities.Field> fields)
        {
            return ToDtoMapper.Map<IEnumerable<FieldDto>>(fields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="fieldDto"></param>
        /// <returns></returns>
        private DbEntities.Field MapFromDto(FieldDto fieldDto)
        {
            return FromDtoMapper.Map<DbEntities.Field>(fieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="fieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Field> MapFromDto(IEnumerable<FieldDto> fieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Field>>(fieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        private ResponseWrapper<FieldDto> BuildResponse(DbEntities.Field field)
        {
            return new ResponseWrapper<FieldDto>(MapToDto(field));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<FieldDto>> BuildResponse(
            IEnumerable<DbEntities.Field> fields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<FieldDto>>(
                    MapToDto(fields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        [HttpGet("{fieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Field>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByFieldIdAsync(int fieldId)
        {
            DbEntities.Field field = await (Repo.GetRichEntityByFieldIdAsync(fieldId));
            if (field == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(field)); // 200
            }
        }

        /// <summary>
        /// Gets all Field items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Field>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Field> fields = await (Repo.FindAsync(
                    field => true,
                    field => field.FieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (fields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(fields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Field
        /// </summary>
        /// <param name="fieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Field>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateFieldAsync(FieldDto fieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Field field = MapFromDto(fieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(field);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + field.FieldId.ToString()),
                    BuildResponse(field)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="fieldDto"></param>
        /// <returns></returns>
        [HttpPut("{fieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Field>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateFieldAsync(
            int fieldId,
            FieldDto fieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Field field = await (Repo.GetByFieldIdAsync(fieldId));
                if (field == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    field = MapFromDto(fieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(field);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(field)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        [HttpDelete("{fieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFieldAsync(int fieldId)
        {
            DbEntities.Field field = await (Repo.GetByFieldIdAsync(fieldId));
            if (field == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(field);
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
