/****************************
 * EntityIncludePathRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.EntityIncludePath" /> entity
    /// </summary>
    public partial class EntityIncludePathRepository
        : CsfMetaWithIdsDbRepository<DbEntities.EntityIncludePath>,
        IEntityIncludePathRepository
    {

        #region Constructors
        public EntityIncludePathRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified entityIncludePath
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.EntityIncludePath entityIncludePath)
        {
            return new object[] { entityIncludePath.EntityIncludePathId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the entityIncludePath with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.EntityIncludePath, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.EntityIncludePathId == (int)keyValues[0]) && (e.EntityIncludePathId != default && e.EntityIncludePathId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified entityIncludePath
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.EntityIncludePath, bool>> GetPrimaryKeyPredicate(DbEntities.EntityIncludePath entityIncludePath)
        {
            return (e => 
                (e.EntityIncludePathId == entityIncludePath.EntityIncludePathId) && (e.EntityIncludePathId != default && e.EntityIncludePathId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified entityIncludePath
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.EntityIncludePath, bool>> GetLogicalKeyPredicate(DbEntities.EntityIncludePath entityIncludePath)
        {
            return (e => 
                (e.EntityId == entityIncludePath.EntityId) && 
                (e.IncludePath == entityIncludePath.IncludePath));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified entityIncludePath
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.EntityIncludePath entityIncludePath)
        {
            return new object[] { entityIncludePath.ModelName, entityIncludePath.EntityName, entityIncludePath.IncludePath };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the entityIncludePath with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.EntityIncludePath, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.IncludePath == (string)keyValues[2]) && (e.IncludePath != default && e.IncludePath != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.EntityIncludePath from,
            DbEntities.EntityIncludePath to)
        {
            to.EntityId = from.EntityId;
            to.IncludePath = from.IncludePath;
            to.SeqNo = from.SeqNo;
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
        /// <param name="entityIncludePath"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.EntityIncludePath entityIncludePath)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="entityIncludePath"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.EntityIncludePath entityIncludePath,
            out DbEntities.EntityIncludePath sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.EntityIncludePath e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.EntityIncludePathId == default || e.EntityIncludePathId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int entityIncludePathId = GetEntityIncludePathIdByEntityIdIncludePath(
                    e.EntityId,
                    e.IncludePath);

                // test whether the item has been found within the database
                if (entityIncludePathId != default && entityIncludePathId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.EntityIncludePathId = entityIncludePathId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.EntityIncludePath e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.EntityIncludePathId == default || e.EntityIncludePathId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int entityIncludePathId = await GetEntityIncludePathIdByEntityIdIncludePathAsync(
                    e.EntityId,
                    e.IncludePath);

                // test whether the item has been found within the database
                if (entityIncludePathId != default && entityIncludePathId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.EntityIncludePathId = entityIncludePathId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.EntityIncludePath> items)
        {
            foreach (DbEntities.EntityIncludePath item in items)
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
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.EntityIncludePath> items)
        {
            foreach (DbEntities.EntityIncludePath item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a entityIncludePath to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.EntityIncludePath, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.EntityIncludePath, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.EntityIncludePathId == default || e.EntityIncludePathId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.EntityIncludePath fromEntity,
            IEnumerable<DbEntities.EntityIncludePath> toObjects)
        {
            foreach (DbEntities.EntityIncludePath obj in toObjects)
            {
                // populate the primary key within the object
                obj.EntityIncludePathId = fromEntity.EntityIncludePathId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public int GetEntityIncludePathIdByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath)
        {
            return (Find(
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath)))
                .Select(entityIncludePath => entityIncludePath.EntityIncludePathId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<int> GetEntityIncludePathIdByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath)
        {
            return (await FindAsync(
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath)))
                .Select(entityIncludePath => entityIncludePath.EntityIncludePathId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public int GetEntityIncludePathIdByEntityIdIncludePath(
            int entityId,
            string includePath)
        {
            return (Find(
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath)))
                .Select(entityIncludePath => entityIncludePath.EntityIncludePathId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<int> GetEntityIncludePathIdByEntityIdIncludePathAsync(
            int entityId,
            string includePath)
        {
            return (await FindAsync(
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath)))
                .Select(entityIncludePath => entityIncludePath.EntityIncludePathId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetByEntityIncludePathId(int? entityIncludePathId)
        {
            return (Find (
                    entityIncludePath =>
                        (entityIncludePath.EntityIncludePathId == entityIncludePathId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetByEntityIncludePathIdAsync(int? entityIncludePathId)
        {
            return (await FindAsync (
                    entityIncludePath =>
                        (entityIncludePath.EntityIncludePathId == entityIncludePathId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetRichEntityByEntityIncludePathId(int? entityIncludePathId)
        {
            return (Find(
                    entityIncludePath =>
                        (entityIncludePath.EntityIncludePathId == entityIncludePathId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetRichEntityByEntityIncludePathIdAsync(int? entityIncludePathId)
        {
            return (await FindAsync(
                    entityIncludePath =>
                        (entityIncludePath.EntityIncludePathId == entityIncludePathId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath)
        {
            return (Find (
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath)
        {
            return (await FindAsync (
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetRichEntityByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath)
        {
            return (Find(
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetRichEntityByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath)
        {
            return (await FindAsync(
                    entityIncludePath =>
                        (entityIncludePath.Entity.Model.ModelName == modelName)
                        && (entityIncludePath.Entity.EntityName == entityName)
                        && (entityIncludePath.IncludePath == includePath),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetByEntityIdIncludePath(
            int? entityId,
            string includePath)
        {
            return (Find (
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetByEntityIdIncludePathAsync(
            int? entityId,
            string includePath)
        {
            return (await FindAsync (
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public DbEntities.EntityIncludePath GetRichEntityByEntityIdIncludePath(
            int? entityId,
            string includePath)
        {
            return (Find(
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        public async Task<DbEntities.EntityIncludePath> GetRichEntityByEntityIdIncludePathAsync(
            int? entityId,
            string includePath)
        {
            return (await FindAsync(
                    entityIncludePath =>
                        (entityIncludePath.EntityId == entityId)
                        && (entityIncludePath.IncludePath == includePath),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
