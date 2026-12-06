/****************************
 * IEnumerationRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Enumeration" /> entity
    /// </summary>
    public partial interface IEnumerationRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Enumeration>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the EnumerationId of the unique Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        int GetEnumerationIdByModelNameEnumerationName(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the EnumerationId of the unique Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<int> GetEnumerationIdByModelNameEnumerationNameAsync(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the EnumerationId of the unique Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        int GetEnumerationIdByModelIdEnumerationName(
            int modelId,
            string enumerationName);

        /// <summary>
        /// Gets the EnumerationId of the unique Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<int> GetEnumerationIdByModelIdEnumerationNameAsync(
            int modelId,
            string enumerationName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified EnumerationId
        /// </summary>
        /// <param name="enumerationId"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetByEnumerationId(int? enumerationId);

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified EnumerationId
        /// </summary>
        /// <param name="enumerationId"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetByEnumerationIdAsync(int? enumerationId);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified EnumerationId
        /// </summary>
        /// <param name="enumerationId"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetRichEntityByEnumerationId(int? enumerationId);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified EnumerationId
        /// </summary>
        /// <param name="enumerationId"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetRichEntityByEnumerationIdAsync(int? enumerationId);

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetByModelNameEnumerationName(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetByModelNameEnumerationNameAsync(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetRichEntityByModelNameEnumerationName(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified ModelName, EnumerationName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetRichEntityByModelNameEnumerationNameAsync(
            string modelName,
            string enumerationName);

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetByModelIdEnumerationName(
            int? modelId,
            string enumerationName);

        /// <summary>
        /// Gets the unique Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetByModelIdEnumerationNameAsync(
            int? modelId,
            string enumerationName);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        DbEntities.Enumeration GetRichEntityByModelIdEnumerationName(
            int? modelId,
            string enumerationName);

        /// <summary>
        /// Gets the unique Rich Enumeration that is identified by the specified ModelId, EnumerationName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        Task<DbEntities.Enumeration> GetRichEntityByModelIdEnumerationNameAsync(
            int? modelId,
            string enumerationName);

        #endregion
    }
}
