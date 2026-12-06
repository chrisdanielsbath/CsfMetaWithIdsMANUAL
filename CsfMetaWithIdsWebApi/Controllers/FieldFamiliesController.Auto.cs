/****************************
 * FieldFamiliesController.Auto.cs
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
    /// WebApi Controller class for the <see cref="FieldFamily" /> entity
    /// </summary>
    [Route("api/FieldFamilies")]
    [ApiController]
    public partial class FieldFamiliesController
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
        /// creates a new instance of the FieldFamiliesController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public FieldFamiliesController(CsfMetaWithIdsDbContext dbContext)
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
        private IFieldFamilyRepository Repo
        {
            get
            {
                return UnitOfWork.FieldFamilies;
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
                            cfg.CreateMap<DbEntities.FieldFamily, FieldFamilyDto>();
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
                            cfg.CreateMap<FieldFamilyDto, DbEntities.FieldFamily>();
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
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        private FieldFamilyDto MapToDto(DbEntities.FieldFamily fieldFamily)
        {
            return ToDtoMapper.Map<FieldFamilyDto>(fieldFamily);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="fieldFamilies"></param>
        /// <returns></returns>
        private IEnumerable<FieldFamilyDto> MapToDto(IEnumerable<DbEntities.FieldFamily> fieldFamilies)
        {
            return ToDtoMapper.Map<IEnumerable<FieldFamilyDto>>(fieldFamilies);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="fieldFamilyDto"></param>
        /// <returns></returns>
        private DbEntities.FieldFamily MapFromDto(FieldFamilyDto fieldFamilyDto)
        {
            return FromDtoMapper.Map<DbEntities.FieldFamily>(fieldFamilyDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="fieldFamilyDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.FieldFamily> MapFromDto(IEnumerable<FieldFamilyDto> fieldFamilyDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.FieldFamily>>(fieldFamilyDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        private ResponseWrapper<FieldFamilyDto> BuildResponse(DbEntities.FieldFamily fieldFamily)
        {
            return new ResponseWrapper<FieldFamilyDto>(MapToDto(fieldFamily));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="fieldFamilies"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<FieldFamilyDto>> BuildResponse(
            IEnumerable<DbEntities.FieldFamily> fieldFamilies,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<FieldFamilyDto>>(
                    MapToDto(fieldFamilies),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        [HttpGet("{fieldFamilyId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.FieldFamily>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByFieldFamilyIdAsync(int fieldFamilyId)
        {
            DbEntities.FieldFamily fieldFamily = await (Repo.GetRichEntityByFieldFamilyIdAsync(fieldFamilyId));
            if (fieldFamily == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(fieldFamily)); // 200
            }
        }

        /// <summary>
        /// Gets all FieldFamily items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.FieldFamily>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.FieldFamily> fieldFamilies = await (Repo.FindAsync(
                    fieldFamily => true,
                    fieldFamily => fieldFamily.FieldFamilyId,
                    filter.PageNumber,
                    filter.PageSize));
            if (fieldFamilies == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(fieldFamilies, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new FieldFamily
        /// </summary>
        /// <param name="fieldFamilyDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.FieldFamily>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateFieldFamilyAsync(FieldFamilyDto fieldFamilyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.FieldFamily fieldFamily = MapFromDto(fieldFamilyDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(fieldFamily);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + fieldFamily.FieldFamilyId.ToString()),
                    BuildResponse(fieldFamily)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <param name="fieldFamilyDto"></param>
        /// <returns></returns>
        [HttpPut("{fieldFamilyId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.FieldFamily>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateFieldFamilyAsync(
            int fieldFamilyId,
            FieldFamilyDto fieldFamilyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.FieldFamily fieldFamily = await (Repo.GetByFieldFamilyIdAsync(fieldFamilyId));
                if (fieldFamily == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    fieldFamily = MapFromDto(fieldFamilyDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(fieldFamily);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(fieldFamily)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        [HttpDelete("{fieldFamilyId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFieldFamilyAsync(int fieldFamilyId)
        {
            DbEntities.FieldFamily fieldFamily = await (Repo.GetByFieldFamilyIdAsync(fieldFamilyId));
            if (fieldFamily == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(fieldFamily);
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
