/****************************
 * SubTypeBlueprintRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Blueprint.Comparers;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositories
{
    /// <summary>
    /// Repository class for the <see cref="BlueprintModels.SubType" /> entity
    /// </summary>
    public partial class SubTypeBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.SubType, DbEntities.SubType, ICsfMetaWithIdsDbUnitOfWork>,
        ISubTypeBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public SubTypeBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.SubType> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified subType
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.SubType subType)
        {
            return new object[] { subType.SubTypeId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.SubType ToDbEntity(BlueprintModels.SubType blueprintObj)
        {
            return (DbEntities.SubType)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.SubType),
                typeof(DbEntities.SubType));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.SubType> ToDbEntities(IEnumerable<BlueprintModels.SubType> blueprintObjects)
        {
            return (IEnumerable<DbEntities.SubType>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.SubType>),
                typeof(IEnumerable<DbEntities.SubType>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override BlueprintModels.SubType ToBlueprintObject(DbEntities.SubType subType)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.SubType result = (BlueprintModels.SubType)BlueprintUnitOfWork.FromEntityMapper.Map(
                subType,
                typeof(DbEntities.SubType),
                typeof(BlueprintModels.SubType));

            // sort nested objects
            BlueprintUnitOfWork.SubTypes.SortNestedObjects(new List<BlueprintModels.SubType> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.SubType> ToBlueprintObjects(IEnumerable<DbEntities.SubType> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.SubType> result = (IEnumerable<BlueprintModels.SubType>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.SubType>),
                typeof(IEnumerable<BlueprintModels.SubType>));

            // sort nested objects
            BlueprintUnitOfWork.SubTypes.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.SubType> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.SubType>),
                typeof(IEnumerable<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.SubType> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.SubType> result = (IEnumerable<BlueprintModels.SubType>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.SubType, BlueprintModels.SubType>>),
                typeof(IEnumerable<BlueprintModels.SubType>));

            // sort nested objects
            BlueprintUnitOfWork.SubTypes.SortNestedObjects(result);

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
        public override BlueprintModels.SubType GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string subTypeName = (string)keyValues[2];
            return GetByModelNameEntityNameSubTypeName(
                modelName,
                entityName,
                subTypeName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.SubType> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string subTypeName = (string)keyValues[2];
            return await GetByModelNameEntityNameSubTypeNameAsync(
                modelName,
                entityName,
                subTypeName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.SubType> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.SubType subType in items)
            {
                foreach (BlueprintModels.SubTypeFieldFamily subTypeFieldFamily in subType.SubTypeFieldFamilies)
                {
                    subTypeFieldFamily.ModelName = subType.ModelName;
                    subTypeFieldFamily.EntityName = subType.EntityName;
                    subTypeFieldFamily.SubTypeName = subType.SubTypeName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypeFieldFamilies.CopyLogicalBusinessKeysToNestedObjects(subType.SubTypeFieldFamilies, true);
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a subType to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.SubType, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.SubTypeName != null ? e.SubTypeName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.SubType, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.SubTypeId == default || e.SubTypeId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.SubType fromBlueprintObj,
            IEnumerable<BlueprintModels.SubType> toObjects)
        {
            foreach (BlueprintModels.SubType obj in toObjects)
            {
                // populate the primary key within the object
                obj.SubTypeId = fromBlueprintObj.SubTypeId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.SubType> items)
        {
            foreach (BlueprintModels.SubType item in items)
            {
                // populate non-recursive foreign key fields
                if (item.EntityId == default || item.EntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != "")
                    {
                        item.EntityId = DbUnitOfWork.Entities.GetEntityIdByModelNameEntityName(
                            item.ModelName,
                            item.EntityName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.SubType> items)
        {
            foreach (BlueprintModels.SubType item in items)
            {
                // populate non-recursive foreign key fields
                if (item.EntityId == default || item.EntityId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != "")
                    {
                        item.EntityId = await DbUnitOfWork.Entities.GetEntityIdByModelNameEntityNameAsync(
                            item.ModelName,
                            item.EntityName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.SubType> items)
        {
            foreach (BlueprintModels.SubType item in items)
            {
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
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.SubType> items)
        {
            foreach (BlueprintModels.SubType item in items)
            {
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
            }
        }

        /// <summary>
        /// Renumbers nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void RenumberNestedObjects(
            IEnumerable<BlueprintModels.SubType> items,
            bool recurse = true)
        {
            int i;
            foreach (BlueprintModels.SubType subType in items)
            {
                i = 1;
                foreach (BlueprintModels.SubTypeFieldFamily subTypeFieldFamily in subType.SubTypeFieldFamilies)
                {
                    subTypeFieldFamily.SubTypeFieldFamilySeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypeFieldFamilies.RenumberNestedObjects(subType.SubTypeFieldFamilies, true);
                }
            }
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.SubType> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.SubType subType in items
                .Where(item => item != null))
            {
                subType.SubTypeFieldFamilies.Sort(new SubTypeFieldFamilyComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypeFieldFamilies.SortNestedObjects(subType.SubTypeFieldFamilies, true);
                }
            }
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public BlueprintModels.SubType GetBySubTypeId(int subTypeId)
        {
            // get the rich entity
            DbEntities.SubType subType =
                DbUnitOfWork.SubTypes.GetRichEntityBySubTypeId(
                    subTypeId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubType> GetBySubTypeIdAsync(int subTypeId)
        {
            // get the rich entity
            DbEntities.SubType subType =
                await DbUnitOfWork.SubTypes.GetRichEntityBySubTypeIdAsync(
                    subTypeId);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public BlueprintModels.SubType GetByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName)
        {
            // get the rich entity
            DbEntities.SubType subType =
                DbUnitOfWork.SubTypes.GetRichEntityByModelNameEntityNameSubTypeName(
                    modelName,
                    entityName,
                    subTypeName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubType> GetByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName)
        {
            // get the rich entity
            DbEntities.SubType subType =
                await DbUnitOfWork.SubTypes.GetRichEntityByModelNameEntityNameSubTypeNameAsync(
                    modelName,
                    entityName,
                    subTypeName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public BlueprintModels.SubType GetByEntityIdSubTypeName(
            int entityId,
            string subTypeName)
        {
            // get the rich entity
            DbEntities.SubType subType =
                DbUnitOfWork.SubTypes.GetRichEntityByEntityIdSubTypeName(
                    entityId,
                    subTypeName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.SubType> GetByEntityIdSubTypeNameAsync(
            int entityId,
            string subTypeName)
        {
            // get the rich entity
            DbEntities.SubType subType =
                await DbUnitOfWork.SubTypes.GetRichEntityByEntityIdSubTypeNameAsync(
                    entityId,
                    subTypeName);

            // transform the rich entity and return the result
            return ToBlueprintObject(subType);
        }

        #endregion
    }
}
