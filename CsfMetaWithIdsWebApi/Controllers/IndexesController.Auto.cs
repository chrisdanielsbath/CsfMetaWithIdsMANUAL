/****************************
 * IndexesController.Auto.cs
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
    /// WebApi Controller class for the <see cref="Index" /> entity
    /// </summary>
    [Route("api/Indexes")]
    [ApiController]
    public partial class IndexesController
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
        /// creates a new instance of the IndexesController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public IndexesController(CsfMetaWithIdsDbContext dbContext)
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
        private IIndexRepository Repo
        {
            get
            {
                return UnitOfWork.Indexes;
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
                            cfg.CreateMap<DbEntities.Index, IndexDto>();
                            cfg.CreateMap<DbEntities.IndexField, IndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalIndexField, LogicalIndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.LogicalBusinessIndexField, LogicalBusinessIndexFieldLiteDto>();
                            cfg.CreateMap<DbEntities.BusinessIndexField, BusinessIndexFieldLiteDto>();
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
                            cfg.CreateMap<IndexDto, DbEntities.Index>();
                            cfg.CreateMap<IndexFieldLiteDto, DbEntities.IndexField>();
                            cfg.CreateMap<LogicalIndexFieldLiteDto, DbEntities.LogicalIndexField>();
                            cfg.CreateMap<LogicalBusinessIndexFieldLiteDto, DbEntities.LogicalBusinessIndexField>();
                            cfg.CreateMap<BusinessIndexFieldLiteDto, DbEntities.BusinessIndexField>();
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
        /// <param name="index"></param>
        /// <returns></returns>
        private IndexDto MapToDto(DbEntities.Index index)
        {
            return ToDtoMapper.Map<IndexDto>(index);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="indexes"></param>
        /// <returns></returns>
        private IEnumerable<IndexDto> MapToDto(IEnumerable<DbEntities.Index> indexes)
        {
            return ToDtoMapper.Map<IEnumerable<IndexDto>>(indexes);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="indexDto"></param>
        /// <returns></returns>
        private DbEntities.Index MapFromDto(IndexDto indexDto)
        {
            return FromDtoMapper.Map<DbEntities.Index>(indexDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="indexDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.Index> MapFromDto(IEnumerable<IndexDto> indexDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.Index>>(indexDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private ResponseWrapper<IndexDto> BuildResponse(DbEntities.Index index)
        {
            return new ResponseWrapper<IndexDto>(MapToDto(index));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="indexes"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<IndexDto>> BuildResponse(
            IEnumerable<DbEntities.Index> indexes,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<IndexDto>>(
                    MapToDto(indexes),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        [HttpGet("{indexId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Index>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIndexIdAsync(int indexId)
        {
            DbEntities.Index index = await (Repo.GetRichEntityByIndexIdAsync(indexId));
            if (index == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(index)); // 200
            }
        }

        /// <summary>
        /// Gets all Index items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.Index>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.Index> indexes = await (Repo.FindAsync(
                    index => true,
                    index => index.IndexId,
                    filter.PageNumber,
                    filter.PageSize));
            if (indexes == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(indexes, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new Index
        /// </summary>
        /// <param name="indexDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Index>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateIndexAsync(IndexDto indexDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Index index = MapFromDto(indexDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(index);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + index.IndexId.ToString()),
                    BuildResponse(index)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="indexDto"></param>
        /// <returns></returns>
        [HttpPut("{indexId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.Index>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateIndexAsync(
            int indexId,
            IndexDto indexDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.Index index = await (Repo.GetByIndexIdAsync(indexId));
                if (index == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    index = MapFromDto(indexDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(index);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(index)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        [HttpDelete("{indexId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteIndexAsync(int indexId)
        {
            DbEntities.Index index = await (Repo.GetByIndexIdAsync(indexId));
            if (index == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(index);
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
