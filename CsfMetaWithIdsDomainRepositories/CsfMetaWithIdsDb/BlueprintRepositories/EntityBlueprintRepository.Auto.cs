/****************************
 * EntityBlueprintRepository.Auto.cs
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
    /// Repository class for the <see cref="BlueprintModels.Entity" /> entity
    /// </summary>
    public partial class EntityBlueprintRepository
        : CsfMetaWithIdsDbBlueprintRepository<BlueprintModels.Entity, DbEntities.Entity, ICsfMetaWithIdsDbUnitOfWork>,
        IEntityBlueprintRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbUnitOfWork CsfMetaWithIdsDbUnitOfWork => DbUnitOfWork;

        #endregion

        #region Constructors
        public EntityBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<ICsfMetaWithIdsDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<DbEntities.Entity> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(BlueprintModels.Entity entity)
        {
            return new object[] { entity.EntityId };
        }

        /// <summary>
        /// Converts a blueprint object to a database entity
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DbEntities.Entity ToDbEntity(BlueprintModels.Entity blueprintObj)
        {
            return (DbEntities.Entity)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Entity),
                typeof(DbEntities.Entity));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of database entities
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DbEntities.Entity> ToDbEntities(IEnumerable<BlueprintModels.Entity> blueprintObjects)
        {
            return (IEnumerable<DbEntities.Entity>)BlueprintUnitOfWork.ToEntityMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Entity>),
                typeof(IEnumerable<DbEntities.Entity>));
        }

        /// <summary>
        /// Applies mappings and sorting to convert a database entity to a blueprint object
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override BlueprintModels.Entity ToBlueprintObject(DbEntities.Entity entity)
        {
            // map the supplied item to a blueprint object
            BlueprintModels.Entity result = (BlueprintModels.Entity)BlueprintUnitOfWork.FromEntityMapper.Map(
                entity,
                typeof(DbEntities.Entity),
                typeof(BlueprintModels.Entity));

            // sort nested objects
            BlueprintUnitOfWork.Entities.SortNestedObjects(new List<BlueprintModels.Entity> { result });

            // return the blueprint object
            return result;
        }

        /// <summary>
        /// Applies mappings and sorting to convert a set of database entities to a set of blueprint objects
        /// </summary>
        /// <param name="dbEntities"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Entity> ToBlueprintObjects(IEnumerable<DbEntities.Entity> dbEntities)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Entity> result = (IEnumerable<BlueprintModels.Entity>)BlueprintUnitOfWork.FromEntityMapper.Map(
                dbEntities,
                typeof(IEnumerable<DbEntities.Entity>),
                typeof(IEnumerable<BlueprintModels.Entity>));

            // sort nested objects
            BlueprintUnitOfWork.Entities.SortNestedObjects(result);

            // return the set of blueprint objects
            return result;
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of entity/blueprint pairs
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>> ToEntityBlueprintPairs(IEnumerable<BlueprintModels.Entity> blueprintObjects)
        {
            // map the supplied items to entity/blueprint pairs
            return(IEnumerable<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>>)BlueprintUnitOfWork.ToEntityBlueprintPairMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Entity>),
                typeof(IEnumerable<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>>));
        }

        /// <summary>
        /// Converts a set of entity/blueprint pairs to a set of blueprint objects
        /// </summary>
        /// <param name="entityBlueprintPairs"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Entity> ToBlueprintObjects(IEnumerable<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>> entityBlueprintPairs)
        {
            // map the supplied items to blueprint objects
            IEnumerable<BlueprintModels.Entity> result = (IEnumerable<BlueprintModels.Entity>)BlueprintUnitOfWork.FromEntityBlueprintPairMapper.Map(
                entityBlueprintPairs,
                typeof(IEnumerable<KeyValuePair<DbEntities.Entity, BlueprintModels.Entity>>),
                typeof(IEnumerable<BlueprintModels.Entity>));

            // sort nested objects
            BlueprintUnitOfWork.Entities.SortNestedObjects(result);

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
        public override BlueprintModels.Entity GetByBusinessKey(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            return GetByModelNameEntityName(
                modelName,
                entityName
            );
        }

        /// <summary>
        /// Gets the unique entity that has the specified business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Entity> GetByBusinessKeyAsync(params object[] keyValues)
        {
            string modelName = (string)keyValues[0];
            string entityName = (string)keyValues[1];
            return await GetByModelNameEntityNameAsync(
                modelName,
                entityName
            );
        }

        /// <summary>
        /// Copies logical business key values to nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void CopyLogicalBusinessKeysToNestedObjects(
            IEnumerable<BlueprintModels.Entity> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Entity entity in items)
            {
                foreach (BlueprintModels.EntityIncludePath include in entity.Includes)
                {
                    include.ModelName = entity.ModelName;
                    include.EntityName = entity.EntityName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.EntityIncludePaths.CopyLogicalBusinessKeysToNestedObjects(entity.Includes, true);
                }
                foreach (BlueprintModels.FieldFamily fieldFamily in entity.FieldFamilies)
                {
                    fieldFamily.ModelName = entity.ModelName;
                    fieldFamily.EntityName = entity.EntityName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.FieldFamilies.CopyLogicalBusinessKeysToNestedObjects(entity.FieldFamilies, true);
                }
                foreach (BlueprintModels.SubType subType in entity.SubTypes)
                {
                    subType.ModelName = entity.ModelName;
                    subType.EntityName = entity.EntityName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypes.CopyLogicalBusinessKeysToNestedObjects(entity.SubTypes, true);
                }
                foreach (BlueprintModels.Field field in entity.Fields)
                {
                    field.ModelName = entity.ModelName;
                    field.EntityName = entity.EntityName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Fields.CopyLogicalBusinessKeysToNestedObjects(entity.Fields, true);
                }
                foreach (BlueprintModels.Index index in entity.Indexes)
                {
                    index.ModelName = entity.ModelName;
                    index.EntityName = entity.EntityName;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Indexes.CopyLogicalBusinessKeysToNestedObjects(entity.Indexes, true);
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a entity to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Entity, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.ModelId.ToString() + "|"
                + (e.EntityName != null ? e.EntityName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<BlueprintModels.Entity, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.EntityId == default || e.EntityId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from a blueprint object to each object within a collection
        /// </summary>
        /// <param name="fromBlueprintObj">the blueprint object from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            BlueprintModels.Entity fromBlueprintObj,
            IEnumerable<BlueprintModels.Entity> toObjects)
        {
            foreach (BlueprintModels.Entity obj in toObjects)
            {
                // populate the primary key within the object
                obj.EntityId = fromBlueprintObj.EntityId;
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<BlueprintModels.Entity> items)
        {
            foreach (BlueprintModels.Entity item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = DbUnitOfWork.Models.GetModelIdByModelName(
                            item.ModelName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates foreign key fields using business key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateForeignKeyValuesFromParentsAsync(IEnumerable<BlueprintModels.Entity> items)
        {
            foreach (BlueprintModels.Entity item in items)
            {
                // populate non-recursive foreign key fields
                if (item.ModelId == default || item.ModelId == default(int))
                {
                    if (item.ModelName != default && item.ModelName != "")
                    {
                        item.ModelId = await DbUnitOfWork.Models.GetModelIdByModelNameAsync(
                            item.ModelName);
                    }
                }
            }
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateMissingPrimaryKeysIfKnown(IEnumerable<BlueprintModels.Entity> items)
        {
            foreach (BlueprintModels.Entity item in items)
            {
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
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public override async Task PopulateMissingPrimaryKeysIfKnownAsync(IEnumerable<BlueprintModels.Entity> items)
        {
            foreach (BlueprintModels.Entity item in items)
            {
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
        /// Renumbers nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void RenumberNestedObjects(
            IEnumerable<BlueprintModels.Entity> items,
            bool recurse = true)
        {
            int i;
            foreach (BlueprintModels.Entity entity in items)
            {
                i = 1;
                foreach (BlueprintModels.EntityIncludePath include in entity.Includes)
                {
                    include.SeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.EntityIncludePaths.RenumberNestedObjects(entity.Includes, true);
                }
                i = 1;
                foreach (BlueprintModels.FieldFamily fieldFamily in entity.FieldFamilies)
                {
                    fieldFamily.FieldFamilySeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.FieldFamilies.RenumberNestedObjects(entity.FieldFamilies, true);
                }
                i = 1;
                foreach (BlueprintModels.SubType subType in entity.SubTypes)
                {
                    subType.SubTypeSeqNo = i++;
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypes.RenumberNestedObjects(entity.SubTypes, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Fields.RenumberNestedObjects(entity.Fields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Indexes.RenumberNestedObjects(entity.Indexes, true);
                }
            }
        }

        /// <summary>
        /// Sorts nested objects
        /// </summary>
        /// <param name="items"></param>
        /// <param name="recurse"></param>
        public override void SortNestedObjects(
            IEnumerable<BlueprintModels.Entity> items,
            bool recurse = true)
        {
            foreach (BlueprintModels.Entity entity in items
                .Where(item => item != null))
            {
                entity.Includes.Sort(new EntityIncludePathComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.EntityIncludePaths.SortNestedObjects(entity.Includes, true);
                }
                entity.FieldFamilies.Sort(new FieldFamilyComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.FieldFamilies.SortNestedObjects(entity.FieldFamilies, true);
                }
                entity.SubTypes.Sort(new SubTypeComparer());
                if (recurse)
                {
                    BlueprintUnitOfWork.SubTypes.SortNestedObjects(entity.SubTypes, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Fields.SortNestedObjects(entity.Fields, true);
                }
                if (recurse)
                {
                    BlueprintUnitOfWork.Indexes.SortNestedObjects(entity.Indexes, true);
                }
            }
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public BlueprintModels.Entity GetByEntityId(int entityId)
        {
            // get the rich entity
            DbEntities.Entity entity =
                DbUnitOfWork.Entities.GetRichEntityByEntityId(
                    entityId);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Entity> GetByEntityIdAsync(int entityId)
        {
            // get the rich entity
            DbEntities.Entity entity =
                await DbUnitOfWork.Entities.GetRichEntityByEntityIdAsync(
                    entityId);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BlueprintModels.Entity GetByModelNameEntityName(
            string modelName,
            string entityName)
        {
            // get the rich entity
            DbEntities.Entity entity =
                DbUnitOfWork.Entities.GetRichEntityByModelNameEntityName(
                    modelName,
                    entityName);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Entity> GetByModelNameEntityNameAsync(
            string modelName,
            string entityName)
        {
            // get the rich entity
            DbEntities.Entity entity =
                await DbUnitOfWork.Entities.GetRichEntityByModelNameEntityNameAsync(
                    modelName,
                    entityName);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BlueprintModels.Entity GetByModelIdEntityName(
            int modelId,
            string entityName)
        {
            // get the rich entity
            DbEntities.Entity entity =
                DbUnitOfWork.Entities.GetRichEntityByModelIdEntityName(
                    modelId,
                    entityName);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Entity> GetByModelIdEntityNameAsync(
            int modelId,
            string entityName)
        {
            // get the rich entity
            DbEntities.Entity entity =
                await DbUnitOfWork.Entities.GetRichEntityByModelIdEntityNameAsync(
                    modelId,
                    entityName);

            // transform the rich entity and return the result
            return ToBlueprintObject(entity);
        }

        #endregion
    }
}
