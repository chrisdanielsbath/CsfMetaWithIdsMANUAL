/****************************
 * SubTypeFieldFamilyBlueprintRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Blueprint.Comparers;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories
{
    /// <summary>
    /// Repository class for the <see cref="BlueprintModels.SubTypeFieldFamily" /> entity
    /// </summary>
    public partial class SubTypeFieldFamilyBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.SubTypeFieldFamily, DbEntities.SubTypeFieldFamily, ICsfMetaWithIdsDbUnitOfWork>,
        ISubTypeFieldFamilyBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public SubTypeFieldFamilyBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.SubTypeFieldFamily> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified subTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.SubTypeFieldFamily subTypeFieldFamily)
        {
            return new object[] { subTypeFieldFamily.SubTypeFieldFamilyId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.SubTypeFieldFamily ToDbEntity(BlueprintModels.SubTypeFieldFamily blueprintObj)
        {
            return (DbEntities.SubTypeFieldFamily)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.SubTypeFieldFamily),
                typeof(DbEntities.SubTypeFieldFamily));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.SubTypeFieldFamily> ToDbEntities(IEnumerable<BlueprintModels.SubTypeFieldFamily> blueprintObjects)
        {
            return (IEnumerable<DbEntities.SubTypeFieldFamily>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.SubTypeFieldFamily>),
                typeof(IEnumerable<DbEntities.SubTypeFieldFamily>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override BlueprintModels.SubTypeFieldFamily ToBlueprintObject(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.SubTypeFieldFamily result = (BlueprintModels.SubTypeFieldFamily)BlueprintUnitOfWork.FromEntityMapper.Map(
                subTypeFieldFamily,
                typeof(DbEntities.SubTypeFieldFamily),
                typeof(BlueprintModels.SubTypeFieldFamily));

            // sort nested objects
            BlueprintUnitOfWork.SubTypeFieldFamilies.SortNestedObjects(new List<BlueprintModels.SubTypeFieldFamily> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.SubTypeFieldFamily> ToBlueprintObjects(IEnumerable<DbEntities.SubTypeFieldFamily> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.SubTypeFieldFamily> result = (IEnumerable<BlueprintModels.SubTypeFieldFamily>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.SubTypeFieldFamily>),
                typeof(IEnumerable<BlueprintModels.SubTypeFieldFamily>));

            // sort nested objects
            BlueprintUnitOfWork.SubTypeFieldFamilies.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.SubTypeFieldFamily> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.SubTypeFieldFamily>),
                typeof(IEnumerable<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.SubTypeFieldFamily> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.SubTypeFieldFamily> result = (IEnumerable<BlueprintModels.SubTypeFieldFamily>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.SubTypeFieldFamily, BlueprintModels.SubTypeFieldFamily>>),
                typeof(IEnumerable<BlueprintModels.SubTypeFieldFamily>));

            // sort nested objects
            BlueprintUnitOfWork.SubTypeFieldFamilies.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        #endregion

        #region Methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.SubTypeFieldFamily GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string subTypeName = (string)keyValues[2];
            string fieldFamilyName = (string)keyValues[3];
            return GetByModelNameEntityNameSubTypeNameFieldFamilyName(
                modelName,
                entityName,
                subTypeName,
                fieldFamilyName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.SubTypeFieldFamily> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string subTypeName = (string)keyValues[2];
            string fieldFamilyName = (string)keyValues[3];
            return await GetByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
                modelName,
                entityName,
                subTypeName,
                fieldFamilyName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.SubTypeFieldFamily> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a subTypeFieldFamily to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.SubTypeFieldFamily, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.SubTypeId.ToString() + "|"
                + e.FieldFamilyId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.SubTypeFieldFamily, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.SubTypeFieldFamilyId == default || e.SubTypeFieldFamilyId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.SubTypeFieldFamily fromBlueprintObj,
            IEnumerable<BlueprintModels.SubTypeFieldFamily> toObjects)
        {
            foreach (BlueprintModels.SubTypeFieldFamily obj in toObjects)
            {
                // populate the primary key within the object
                obj.SubTypeFieldFamilyId = fromBlueprintObj.SubTypeFieldFamilyId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.SubTypeFieldFamily> items)
        {
            foreach (BlueprintModels.SubTypeFieldFamily item in items)
            {
                // populate non-recursive foreign key fields
                if (item.SubTypeId == default || item.SubTypeId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.SubTypeName != default && item.SubTypeName != "")
                    {
                        item.SubTypeId = DbUnitOfWork.SubTypes.GetSubTypeIdByModelNameEntityNameSubTypeName(
                            item.ModelName,
                            item.EntityName,
                            item.SubTypeName);
                    }
                }
                if (item.FieldFamilyId == default || item.FieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.FieldFamilyId = DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
                            item.ModelName,
                            item.EntityName,
                            item.FieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.SubTypeFieldFamily> items)
        {
            foreach (BlueprintModels.SubTypeFieldFamily item in items)
            {
                // populate non-recursive foreign key fields
                if (item.SubTypeId == default || item.SubTypeId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.SubTypeName != default && item.SubTypeName != "")
                    {
                        item.SubTypeId = await DbUnitOfWork.SubTypes.GetSubTypeIdByModelNameEntityNameSubTypeNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.SubTypeName);
                    }
                }
                if (item.FieldFamilyId == default || item.FieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.FieldFamilyId = await DbUnitOfWork.FieldFamilies.GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.FieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.SubTypeFieldFamily> items)
        {
            foreach (BlueprintModels.SubTypeFieldFamily item in items)
            {
                if (item.SubTypeFieldFamilyId == default || item.SubTypeFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.SubTypeName != default && item.SubTypeName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.SubTypeFieldFamilyId = DbUnitOfWork.SubTypeFieldFamilies.GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyName(
                            item.ModelName,
                            item.EntityName,
                            item.SubTypeName,
                            item.FieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.SubTypeFieldFamily> items)
        {
            foreach (BlueprintModels.SubTypeFieldFamily item in items)
            {
                if (item.SubTypeFieldFamilyId == default || item.SubTypeFieldFamilyId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.SubTypeName != default && item.SubTypeName != ""
                        && item.FieldFamilyName != default && item.FieldFamilyName != "")
                    {
                        item.SubTypeFieldFamilyId = await DbUnitOfWork.SubTypeFieldFamilies.GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.SubTypeName,
                            item.FieldFamilyName);
                    }
                }
            }
        }

        /// <summary>
        /// Renumbers nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void RenumberNestedObjects(
            IEnumerable<BlueprintModels.SubTypeFieldFamily> items,
            bool recurse = true)
        {
            // nothing to renumber
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.SubTypeFieldFamily> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public BlueprintModels.SubTypeFieldFamily GetBySubTypeFieldFamilyId(int subTypeFieldFamilyId)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityBySubTypeFieldFamilyId(
                    subTypeFieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubTypeFieldFamily> GetBySubTypeFieldFamilyIdAsync(int subTypeFieldFamilyId)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                await DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityBySubTypeFieldFamilyIdAsync(
                    subTypeFieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public BlueprintModels.SubTypeFieldFamily GetByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyName(
                    modelName,
                    entityName,
                    subTypeName,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubTypeFieldFamily> GetByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                await DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
                    modelName,
                    entityName,
                    subTypeName,
                    fieldFamilyName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public BlueprintModels.SubTypeFieldFamily GetBySubTypeIdFieldFamilyId(
            int subTypeId,
            int fieldFamilyId)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityBySubTypeIdFieldFamilyId(
                    subTypeId,
                    fieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubTypeFieldFamily> GetBySubTypeIdFieldFamilyIdAsync(
            int subTypeId,
            int fieldFamilyId)
        {
            // get the rich entity
            DbEntities.SubTypeFieldFamily subTypeFieldFamily =
                await DbUnitOfWork.SubTypeFieldFamilies.GetRichEntityBySubTypeIdFieldFamilyIdAsync(
                    subTypeId,
                    fieldFamilyId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subTypeFieldFamily);
        }

        #endregion
    }
}
