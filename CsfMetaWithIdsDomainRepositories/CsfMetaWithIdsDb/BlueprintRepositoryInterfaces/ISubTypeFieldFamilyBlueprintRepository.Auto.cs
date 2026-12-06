/****************************
 * ISubTypeFieldFamilyBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.SubTypeFieldFamily" /> entity
    /// </summary>
    public partial interface ISubTypeFieldFamilyBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.SubTypeFieldFamily>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        BlueprintModels.SubTypeFieldFamily GetBySubTypeFieldFamilyId(int subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubTypeFieldFamily> GetBySubTypeFieldFamilyIdAsync(int subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        BlueprintModels.SubTypeFieldFamily GetByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubTypeFieldFamily> GetByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        BlueprintModels.SubTypeFieldFamily GetBySubTypeIdFieldFamilyId(
            int subTypeId,
            int fieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubTypeFieldFamily> GetBySubTypeIdFieldFamilyIdAsync(
            int subTypeId,
            int fieldFamilyId);

        #endregion
    }
}
