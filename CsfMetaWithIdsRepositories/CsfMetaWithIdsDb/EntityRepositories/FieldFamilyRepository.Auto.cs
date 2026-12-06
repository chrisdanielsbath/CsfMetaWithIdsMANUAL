/****************************
 * FieldFamilyRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.FieldFamily" /> entity
    /// </summary>
    public partial class FieldFamilyRepository
        : CsfMetaWithIdsDbRepository<DbEntities.FieldFamily>,
        IFieldFamilyRepository
    {

        #region Constructors
        public FieldFamilyRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified fieldFamily
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.FieldFamily fieldFamily)
        {
            return new object[] { fieldFamily.FieldFamilyId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the fieldFamily with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.FieldFamily, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.FieldFamilyId == (int)keyValues[0]) && (e.FieldFamilyId != default && e.FieldFamilyId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified fieldFamily
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.FieldFamily, bool>> GetPrimaryKeyPredicate(DbEntities.FieldFamily fieldFamily)
        {
            return (e => 
                (e.FieldFamilyId == fieldFamily.FieldFamilyId) && (e.FieldFamilyId != default && e.FieldFamilyId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified fieldFamily
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.FieldFamily, bool>> GetLogicalKeyPredicate(DbEntities.FieldFamily fieldFamily)
        {
            return (e => 
                (e.EntityId == fieldFamily.EntityId) && 
                (e.FieldFamilyName == fieldFamily.FieldFamilyName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified fieldFamily
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.FieldFamily fieldFamily)
        {
            return new object[] { fieldFamily.ModelName, fieldFamily.EntityName, fieldFamily.FieldFamilyName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the fieldFamily with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.FieldFamily, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.FieldFamilyName == (string)keyValues[2]) && (e.FieldFamilyName != default && e.FieldFamilyName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.FieldFamily from,
            DbEntities.FieldFamily to)
        {
            to.EntityId = from.EntityId;
            to.FieldFamilyName = from.FieldFamilyName;
            to.FieldFamilySeqNo = from.FieldFamilySeqNo;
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
        /// <param name="fieldFamily"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.FieldFamily fieldFamily)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="fieldFamily"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.FieldFamily fieldFamily,
            out DbEntities.FieldFamily sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.FieldFamily e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.FieldFamilyId == default || e.FieldFamilyId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int fieldFamilyId = GetFieldFamilyIdByEntityIdFieldFamilyName(
                    e.EntityId,
                    e.FieldFamilyName);

                // test whether the item has been found within the database
                if (fieldFamilyId != default && fieldFamilyId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.FieldFamilyId = fieldFamilyId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.FieldFamily e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.FieldFamilyId == default || e.FieldFamilyId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int fieldFamilyId = await GetFieldFamilyIdByEntityIdFieldFamilyNameAsync(
                    e.EntityId,
                    e.FieldFamilyName);

                // test whether the item has been found within the database
                if (fieldFamilyId != default && fieldFamilyId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.FieldFamilyId = fieldFamilyId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.FieldFamily> items)
        {
            foreach (DbEntities.FieldFamily item in items)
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
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.FieldFamily> items)
        {
            foreach (DbEntities.FieldFamily item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.Fields != null)
                {
                    foreach (DbEntities.Field childItem in item.Fields)
                    {
                        if (item.FieldFamilyId != default && item.FieldFamilyId != default(int))
                        {
                            childItem.FieldFamilyId = item.FieldFamilyId;
                        }
                    }
                }
                if (item.FieldFamilyRefs != null)
                {
                    foreach (DbEntities.SubTypeFieldFamily childItem in item.FieldFamilyRefs)
                    {
                        if (item.FieldFamilyId != default && item.FieldFamilyId != default(int))
                        {
                            childItem.FieldFamilyId = item.FieldFamilyId;
                        }
                    }
                }
                if (item.ChildRelationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.ChildRelationships)
                    {
                        if (item.FieldFamilyId != default && item.FieldFamilyId != default(int))
                        {
                            childItem.ParentFieldFamilyId = item.FieldFamilyId;
                        }
                    }
                }
                if (item.ParentRelationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.ParentRelationships)
                    {
                        if (item.FieldFamilyId != default && item.FieldFamilyId != default(int))
                        {
                            childItem.ChildFieldFamilyId = item.FieldFamilyId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a fieldFamily to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.FieldFamily, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.EntityId.ToString() + "|"
                + (e.FieldFamilyName != null ? e.FieldFamilyName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.FieldFamily, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.FieldFamilyId == default || e.FieldFamilyId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.FieldFamily fromEntity,
            IEnumerable<DbEntities.FieldFamily> toObjects)
        {
            foreach (DbEntities.FieldFamily obj in toObjects)
            {
                // populate the primary key within the object
                obj.FieldFamilyId = fromEntity.FieldFamilyId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public int GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (Find(
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(fieldFamily => fieldFamily.FieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<int> GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(fieldFamily => fieldFamily.FieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public int GetFieldFamilyIdByEntityIdFieldFamilyName(
            int entityId,
            string fieldFamilyName)
        {
            return (Find(
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(fieldFamily => fieldFamily.FieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<int> GetFieldFamilyIdByEntityIdFieldFamilyNameAsync(
            int entityId,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(fieldFamily => fieldFamily.FieldFamilyId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetByFieldFamilyId(int? fieldFamilyId)
        {
            return (Find (
                    fieldFamily =>
                        (fieldFamily.FieldFamilyId == fieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetByFieldFamilyIdAsync(int? fieldFamilyId)
        {
            return (await FindAsync (
                    fieldFamily =>
                        (fieldFamily.FieldFamilyId == fieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetRichEntityByFieldFamilyId(int? fieldFamilyId)
        {
            return (Find(
                    fieldFamily =>
                        (fieldFamily.FieldFamilyId == fieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetRichEntityByFieldFamilyIdAsync(int? fieldFamilyId)
        {
            return (await FindAsync(
                    fieldFamily =>
                        (fieldFamily.FieldFamilyId == fieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (Find (
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (await FindAsync (
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetRichEntityByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (Find(
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetRichEntityByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    fieldFamily =>
                        (fieldFamily.Entity.Model.ModelName == modelName)
                        && (fieldFamily.Entity.EntityName == entityName)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetByEntityIdFieldFamilyName(
            int? entityId,
            string fieldFamilyName)
        {
            return (Find (
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetByEntityIdFieldFamilyNameAsync(
            int? entityId,
            string fieldFamilyName)
        {
            return (await FindAsync (
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.FieldFamily GetRichEntityByEntityIdFieldFamilyName(
            int? entityId,
            string fieldFamilyName)
        {
            return (Find(
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.FieldFamily> GetRichEntityByEntityIdFieldFamilyNameAsync(
            int? entityId,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    fieldFamily =>
                        (fieldFamily.EntityId == entityId)
                        && (fieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
