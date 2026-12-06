/****************************
 * EntityRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.Entity" /> entity
    /// </summary>
    public partial class EntityRepository
        : CsfMetaWithIdsDbRepository<DbEntities.Entity>,
        IEntityRepository
    {

        #region Instance Properties
        protected IEntityIncludePathRepository EntityIncludePathRepository => DbUnitOfWork.EntityIncludePaths;
        protected IFieldFamilyRepository FieldFamilyRepository => DbUnitOfWork.FieldFamilies;
        protected ISubTypeRepository SubTypeRepository => DbUnitOfWork.SubTypes;
        protected ISubTypeFieldFamilyRepository SubTypeFieldFamilyRepository => DbUnitOfWork.SubTypeFieldFamilies;
        protected IFieldRepository FieldRepository => DbUnitOfWork.Fields;
        protected IIndexRepository IndexRepository => DbUnitOfWork.Indexes;
        protected IIndexFieldRepository IndexFieldRepository => DbUnitOfWork.IndexFields;
        protected ILogicalIndexFieldRepository LogicalIndexFieldRepository => DbUnitOfWork.LogicalIndexFields;
        protected ILogicalBusinessIndexFieldRepository LogicalBusinessIndexFieldRepository => DbUnitOfWork.LogicalBusinessIndexFields;
        protected IBusinessIndexFieldRepository BusinessIndexFieldRepository => DbUnitOfWork.BusinessIndexFields;

        #endregion

        #region Constructors
        public EntityRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Entity entity)
        {
            return new object[] { entity.EntityId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the entity with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Entity, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.EntityId == (int)keyValues[0]) && (e.EntityId != default && e.EntityId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Entity, bool>> GetPrimaryKeyPredicate(DbEntities.Entity entity)
        {
            return (e => 
                (e.EntityId == entity.EntityId) && (e.EntityId != default && e.EntityId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Entity, bool>> GetLogicalKeyPredicate(DbEntities.Entity entity)
        {
            return (e => 
                (e.ModelId == entity.ModelId) && 
                (e.EntityName == entity.EntityName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Entity entity)
        {
            return new object[] { entity.ModelName, entity.EntityName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the entity with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Entity, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Entity from,
            DbEntities.Entity to)
        {
            to.ModelId = from.ModelId;
            to.EntityName = from.EntityName;
            to.DbSchemaName = from.DbSchemaName;
            to.DbTableName = from.DbTableName;
            to.EntityDescription = from.EntityDescription;
            to.IsCollectionItem = from.IsCollectionItem;
            to.ToStringExpression = from.ToStringExpression;
            to.IsCreatable = from.IsCreatable;
            to.IsUpdatable = from.IsUpdatable;
            to.IsDeletable = from.IsDeletable;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Entity entity)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Entity entity,
            out DbEntities.Entity sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Entity e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.EntityId == default || e.EntityId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int entityId = GetEntityIdByModelIdEntityName(
                    e.ModelId,
                    e.EntityName);

                // test whether the item has been found within the database
                if (entityId != default && entityId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.EntityId = entityId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Entity e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.EntityId == default || e.EntityId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int entityId = await GetEntityIdByModelIdEntityNameAsync(
                    e.ModelId,
                    e.EntityName);

                // test whether the item has been found within the database
                if (entityId != default && entityId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.EntityId = entityId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Entity> items)
        {
            foreach (DbEntities.Entity item in items)
            {
                // populate foreign key fields
                if (item.Model != null)
                {
                    if (item.Model.ModelId != default && item.Model.ModelId != default(int))
                    {
                        item.ModelId = item.Model.ModelId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Entity> items)
        {
            foreach (DbEntities.Entity item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.Includes != null)
                {
                    foreach (DbEntities.EntityIncludePath childItem in item.Includes)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.EntityId = item.EntityId;
                        }
                    }
                }
                if (item.FieldFamilies != null)
                {
                    foreach (DbEntities.FieldFamily childItem in item.FieldFamilies)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.EntityId = item.EntityId;
                        }
                    }
                }
                if (item.SubTypes != null)
                {
                    foreach (DbEntities.SubType childItem in item.SubTypes)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.EntityId = item.EntityId;
                        }
                    }
                }
                if (item.Fields != null)
                {
                    foreach (DbEntities.Field childItem in item.Fields)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.EntityId = item.EntityId;
                        }
                    }
                }
                if (item.Indexes != null)
                {
                    foreach (DbEntities.Index childItem in item.Indexes)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.EntityId = item.EntityId;
                        }
                    }
                }
                if (item.ParentRelationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.ParentRelationships)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.ChildEntityId = item.EntityId;
                        }
                    }
                }
                if (item.ChildRelationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.ChildRelationships)
                    {
                        if (item.EntityId != default && item.EntityId != default(int))
                        {
                            childItem.ParentEntityId = item.EntityId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a entity to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Entity, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.Entity, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.EntityId == default || e.EntityId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Entity fromEntity,
            IEnumerable<DbEntities.Entity> toObjects)
        {
            foreach (DbEntities.Entity obj in toObjects)
            {
                // populate the primary key within the object
                obj.EntityId = fromEntity.EntityId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public int GetEntityIdByModelNameEntityName(
            string modelName,
            string entityName)
        {
            return (Find(
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName)))
                .Select(entity => entity.EntityId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<int> GetEntityIdByModelNameEntityNameAsync(
            string modelName,
            string entityName)
        {
            return (await FindAsync(
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName)))
                .Select(entity => entity.EntityId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public int GetEntityIdByModelIdEntityName(
            int modelId,
            string entityName)
        {
            return (Find(
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName)))
                .Select(entity => entity.EntityId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<int> GetEntityIdByModelIdEntityNameAsync(
            int modelId,
            string entityName)
        {
            return (await FindAsync(
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName)))
                .Select(entity => entity.EntityId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public DbEntities.Entity GetByEntityId(int? entityId)
        {
            return (Find (
                    entity =>
                        (entity.EntityId == entityId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetByEntityIdAsync(int? entityId)
        {
            return (await FindAsync (
                    entity =>
                        (entity.EntityId == entityId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public DbEntities.Entity GetRichEntityByEntityId(int? entityId)
        {
            return (Find(
                    entity =>
                        (entity.EntityId == entityId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetRichEntityByEntityIdAsync(int? entityId)
        {
            return (await FindAsync(
                    entity =>
                        (entity.EntityId == entityId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public DbEntities.Entity GetByModelNameEntityName(
            string modelName,
            string entityName)
        {
            return (Find (
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetByModelNameEntityNameAsync(
            string modelName,
            string entityName)
        {
            return (await FindAsync (
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public DbEntities.Entity GetRichEntityByModelNameEntityName(
            string modelName,
            string entityName)
        {
            return (Find(
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetRichEntityByModelNameEntityNameAsync(
            string modelName,
            string entityName)
        {
            return (await FindAsync(
                    entity =>
                        (entity.Model.ModelName == modelName)
                        && (entity.EntityName == entityName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public DbEntities.Entity GetByModelIdEntityName(
            int? modelId,
            string entityName)
        {
            return (Find (
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetByModelIdEntityNameAsync(
            int? modelId,
            string entityName)
        {
            return (await FindAsync (
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public DbEntities.Entity GetRichEntityByModelIdEntityName(
            int? modelId,
            string entityName)
        {
            return (Find(
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Entity> GetRichEntityByModelIdEntityNameAsync(
            int? modelId,
            string entityName)
        {
            return (await FindAsync(
                    entity =>
                        (entity.ModelId == modelId)
                        && (entity.EntityName == entityName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
