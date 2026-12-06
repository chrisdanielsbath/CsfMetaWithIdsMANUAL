/****************************
 * IndexFieldsController.Auto.cs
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
    /// WebApi Controller class for the <see cref="IndexField" /> entity
    /// </summary>
    [Route("api/IndexFields")]
    [ApiController]
    public partial class IndexFieldsController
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
        /// creates a new instance of the IndexFieldsController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public IndexFieldsController(CsfMetaWithIdsDbContext dbContext)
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
        private IIndexFieldRepository Repo
        {
            get
            {
                return UnitOfWork.IndexFields;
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
                            cfg.CreateMap<DbEntities.IndexField, IndexFieldDto>();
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
                            cfg.CreateMap<IndexFieldDto, DbEntities.IndexField>();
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
        /// <param name="indexField"></param>
        /// <returns></returns>
        private IndexFieldDto MapToDto(DbEntities.IndexField indexField)
        {
            return ToDtoMapper.Map<IndexFieldDto>(indexField);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="indexFields"></param>
        /// <returns></returns>
        private IEnumerable<IndexFieldDto> MapToDto(IEnumerable<DbEntities.IndexField> indexFields)
        {
            return ToDtoMapper.Map<IEnumerable<IndexFieldDto>>(indexFields);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="indexFieldDto"></param>
        /// <returns></returns>
        private DbEntities.IndexField MapFromDto(IndexFieldDto indexFieldDto)
        {
            return FromDtoMapper.Map<DbEntities.IndexField>(indexFieldDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="indexFieldDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.IndexField> MapFromDto(IEnumerable<IndexFieldDto> indexFieldDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.IndexField>>(indexFieldDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="indexField"></param>
        /// <returns></returns>
        private ResponseWrapper<IndexFieldDto> BuildResponse(DbEntities.IndexField indexField)
        {
            return new ResponseWrapper<IndexFieldDto>(MapToDto(indexField));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="indexFields"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<IndexFieldDto>> BuildResponse(
            IEnumerable<DbEntities.IndexField> indexFields,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<IndexFieldDto>>(
                    MapToDto(indexFields),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        [HttpGet("{indexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.IndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIndexFieldIdAsync(int indexFieldId)
        {
            DbEntities.IndexField indexField = await (Repo.GetRichEntityByIndexFieldIdAsync(indexFieldId));
            if (indexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(indexField)); // 200
            }
        }

        /// <summary>
        /// Gets all IndexField items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.IndexField>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.IndexField> indexFields = await (Repo.FindAsync(
                    indexField => true,
                    indexField => indexField.IndexFieldId,
                    filter.PageNumber,
                    filter.PageSize));
            if (indexFields == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(indexFields, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new IndexField
        /// </summary>
        /// <param name="indexFieldDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.IndexField>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateIndexFieldAsync(IndexFieldDto indexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.IndexField indexField = MapFromDto(indexFieldDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(indexField);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + indexField.IndexFieldId.ToString()),
                    BuildResponse(indexField)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <param name="indexFieldDto"></param>
        /// <returns></returns>
        [HttpPut("{indexFieldId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.IndexField>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateIndexFieldAsync(
            int indexFieldId,
            IndexFieldDto indexFieldDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.IndexField indexField = await (Repo.GetByIndexFieldIdAsync(indexFieldId));
                if (indexField == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    indexField = MapFromDto(indexFieldDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(indexField);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(indexField)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        [HttpDelete("{indexFieldId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteIndexFieldAsync(int indexFieldId)
        {
            DbEntities.IndexField indexField = await (Repo.GetByIndexFieldIdAsync(indexFieldId));
            if (indexField == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(indexField);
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
