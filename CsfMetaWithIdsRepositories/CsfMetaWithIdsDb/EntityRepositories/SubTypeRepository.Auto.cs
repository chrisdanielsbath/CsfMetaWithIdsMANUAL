/****************************
 * SubTypeRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.SubType" /> entity
    /// </summary>
    public partial class SubTypeRepository
        : CsfMetaWithIdsDbRepository<DbEntities.SubType>,
        ISubTypeRepository
    {

        #region Instance Properties
        protected ISubTypeFieldFamilyRepository SubTypeFieldFamilyRepository => DbUnitOfWork.SubTypeFieldFamilies;

        #endregion

        #region Constructors
        public SubTypeRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified subType
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.SubType subType)
        {
            return new object[] { subType.SubTypeId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the subType with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubType, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.SubTypeId == (int)keyValues[0]) && (e.SubTypeId != default && e.SubTypeId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified subType
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubType, bool>> GetPrimaryKeyPredicate(DbEntities.SubType subType)
        {
            return (e => 
                (e.SubTypeId == subType.SubTypeId) && (e.SubTypeId != default && e.SubTypeId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified subType
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubType, bool>> GetLogicalKeyPredicate(DbEntities.SubType subType)
        {
            return (e => 
                (e.EntityId == subType.EntityId) && 
                (e.SubTypeName == subType.SubTypeName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified subType
        /// </summary>
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.SubType subType)
        {
            return new object[] { subType.ModelName, subType.EntityName, subType.SubTypeName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the subType with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubType, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.SubTypeName == (string)keyValues[2]) && (e.SubTypeName != default && e.SubTypeName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.SubType from,
            DbEntities.SubType to)
        {
            to.EntityId = from.EntityId;
            to.SubTypeName = from.SubTypeName;
            to.SubTypeSeqNo = from.SubTypeSeqNo;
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
        /// <param name="subType"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.SubType subType)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="subType"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.SubType subType,
            out DbEntities.SubType sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.SubType e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.SubTypeId == default || e.SubTypeId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int subTypeId = GetSubTypeIdByEntityIdSubTypeName(
                    e.EntityId,
                    e.SubTypeName);

                // test whether the item has been found within the database
                if (subTypeId != default && subTypeId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.SubTypeId = subTypeId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.SubType e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.SubTypeId == default || e.SubTypeId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int subTypeId = await GetSubTypeIdByEntityIdSubTypeNameAsync(
                    e.EntityId,
                    e.SubTypeName);

                // test whether the item has been found within the database
                if (subTypeId != default && subTypeId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.SubTypeId = subTypeId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.SubType> items)
        {
            foreach (DbEntities.SubType item in items)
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
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.SubType> items)
        {
            foreach (DbEntities.SubType item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.SubTypeFieldFamilies != null)
                {
                    foreach (DbEntities.SubTypeFieldFamily childItem in item.SubTypeFieldFamilies)
                    {
                        if (item.SubTypeId != default && item.SubTypeId != default(int))
                        {
                            childItem.SubTypeId = item.SubTypeId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a subType to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.SubType, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.SubType, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.SubTypeId == default || e.SubTypeId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.SubType fromEntity,
            IEnumerable<DbEntities.SubType> toObjects)
        {
            foreach (DbEntities.SubType obj in toObjects)
            {
                // populate the primary key within the object
                obj.SubTypeId = fromEntity.SubTypeId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public int GetSubTypeIdByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (Find(
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName)))
                .Select(subType => subType.SubTypeId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<int> GetSubTypeIdByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (await FindAsync(
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName)))
                .Select(subType => subType.SubTypeId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public int GetSubTypeIdByEntityIdSubTypeName(
            int entityId,
            string subTypeName)
        {
            return (Find(
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName)))
                .Select(subType => subType.SubTypeId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<int> GetSubTypeIdByEntityIdSubTypeNameAsync(
            int entityId,
            string subTypeName)
        {
            return (await FindAsync(
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName)))
                .Select(subType => subType.SubTypeId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public DbEntities.SubType GetBySubTypeId(int? subTypeId)
        {
            return (Find (
                    subType =>
                        (subType.SubTypeId == subTypeId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetBySubTypeIdAsync(int? subTypeId)
        {
            return (await FindAsync (
                    subType =>
                        (subType.SubTypeId == subTypeId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public DbEntities.SubType GetRichEntityBySubTypeId(int? subTypeId)
        {
            return (Find(
                    subType =>
                        (subType.SubTypeId == subTypeId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetRichEntityBySubTypeIdAsync(int? subTypeId)
        {
            return (await FindAsync(
                    subType =>
                        (subType.SubTypeId == subTypeId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public DbEntities.SubType GetByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (Find (
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (await FindAsync (
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public DbEntities.SubType GetRichEntityByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (Find(
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetRichEntityByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName)
        {
            return (await FindAsync(
                    subType =>
                        (subType.Entity.Model.ModelName == modelName)
                        && (subType.Entity.EntityName == entityName)
                        && (subType.SubTypeName == subTypeName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public DbEntities.SubType GetByEntityIdSubTypeName(
            int? entityId,
            string subTypeName)
        {
            return (Find (
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetByEntityIdSubTypeNameAsync(
            int? entityId,
            string subTypeName)
        {
            return (await FindAsync (
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public DbEntities.SubType GetRichEntityByEntityIdSubTypeName(
            int? entityId,
            string subTypeName)
        {
            return (Find(
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubType> GetRichEntityByEntityIdSubTypeNameAsync(
            int? entityId,
            string subTypeName)
        {
            return (await FindAsync(
                    subType =>
                        (subType.EntityId == entityId)
                        && (subType.SubTypeName == subTypeName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
