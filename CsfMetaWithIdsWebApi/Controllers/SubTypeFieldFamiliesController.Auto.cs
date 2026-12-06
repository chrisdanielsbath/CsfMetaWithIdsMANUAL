/****************************
 * SubTypeFieldFamiliesController.Auto.cs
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
    /// WebApi Controller class for the <see cref="SubTypeFieldFamily" /> entity
    /// </summary>
    [Route("api/SubTypeFieldFamilies")]
    [ApiController]
    public partial class SubTypeFieldFamiliesController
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
        /// creates a new instance of the SubTypeFieldFamiliesController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public SubTypeFieldFamiliesController(CsfMetaWithIdsDbContext dbContext)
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
        private ISubTypeFieldFamilyRepository Repo
        {
            get
            {
                return UnitOfWork.SubTypeFieldFamilies;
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
                            cfg.CreateMap<DbEntities.SubTypeFieldFamily, SubTypeFieldFamilyDto>();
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
                            cfg.CreateMap<SubTypeFieldFamilyDto, DbEntities.SubTypeFieldFamily>();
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
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        private SubTypeFieldFamilyDto MapToDto(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return ToDtoMapper.Map<SubTypeFieldFamilyDto>(subTypeFieldFamily);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="subTypeFieldFamilies"></param>
        /// <returns></returns>
        private IEnumerable<SubTypeFieldFamilyDto> MapToDto(IEnumerable<DbEntities.SubTypeFieldFamily> subTypeFieldFamilies)
        {
            return ToDtoMapper.Map<IEnumerable<SubTypeFieldFamilyDto>>(subTypeFieldFamilies);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="subTypeFieldFamilyDto"></param>
        /// <returns></returns>
        private DbEntities.SubTypeFieldFamily MapFromDto(SubTypeFieldFamilyDto subTypeFieldFamilyDto)
        {
            return FromDtoMapper.Map<DbEntities.SubTypeFieldFamily>(subTypeFieldFamilyDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="subTypeFieldFamilyDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.SubTypeFieldFamily> MapFromDto(IEnumerable<SubTypeFieldFamilyDto> subTypeFieldFamilyDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.SubTypeFieldFamily>>(subTypeFieldFamilyDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        private ResponseWrapper<SubTypeFieldFamilyDto> BuildResponse(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return new ResponseWrapper<SubTypeFieldFamilyDto>(MapToDto(subTypeFieldFamily));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="subTypeFieldFamilies"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<SubTypeFieldFamilyDto>> BuildResponse(
            IEnumerable<DbEntities.SubTypeFieldFamily> subTypeFieldFamilies,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<SubTypeFieldFamilyDto>>(
                    MapToDto(subTypeFieldFamilies),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        [HttpGet("{subTypeFieldFamilyId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubTypeFieldFamily>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBySubTypeFieldFamilyIdAsync(int subTypeFieldFamilyId)
        {
            DbEntities.SubTypeFieldFamily subTypeFieldFamily = await (Repo.GetRichEntityBySubTypeFieldFamilyIdAsync(subTypeFieldFamilyId));
            if (subTypeFieldFamily == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(subTypeFieldFamily)); // 200
            }
        }

        /// <summary>
        /// Gets all SubTypeFieldFamily items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.SubTypeFieldFamily>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.SubTypeFieldFamily> subTypeFieldFamilies = await (Repo.FindAsync(
                    subTypeFieldFamily => true,
                    subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId,
                    filter.PageNumber,
                    filter.PageSize));
            if (subTypeFieldFamilies == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(subTypeFieldFamilies, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new SubTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamilyDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubTypeFieldFamily>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSubTypeFieldFamilyAsync(SubTypeFieldFamilyDto subTypeFieldFamilyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.SubTypeFieldFamily subTypeFieldFamily = MapFromDto(subTypeFieldFamilyDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(subTypeFieldFamily);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + subTypeFieldFamily.SubTypeFieldFamilyId.ToString()),
                    BuildResponse(subTypeFieldFamily)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <param name="subTypeFieldFamilyDto"></param>
        /// <returns></returns>
        [HttpPut("{subTypeFieldFamilyId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubTypeFieldFamily>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSubTypeFieldFamilyAsync(
            int subTypeFieldFamilyId,
            SubTypeFieldFamilyDto subTypeFieldFamilyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.SubTypeFieldFamily subTypeFieldFamily = await (Repo.GetBySubTypeFieldFamilyIdAsync(subTypeFieldFamilyId));
                if (subTypeFieldFamily == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    subTypeFieldFamily = MapFromDto(subTypeFieldFamilyDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(subTypeFieldFamily);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(subTypeFieldFamily)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        [HttpDelete("{subTypeFieldFamilyId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubTypeFieldFamilyAsync(int subTypeFieldFamilyId)
        {
            DbEntities.SubTypeFieldFamily subTypeFieldFamily = await (Repo.GetBySubTypeFieldFamilyIdAsync(subTypeFieldFamilyId));
            if (subTypeFieldFamily == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(subTypeFieldFamily);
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
