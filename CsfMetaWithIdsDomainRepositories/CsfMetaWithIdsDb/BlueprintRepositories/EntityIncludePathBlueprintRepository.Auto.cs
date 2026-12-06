/****************************
 * EntityIncludePathBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.EntityIncludePath" /> entity
    /// </summary>
    public partial class EntityIncludePathBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.EntityIncludePath, DbEntities.EntityIncludePath, ICsfMetaWithIdsDbUnitOfWork>,
        IEntityIncludePathBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public EntityIncludePathBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.EntityIncludePath> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified entityIncludePath
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.EntityIncludePath entityIncludePath)
        {
            return new object[] { entityIncludePath.EntityIncludePathId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.EntityIncludePath ToDbEntity(BlueprintModels.EntityIncludePath blueprintObj)
        {
            return (DbEntities.EntityIncludePath)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.EntityIncludePath),
                typeof(DbEntities.EntityIncludePath));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.EntityIncludePath> ToDbEntities(IEnumerable<BlueprintModels.EntityIncludePath> blueprintObjects)
        {
            return (IEnumerable<DbEntities.EntityIncludePath>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.EntityIncludePath>),
                typeof(IEnumerable<DbEntities.EntityIncludePath>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override BlueprintModels.EntityIncludePath ToBlueprintObject(DbEntities.EntityIncludePath entityIncludePath)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.EntityIncludePath result = (BlueprintModels.EntityIncludePath)BlueprintUnitOfWork.FromEntityMapper.Map(
                entityIncludePath,
                typeof(DbEntities.EntityIncludePath),
                typeof(BlueprintModels.EntityIncludePath));

            // sort nested objects
            BlueprintUnitOfWork.EntityIncludePaths.SortNestedObjects(new List<BlueprintModels.EntityIncludePath> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.EntityIncludePath> ToBlueprintObjects(IEnumerable<DbEntities.EntityIncludePath> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.EntityIncludePath> result = (IEnumerable<BlueprintModels.EntityIncludePath>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.EntityIncludePath>),
                typeof(IEnumerable<BlueprintModels.EntityIncludePath>));

            // sort nested objects
            BlueprintUnitOfWork.EntityIncludePaths.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.EntityIncludePath> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.EntityIncludePath>),
                typeof(IEnumerable<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.EntityIncludePath> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.EntityIncludePath> result = (IEnumerable<BlueprintModels.EntityIncludePath>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.EntityIncludePath, BlueprintModels.EntityIncludePath>>),
                typeof(IEnumerable<BlueprintModels.EntityIncludePath>));

            // sort nested objects
            BlueprintUnitOfWork.EntityIncludePaths.SortNestedObjects(result);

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
        public override BlueprintModels.EntityIncludePath GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string includePath = (string)keyValues[2];
            return GetByModelNameEntityNameIncludePath(
                modelName,
                entityName,
                includePath
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.EntityIncludePath> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string includePath = (string)keyValues[2];
            return await GetByModelNameEntityNameIncludePathAsync(
                modelName,
                entityName,
                includePath
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.EntityIncludePath> items,
            bool recurse = true)
        {
            // nothing to copy
        }

        /// <summary>
        /// Gets a function that maps a entityIncludePath to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.EntityIncludePath, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.IncludePath != null ? e.IncludePath.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.EntityIncludePath, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.EntityIncludePathId == default || e.EntityIncludePathId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.EntityIncludePath fromBlueprintObj,
            IEnumerable<BlueprintModels.EntityIncludePath> toObjects)
        {
            foreach (BlueprintModels.EntityIncludePath obj in toObjects)
            {
                // populate the primary key within the object
                obj.EntityIncludePathId = fromBlueprintObj.EntityIncludePathId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.EntityIncludePath> items)
        {
            foreach (BlueprintModels.EntityIncludePath item in items)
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.EntityIncludePath> items)
        {
            foreach (BlueprintModels.EntityIncludePath item in items)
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.EntityIncludePath> items)
        {
            foreach (BlueprintModels.EntityIncludePath item in items)
            {
                if (item.EntityIncludePathId == default || item.EntityIncludePathId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IncludePath != default && item.IncludePath != "")
                    {
                        item.EntityIncludePathId = DbUnitOfWork.EntityIncludePaths.GetEntityIncludePathIdByModelNameEntityNameIncludePath(
                            item.ModelName,
                            item.EntityName,
                            item.IncludePath);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.EntityIncludePath> items)
        {
            foreach (BlueprintModels.EntityIncludePath item in items)
            {
                if (item.EntityIncludePathId == default || item.EntityIncludePathId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IncludePath != default && item.IncludePath != "")
                    {
                        item.EntityIncludePathId = await DbUnitOfWork.EntityIncludePaths.GetEntityIncludePathIdByModelNameEntityNameIncludePathAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IncludePath);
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
            IEnumerable<BlueprintModels.EntityIncludePath> items,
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
            IEnumerable<BlueprintModels.EntityIncludePath> items,
            bool recurse = true)
        {
            // nothing to sort
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public BlueprintModels.EntityIncludePath GetByEntityIncludePathId(int entityIncludePathId)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                DbUnitOfWork.EntityIncludePaths.GetRichEntityByEntityIncludePathId(
                    entityIncludePathId);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.EntityIncludePath> GetByEntityIncludePathIdAsync(int entityIncludePathId)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                await DbUnitOfWork.EntityIncludePaths.GetRichEntityByEntityIncludePathIdAsync(
                    entityIncludePathId);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public BlueprintModels.EntityIncludePath GetByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                DbUnitOfWork.EntityIncludePaths.GetRichEntityByModelNameEntityNameIncludePath(
                    modelName,
                    entityName,
                    includePath);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.EntityIncludePath> GetByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                await DbUnitOfWork.EntityIncludePaths.GetRichEntityByModelNameEntityNameIncludePathAsync(
                    modelName,
                    entityName,
                    includePath);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public BlueprintModels.EntityIncludePath GetByEntityIdIncludePath(
            int entityId,
            string includePath)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                DbUnitOfWork.EntityIncludePaths.GetRichEntityByEntityIdIncludePath(
                    entityId,
                    includePath);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.EntityIncludePath> GetByEntityIdIncludePathAsync(
            int entityId,
            string includePath)
        {
            // get the rich entity
            DbEntities.EntityIncludePath entityIncludePath =
                await DbUnitOfWork.EntityIncludePaths.GetRichEntityByEntityIdIncludePathAsync(
                    entityId,
                    includePath);

            // transform the rich entity and return the result
            return ToBlueprintObject(entityIncludePath);
        }

        #endregion
    }
}
