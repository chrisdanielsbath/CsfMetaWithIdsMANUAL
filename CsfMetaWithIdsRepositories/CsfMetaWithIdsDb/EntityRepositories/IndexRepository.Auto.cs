/****************************
 * IndexRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DbEntities.Index" /> entity
    /// </summary>
    public partial class IndexRepository
        : CsfMetaWithIdsDbRepository<DbEntities.Index>,
        IIndexRepository
    {

        #region Instance Properties
        protected IIndexFieldRepository IndexFieldRepository => DbUnitOfWork.IndexFields;
        protected ILogicalIndexFieldRepository LogicalIndexFieldRepository => DbUnitOfWork.LogicalIndexFields;
        protected ILogicalBusinessIndexFieldRepository LogicalBusinessIndexFieldRepository => DbUnitOfWork.LogicalBusinessIndexFields;
        protected IBusinessIndexFieldRepository BusinessIndexFieldRepository => DbUnitOfWork.BusinessIndexFields;

        #endregion

        #region Constructors
        public IndexRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Index index)
        {
            return new object[] { index.IndexId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the index with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Index, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.IndexId == (int)keyValues[0]) && (e.IndexId != default && e.IndexId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Index, bool>> GetPrimaryKeyPredicate(DbEntities.Index index)
        {
            return (e => 
                (e.IndexId == index.IndexId) && (e.IndexId != default && e.IndexId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Index, bool>> GetLogicalKeyPredicate(DbEntities.Index index)
        {
            return (e => 
                (e.EntityId == index.EntityId) && 
                (e.IndexName == index.IndexName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified index
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Index index)
        {
            return new object[] { index.ModelName, index.EntityName, index.IndexName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the index with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Index, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.IndexName == (string)keyValues[2]) && (e.IndexName != default && e.IndexName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Index from,
            DbEntities.Index to)
        {
            to.EntityId = from.EntityId;
            to.IndexName = from.IndexName;
            to.DbIndexName = from.DbIndexName;
            to.IndexType = from.IndexType;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Entity");
            RichEntityIncludes.Add("Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Index index)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="index"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Index index,
            out DbEntities.Index sterilisedEntity)
        {
            sterilisedEntity = null;
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Index e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.IndexId == default || e.IndexId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int indexId = GetIndexIdByEntityIdIndexName(
                    e.EntityId,
                    e.IndexName);

                // test whether the item has been found within the database
                if (indexId != default && indexId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.IndexId = indexId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Index e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.IndexId == default || e.IndexId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int indexId = await GetIndexIdByEntityIdIndexNameAsync(
                    e.EntityId,
                    e.IndexName);

                // test whether the item has been found within the database
                if (indexId != default && indexId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.IndexId = indexId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Index> items)
        {
            foreach (DbEntities.Index item in items)
            {
                // populate foreign key fields
                if (item.Entity != null)
                {
                    if (item.Entity.EntityId != default && item.Entity.EntityId != default(int))
                    {
                        item.EntityId = item.Entity.EntityId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Index> items)
        {
            foreach (DbEntities.Index item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.IndexFields != null)
                {
                    foreach (DbEntities.IndexField childItem in item.IndexFields)
                    {
                        if (item.IndexId != default && item.IndexId != default(int))
                        {
                            childItem.IndexId = item.IndexId;
                        }
                    }
                }
                if (item.LogicalIndexFields != null)
                {
                    foreach (DbEntities.LogicalIndexField childItem in item.LogicalIndexFields)
                    {
                        if (item.IndexId != default && item.IndexId != default(int))
                        {
                            childItem.IndexId = item.IndexId;
                        }
                    }
                }
                if (item.LogicalBusinessFields != null)
                {
                    foreach (DbEntities.LogicalBusinessIndexField childItem in item.LogicalBusinessFields)
                    {
                        if (item.IndexId != default && item.IndexId != default(int))
                        {
                            childItem.IndexId = item.IndexId;
                        }
                    }
                }
                if (item.BusinessFields != null)
                {
                    foreach (DbEntities.BusinessIndexField childItem in item.BusinessFields)
                    {
                        if (item.IndexId != default && item.IndexId != default(int))
                        {
                            childItem.IndexId = item.IndexId;
                        }
                    }
                }
                if (item.ChildRelationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.ChildRelationships)
                    {
                        if (item.IndexId != default && item.IndexId != default(int))
                        {
                            childItem.ParentIndexId = item.IndexId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a index to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Index, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.Index, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.IndexId == default || e.IndexId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Index fromEntity,
            IEnumerable<DbEntities.Index> toObjects)
        {
            foreach (DbEntities.Index obj in toObjects)
            {
                // populate the primary key within the object
                obj.IndexId = fromEntity.IndexId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public int GetIndexIdByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName)
        {
            return (Find(
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName)))
                .Select(index => index.IndexId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<int> GetIndexIdByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName)
        {
            return (await FindAsync(
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName)))
                .Select(index => index.IndexId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public int GetIndexIdByEntityIdIndexName(
            int entityId,
            string indexName)
        {
            return (Find(
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName)))
                .Select(index => index.IndexId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<int> GetIndexIdByEntityIdIndexNameAsync(
            int entityId,
            string indexName)
        {
            return (await FindAsync(
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName)))
                .Select(index => index.IndexId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public DbEntities.Index GetByIndexId(int? indexId)
        {
            return (Find (
                    index =>
                        (index.IndexId == indexId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetByIndexIdAsync(int? indexId)
        {
            return (await FindAsync (
                    index =>
                        (index.IndexId == indexId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public DbEntities.Index GetRichEntityByIndexId(int? indexId)
        {
            return (Find(
                    index =>
                        (index.IndexId == indexId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetRichEntityByIndexIdAsync(int? indexId)
        {
            return (await FindAsync(
                    index =>
                        (index.IndexId == indexId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public DbEntities.Index GetByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName)
        {
            return (Find (
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName)
        {
            return (await FindAsync (
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public DbEntities.Index GetRichEntityByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName)
        {
            return (Find(
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetRichEntityByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName)
        {
            return (await FindAsync(
                    index =>
                        (index.Entity.Model.ModelName == modelName)
                        && (index.Entity.EntityName == entityName)
                        && (index.IndexName == indexName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public DbEntities.Index GetByEntityIdIndexName(
            int? entityId,
            string indexName)
        {
            return (Find (
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetByEntityIdIndexNameAsync(
            int? entityId,
            string indexName)
        {
            return (await FindAsync (
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public DbEntities.Index GetRichEntityByEntityIdIndexName(
            int? entityId,
            string indexName)
        {
            return (Find(
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Index> GetRichEntityByEntityIdIndexNameAsync(
            int? entityId,
            string indexName)
        {
            return (await FindAsync(
                    index =>
                        (index.EntityId == entityId)
                        && (index.IndexName == indexName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
