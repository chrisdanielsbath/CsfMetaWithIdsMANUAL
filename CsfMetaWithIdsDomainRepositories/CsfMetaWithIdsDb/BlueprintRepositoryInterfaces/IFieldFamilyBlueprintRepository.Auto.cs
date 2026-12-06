/****************************
 * IFieldFamilyBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.FieldFamily" /> entity
    /// </summary>
    public partial interface IFieldFamilyBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.FieldFamily>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        BlueprintModels.FieldFamily GetByFieldFamilyId(int fieldFamilyId);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<BlueprintModels.FieldFamily> GetByFieldFamilyIdAsync(int fieldFamilyId);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        BlueprintModels.FieldFamily GetByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<BlueprintModels.FieldFamily> GetByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        BlueprintModels.FieldFamily GetByEntityIdFieldFamilyName(
            int entityId,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<BlueprintModels.FieldFamily> GetByEntityIdFieldFamilyNameAsync(
            int entityId,
            string fieldFamilyName);

        #endregion
    }
}
