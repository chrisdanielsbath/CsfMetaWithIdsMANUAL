/****************************
 * SubTypeFieldFamilyRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.SubTypeFieldFamily" /> entity
    /// </summary>
    public partial class SubTypeFieldFamilyRepository
        : CsfMetaWithIdsDbRepository<DbEntities.SubTypeFieldFamily>,
        ISubTypeFieldFamilyRepository
    {

        #region Constructors
        public SubTypeFieldFamilyRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified subTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return new object[] { subTypeFieldFamily.SubTypeFieldFamilyId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the subTypeFieldFamily with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubTypeFieldFamily, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.SubTypeFieldFamilyId == (int)keyValues[0]) && (e.SubTypeFieldFamilyId != default && e.SubTypeFieldFamilyId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified subTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubTypeFieldFamily, bool>> GetPrimaryKeyPredicate(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return (e => 
                (e.SubTypeFieldFamilyId == subTypeFieldFamily.SubTypeFieldFamilyId) && (e.SubTypeFieldFamilyId != default && e.SubTypeFieldFamilyId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified subTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubTypeFieldFamily, bool>> GetLogicalKeyPredicate(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return (e => 
                (e.SubTypeId == subTypeFieldFamily.SubTypeId) && 
                (e.FieldFamilyId == subTypeFieldFamily.FieldFamilyId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified subTypeFieldFamily
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return new object[] { subTypeFieldFamily.ModelName, subTypeFieldFamily.EntityName, subTypeFieldFamily.SubTypeName, subTypeFieldFamily.FieldFamilyName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the subTypeFieldFamily with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.SubTypeFieldFamily, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.SubTypeName == (string)keyValues[2]) && (e.SubTypeName != default && e.SubTypeName != "") && 
                (e.FieldFamilyName == (string)keyValues[3]) && (e.FieldFamilyName != default && e.FieldFamilyName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.SubTypeFieldFamily from,
            DbEntities.SubTypeFieldFamily to)
        {
            to.SubTypeId = from.SubTypeId;
            to.FieldFamilyId = from.FieldFamilyId;
            to.SubTypeFieldFamilySeqNo = from.SubTypeFieldFamilySeqNo;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("SubType");
            RichEntityIncludes.Add("SubType.Entity");
            RichEntityIncludes.Add("SubType.Entity.Model");
            RichEntityIncludes.Add("FieldFamily");
            RichEntityIncludes.Add("FieldFamily.Entity");
            RichEntityIncludes.Add("FieldFamily.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.SubTypeFieldFamily subTypeFieldFamily)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="subTypeFieldFamily"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.SubTypeFieldFamily subTypeFieldFamily,
            out DbEntities.SubTypeFieldFamily sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.SubTypeFieldFamily e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.SubTypeFieldFamilyId == default || e.SubTypeFieldFamilyId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int subTypeFieldFamilyId = GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyId(
                    e.SubTypeId,
                    e.FieldFamilyId);

                // test whether the item has been found within the database
                if (subTypeFieldFamilyId != default && subTypeFieldFamilyId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.SubTypeFieldFamilyId = subTypeFieldFamilyId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.SubTypeFieldFamily e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.SubTypeFieldFamilyId == default || e.SubTypeFieldFamilyId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int subTypeFieldFamilyId = await GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyIdAsync(
                    e.SubTypeId,
                    e.FieldFamilyId);

                // test whether the item has been found within the database
                if (subTypeFieldFamilyId != default && subTypeFieldFamilyId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.SubTypeFieldFamilyId = subTypeFieldFamilyId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.SubTypeFieldFamily> items)
        {
            foreach (DbEntities.SubTypeFieldFamily item in items)
            {
                // populate foreign key fields
                if (item.SubType != null)
                {
                    if (item.SubType.SubTypeId != default && item.SubType.SubTypeId != default(int))
                    {
                        item.SubTypeId = item.SubType.SubTypeId;
                    }
                }
                if (item.FieldFamily != null)
                {
                    if (item.FieldFamily.FieldFamilyId != default && item.FieldFamily.FieldFamilyId != default(int))
                    {
                        item.FieldFamilyId = item.FieldFamily.FieldFamilyId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.SubTypeFieldFamily> items)
        {
            foreach (DbEntities.SubTypeFieldFamily item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a subTypeFieldFamily to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.SubTypeFieldFamily, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.SubTypeFieldFamily, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.SubTypeFieldFamilyId == default || e.SubTypeFieldFamilyId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.SubTypeFieldFamily fromEntity,
            IEnumerable<DbEntities.SubTypeFieldFamily> toObjects)
        {
            foreach (DbEntities.SubTypeFieldFamily obj in toObjects)
            {
                // populate the primary key within the object
                obj.SubTypeFieldFamilyId = fromEntity.SubTypeFieldFamilyId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public int GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (Find(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<int> GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName)))
                .Select(subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public int GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyId(
            int subTypeId,
            int fieldFamilyId)
        {
            return (Find(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId)))
                .Select(subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<int> GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyIdAsync(
            int subTypeId,
            int fieldFamilyId)
        {
            return (await FindAsync(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId)))
                .Select(subTypeFieldFamily => subTypeFieldFamily.SubTypeFieldFamilyId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetBySubTypeFieldFamilyId(int? subTypeFieldFamilyId)
        {
            return (Find (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeFieldFamilyId == subTypeFieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetBySubTypeFieldFamilyIdAsync(int? subTypeFieldFamilyId)
        {
            return (await FindAsync (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeFieldFamilyId == subTypeFieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetRichEntityBySubTypeFieldFamilyId(int? subTypeFieldFamilyId)
        {
            return (Find(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeFieldFamilyId == subTypeFieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetRichEntityBySubTypeFieldFamilyIdAsync(int? subTypeFieldFamilyId)
        {
            return (await FindAsync(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeFieldFamilyId == subTypeFieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (Find (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (await FindAsync (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (Find(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName)
        {
            return (await FindAsync(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubType.Entity.Model.ModelName == modelName)
                        && (subTypeFieldFamily.SubType.Entity.EntityName == entityName)
                        && (subTypeFieldFamily.SubType.SubTypeName == subTypeName)
                        && (subTypeFieldFamily.FieldFamily.FieldFamilyName == fieldFamilyName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetBySubTypeIdFieldFamilyId(
            int? subTypeId,
            int? fieldFamilyId)
        {
            return (Find (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetBySubTypeIdFieldFamilyIdAsync(
            int? subTypeId,
            int? fieldFamilyId)
        {
            return (await FindAsync (
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public DbEntities.SubTypeFieldFamily GetRichEntityBySubTypeIdFieldFamilyId(
            int? subTypeId,
            int? fieldFamilyId)
        {
            return (Find(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        public async Task<DbEntities.SubTypeFieldFamily> GetRichEntityBySubTypeIdFieldFamilyIdAsync(
            int? subTypeId,
            int? fieldFamilyId)
        {
            return (await FindAsync(
                    subTypeFieldFamily =>
                        (subTypeFieldFamily.SubTypeId == subTypeId)
                        && (subTypeFieldFamily.FieldFamilyId == fieldFamilyId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
