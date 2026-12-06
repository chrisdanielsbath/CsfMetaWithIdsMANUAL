/****************************
 * SubTypesController.Auto.cs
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
    /// WebApi Controller class for the <see cref="SubType" /> entity
    /// </summary>
    [Route("api/SubTypes")]
    [ApiController]
    public partial class SubTypesController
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
        /// creates a new instance of the SubTypesController class
        /// </summary>
        /// <param name="dbContext">the database context from which entities will be retrieved</param>
        public SubTypesController(CsfMetaWithIdsDbContext dbContext)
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
        private ISubTypeRepository Repo
        {
            get
            {
                return UnitOfWork.SubTypes;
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
                            cfg.CreateMap<DbEntities.SubType, SubTypeDto>();
                            cfg.CreateMap<DbEntities.SubTypeFieldFamily, SubTypeFieldFamilyLiteDto>();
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
                            cfg.CreateMap<SubTypeDto, DbEntities.SubType>();
                            cfg.CreateMap<SubTypeFieldFamilyLiteDto, DbEntities.SubTypeFieldFamily>();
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
        /// <param name="subType"></param>
        /// <returns></returns>
        private SubTypeDto MapToDto(DbEntities.SubType subType)
        {
            return ToDtoMapper.Map<SubTypeDto>(subType);
        }

        /// <summary>
        /// Maps from Entities to Dtos
        /// </summary>
        /// <param name="subTypes"></param>
        /// <returns></returns>
        private IEnumerable<SubTypeDto> MapToDto(IEnumerable<DbEntities.SubType> subTypes)
        {
            return ToDtoMapper.Map<IEnumerable<SubTypeDto>>(subTypes);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="subTypeDto"></param>
        /// <returns></returns>
        private DbEntities.SubType MapFromDto(SubTypeDto subTypeDto)
        {
            return FromDtoMapper.Map<DbEntities.SubType>(subTypeDto);
        }

        /// <summary>
        /// Maps from Dtos to Entities
        /// </summary>
        /// <param name="subTypeDtos"></param>
        /// <returns></returns>
        private IEnumerable<DbEntities.SubType> MapFromDto(IEnumerable<SubTypeDto> subTypeDtos)
        {
            return FromDtoMapper.Map<IEnumerable<DbEntities.SubType>>(subTypeDtos);
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        private ResponseWrapper<SubTypeDto> BuildResponse(DbEntities.SubType subType)
        {
            return new ResponseWrapper<SubTypeDto>(MapToDto(subType));
        }

        /// <summary>
        /// Builds the response
        /// </summary>
        /// <param name="subTypes"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private ResponseWrapper<IEnumerable<SubTypeDto>> BuildResponse(
            IEnumerable<DbEntities.SubType> subTypes,
            int pageNumber,
            int pageSize)
        {
            return new PagedResponseWrapper<IEnumerable<SubTypeDto>>(
                    MapToDto(subTypes),
                    pageNumber,
                    pageSize);
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        [HttpGet("{subTypeId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubType>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBySubTypeIdAsync(int subTypeId)
        {
            DbEntities.SubType subType = await (Repo.GetRichEntityBySubTypeIdAsync(subTypeId));
            if (subType == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(subType)); // 200
            }
        }

        /// <summary>
        /// Gets all SubType items
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseWrapper<IEnumerable<DbEntities.SubType>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter)
        {
            IEnumerable<DbEntities.SubType> subTypes = await (Repo.FindAsync(
                    subType => true,
                    subType => subType.SubTypeId,
                    filter.PageNumber,
                    filter.PageSize));
            if (subTypes == null)
            {
                return NotFound(); // 404
            }
            else
            {
                return Ok(BuildResponse(subTypes, filter.PageNumber, filter.PageSize)); // 200
            }
        }

        #endregion

        #region Methods that add objects

        /// <summary>
        /// Adds a new SubType
        /// </summary>
        /// <param name="subTypeDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubType>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSubTypeAsync(SubTypeDto subTypeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.SubType subType = MapFromDto(subTypeDto);
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Add(subType);
                    await UnitOfWork.CompleteAsync();
                }
                catch
                {
                    await UnitOfWork.RollbackAsync();
                    throw;
                }
                return Created(
                    new Uri(Request.Host + Request.Path + "/" + subType.SubTypeId.ToString()),
                    BuildResponse(subType)); // 201
            }
        }

        #endregion

        #region Methods that update objects

        /// <summary>
        /// Updates the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="subTypeDto"></param>
        /// <returns></returns>
        [HttpPut("{subTypeId}")]
        [ProducesResponseType(typeof(ResponseWrapper<DbEntities.SubType>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSubTypeAsync(
            int subTypeId,
            SubTypeDto subTypeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(); // 400
            }
            else
            {
                DbEntities.SubType subType = await (Repo.GetBySubTypeIdAsync(subTypeId));
                if (subType == null)
                {
                    return NotFound(); // 404
                }
                else
                {
                    subType = MapFromDto(subTypeDto);
                    await UnitOfWork.BeginTransactionAsync();
                    try
                    {
                        await Repo.UpdateAsync(subType);
                        await UnitOfWork.CompleteAsync();
                    }
                    catch
                    {
                        await UnitOfWork.RollbackAsync();
                        throw;
                    }
                    return Ok(BuildResponse(subType)); // 200
                }
            }
        }

        #endregion

        #region Methods that remove objects

        /// <summary>
        /// Removes the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        [HttpDelete("{subTypeId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubTypeAsync(int subTypeId)
        {
            DbEntities.SubType subType = await (Repo.GetBySubTypeIdAsync(subTypeId));
            if (subType == null)
            {
                return NotFound(); // 404
            }
            else
            {
                await UnitOfWork.BeginTransactionAsync();
                try
                {
                    Repo.Remove(subType);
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
