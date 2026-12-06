/****************************
 * IndexBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.Index" /> entity
    /// </summary>
    public partial class IndexBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.Index, DbEntities.Index, ICsfMetaWithIdsDbUnitOfWork>,
        IIndexBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public IndexBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.Index> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Index index)
        {
            return new object[] { index.IndexId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Index ToDbEntity(BlueprintModels.Index blueprintObj)
        {
            return (DbEntities.Index)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Index),
                typeof(DbEntities.Index));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Index> ToDbEntities(IEnumerable<BlueprintModels.Index> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Index>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Index>),
                typeof(IEnumerable<DbEntities.Index>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override BlueprintModels.Index ToBlueprintObject(DbEntities.Index index)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Index result = (BlueprintModels.Index)BlueprintUnitOfWork.FromEntityMapper.Map(
                index,
                typeof(DbEntities.Index),
                typeof(BlueprintModels.Index));

            // sort nested objects
            BlueprintUnitOfWork.Indexes.SortNestedObjects(new List<BlueprintModels.Index> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Index> ToBlueprintObjects(IEnumerable<DbEntities.Index> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Index> result = (IEnumerable<BlueprintModels.Index>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Index>),
                typeof(IEnumerable<BlueprintModels.Index>));

            // sort nested objects
            BlueprintUnitOfWork.Indexes.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Index, BlueprintModels.Index>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Index> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Index, BlueprintModels.Index>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Index>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Index, BlueprintModels.Index>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Index> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Index, BlueprintModels.Index>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Index> result = (IEnumerable<BlueprintModels.Index>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Index, BlueprintModels.Index>>),
                typeof(IEnumerable<BlueprintModels.Index>));

            // sort nested objects
            BlueprintUnitOfWork.Indexes.SortNestedObjects(result);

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
        public override BlueprintModels.Index GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            return GetByModelNameEntityNameIndexName(
                modelName,
                entityName,
                indexName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Index> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            string indexName = (string)keyValues[2];
            return await GetByModelNameEntityNameIndexNameAsync(
                modelName,
                entityName,
                indexName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Index> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Index index in items)
            {
                foreach (BlueprintModels.IndexField indexField in index.IndexFields)
                {
                    indexField.ModelName = index.ModelName;
                    indexField.EntityName = index.EntityName;
                    indexField.IndexName = index.IndexName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.IndexFields.CopyLogicalBusinessKeysToNestedObjects(index.IndexFields, true);
                }
                foreach (BlueprintModels.LogicalIndexField logicalIndexField in index.LogicalIndexFields)
                {
                    logicalIndexField.ModelName = index.ModelName;
                    logicalIndexField.EntityName = index.EntityName;
                    logicalIndexField.IndexName = index.IndexName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalIndexFields.CopyLogicalBusinessKeysToNestedObjects(index.LogicalIndexFields, true);
                }
                foreach (BlueprintModels.LogicalBusinessIndexField logicalBusinessField in index.LogicalBusinessFields)
                {
                    logicalBusinessField.ModelName = index.ModelName;
                    logicalBusinessField.EntityName = index.EntityName;
                    logicalBusinessField.IndexName = index.IndexName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessIndexFields.CopyLogicalBusinessKeysToNestedObjects(index.LogicalBusinessFields, true);
                }
                foreach (BlueprintModels.BusinessIndexField businessField in index.BusinessFields)
                {
                    businessField.ModelName = index.ModelName;
                    businessField.EntityName = index.EntityName;
                    businessField.IndexName = index.IndexName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessIndexFields.CopyLogicalBusinessKeysToNestedObjects(index.BusinessFields, true);
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a index to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Index, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.IndexName != null ? e.IndexName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Index, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.IndexId == default || e.IndexId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Index fromBlueprintObj,
            IEnumerable<BlueprintModels.Index> toObjects)
        {
            foreach (BlueprintModels.Index obj in toObjects)
            {
                // populate the primary key within the object
                obj.IndexId = fromBlueprintObj.IndexId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Index> items)
        {
            foreach (BlueprintModels.Index item in items)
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
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Index> items)
        {
            foreach (BlueprintModels.Index item in items)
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
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Index> items)
        {
            foreach (BlueprintModels.Index item in items)
            {
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexName(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Index> items)
        {
            foreach (BlueprintModels.Index item in items)
            {
                if (item.IndexId == default || item.IndexId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != ""
                        && item.EntityName != default && item.EntityName != ""
                        && item.IndexName != default && item.IndexName != "")
                    {
                        item.IndexId = await DbUnitOfWork.Indexes.GetIndexIdByModelNameEntityNameIndexNameAsync(
                            item.ModelName,
                            item.EntityName,
                            item.IndexName);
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
            IEnumerable<BlueprintModels.Index> items,
            bool recurse = true)
        {
            int i;
            foreach (BlueprintModels.Index index in items)
            {
                i = 1;
                foreach (BlueprintModels.IndexField indexField in index.IndexFields)
                {
                    indexField.SeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.IndexFields.RenumberNestedObjects(index.IndexFields, true);
                }
                i = 1;
                foreach (BlueprintModels.LogicalIndexField logicalIndexField in index.LogicalIndexFields)
                {
                    logicalIndexField.SeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalIndexFields.RenumberNestedObjects(index.LogicalIndexFields, true);
                }
                i = 1;
                foreach (BlueprintModels.LogicalBusinessIndexField logicalBusinessField in index.LogicalBusinessFields)
                {
                    logicalBusinessField.SeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessIndexFields.RenumberNestedObjects(index.LogicalBusinessFields, true);
                }
                i = 1;
                foreach (BlueprintModels.BusinessIndexField businessField in index.BusinessFields)
                {
                    businessField.SeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessIndexFields.RenumberNestedObjects(index.BusinessFields, true);
                }
            }
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.Index> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Index index in items
                .Where(item => item != null))
            {
                index.IndexFields.Sort(new IndexFieldComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.IndexFields.SortNestedObjects(index.IndexFields, true);
                }
                index.LogicalIndexFields.Sort(new LogicalIndexFieldComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalIndexFields.SortNestedObjects(index.LogicalIndexFields, true);
                }
                index.LogicalBusinessFields.Sort(new LogicalBusinessIndexFieldComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.LogicalBusinessIndexFields.SortNestedObjects(index.LogicalBusinessFields, true);
                }
                index.BusinessFields.Sort(new BusinessIndexFieldComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.BusinessIndexFields.SortNestedObjects(index.BusinessFields, true);
                }
            }
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public BlueprintModels.Index GetByIndexId(int indexId)
        {
            // get the rich entity
            DbEntities.Index index =
                DbUnitOfWork.Indexes.GetRichEntityByIndexId(
                    indexId);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Index> GetByIndexIdAsync(int indexId)
        {
            // get the rich entity
            DbEntities.Index index =
                await DbUnitOfWork.Indexes.GetRichEntityByIndexIdAsync(
                    indexId);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public BlueprintModels.Index GetByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName)
        {
            // get the rich entity
            DbEntities.Index index =
                DbUnitOfWork.Indexes.GetRichEntityByModelNameEntityNameIndexName(
                    modelName,
                    entityName,
                    indexName);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Index> GetByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName)
        {
            // get the rich entity
            DbEntities.Index index =
                await DbUnitOfWork.Indexes.GetRichEntityByModelNameEntityNameIndexNameAsync(
                    modelName,
                    entityName,
                    indexName);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public BlueprintModels.Index GetByEntityIdIndexName(
            int entityId,
            string indexName)
        {
            // get the rich entity
            DbEntities.Index index =
                DbUnitOfWork.Indexes.GetRichEntityByEntityIdIndexName(
                    entityId,
                    indexName);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Index> GetByEntityIdIndexNameAsync(
            int entityId,
            string indexName)
        {
            // get the rich entity
            DbEntities.Index index =
                await DbUnitOfWork.Indexes.GetRichEntityByEntityIdIndexNameAsync(
                    entityId,
                    indexName);

            // transform the rich entity and return the result
            return ToBlueprintObject(index);
        }

        #endregion
    }
}
