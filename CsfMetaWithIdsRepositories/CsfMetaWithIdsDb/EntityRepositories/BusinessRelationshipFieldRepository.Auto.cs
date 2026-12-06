/****************************
 * BusinessRelationshipFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.BusinessRelationshipField" /> entity
    /// </summary>
    public partial class BusinessRelationshipFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.BusinessRelationshipField>,
        IBusinessRelationshipFieldRepository
    {

        #region Constructors
        public BusinessRelationshipFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified businessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return new object[] { businessRelationshipField.BusinessRelationshipFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the businessRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessRelationshipField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.BusinessRelationshipFieldId == (int)keyValues[0]) && (e.BusinessRelationshipFieldId != default && e.BusinessRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified businessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessRelationshipField, bool>> GetPrimaryKeyPredicate(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return (e => 
                (e.BusinessRelationshipFieldId == businessRelationshipField.BusinessRelationshipFieldId) && (e.BusinessRelationshipFieldId != default && e.BusinessRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified businessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessRelationshipField, bool>> GetLogicalKeyPredicate(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return (e => 
                (e.RelationshipId == businessRelationshipField.RelationshipId) && 
                (e.ChildFieldId == businessRelationshipField.ChildFieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified businessRelationshipField
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return new object[] { businessRelationshipField.ModelName, businessRelationshipField.RelationshipName, businessRelationshipField.ChildEntityName, businessRelationshipField.ChildFieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the businessRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.BusinessRelationshipField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.RelationshipName == (string)keyValues[1]) && (e.RelationshipName != default && e.RelationshipName != "") && 
                (e.ChildEntityName == (string)keyValues[2]) && (e.ChildEntityName != default && e.ChildEntityName != "") && 
                (e.ChildFieldName == (string)keyValues[3]) && (e.ChildFieldName != default && e.ChildFieldName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.BusinessRelationshipField from,
            DbEntities.BusinessRelationshipField to)
        {
            to.RelationshipId = from.RelationshipId;
            to.ChildFieldId = from.ChildFieldId;
            to.ParentBusinessIndexFieldId = from.ParentBusinessIndexFieldId;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Relationship");
            RichEntityIncludes.Add("Relationship.Model");
            RichEntityIncludes.Add("Relationship.ChildEntity");
            RichEntityIncludes.Add("Relationship.ChildEntity.Model");
            RichEntityIncludes.Add("Relationship.ParentEntity");
            RichEntityIncludes.Add("Relationship.ParentEntity.Model");
            RichEntityIncludes.Add("Relationship.ParentIndex");
            RichEntityIncludes.Add("Relationship.ParentIndex.Entity");
            RichEntityIncludes.Add("Relationship.ParentIndex.Entity.Model");
            RichEntityIncludes.Add("ChildField");
            RichEntityIncludes.Add("ChildField.Entity");
            RichEntityIncludes.Add("ChildField.Entity.Model");
            RichEntityIncludes.Add("ParentBusinessIndexField");
            RichEntityIncludes.Add("ParentBusinessIndexField.Field");
            RichEntityIncludes.Add("ParentBusinessIndexField.Index");
            RichEntityIncludes.Add("ParentBusinessIndexField.Index.Entity");
            RichEntityIncludes.Add("ParentBusinessIndexField.Index.Entity.Model");
            RichEntityIncludes.Add("ParentBusinessIndexField.Field.Entity");
            RichEntityIncludes.Add("ParentBusinessIndexField.Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.BusinessRelationshipField businessRelationshipField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="businessRelationshipField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.BusinessRelationshipField businessRelationshipField,
            out DbEntities.BusinessRelationshipField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.BusinessRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.BusinessRelationshipFieldId == default || e.BusinessRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int businessRelationshipFieldId = GetBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (businessRelationshipFieldId != default && businessRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.BusinessRelationshipFieldId = businessRelationshipFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.BusinessRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.BusinessRelationshipFieldId == default || e.BusinessRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int businessRelationshipFieldId = await GetBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (businessRelationshipFieldId != default && businessRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.BusinessRelationshipFieldId = businessRelationshipFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.BusinessRelationshipField> items)
        {
            foreach (DbEntities.BusinessRelationshipField item in items)
            {
                // populate foreign key fields
                if (item.Relationship != null)
                {
                    if (item.Relationship.RelationshipId != default && item.Relationship.RelationshipId != default(int))
                    {
                        item.RelationshipId = item.Relationship.RelationshipId;
                    }
                }
                if (item.ChildField != null)
                {
                    if (item.ChildField.FieldId != default && item.ChildField.FieldId != default(int))
                    {
                        item.ChildFieldId = item.ChildField.FieldId;
                    }
                }
                if (item.ParentBusinessIndexField != null)
                {
                    if (item.ParentBusinessIndexField.BusinessIndexFieldId != default && item.ParentBusinessIndexField.BusinessIndexFieldId != default(int))
                    {
                        item.ParentBusinessIndexFieldId = item.ParentBusinessIndexField.BusinessIndexFieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.BusinessRelationshipField> items)
        {
            foreach (DbEntities.BusinessRelationshipField item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a businessRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.BusinessRelationshipField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.RelationshipId.ToString() + "|"
                + e.ChildFieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.BusinessRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.BusinessRelationshipFieldId == default || e.BusinessRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.BusinessRelationshipField fromEntity,
            IEnumerable<DbEntities.BusinessRelationshipField> toObjects)
        {
            foreach (DbEntities.BusinessRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.BusinessRelationshipFieldId = fromEntity.BusinessRelationshipFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public int GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<int> GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public int GetBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            return (Find(
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId)))
                .Select(businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<int> GetBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            return (await FindAsync(
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId)))
                .Select(businessRelationshipField => businessRelationshipField.BusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetByBusinessRelationshipFieldId(int? businessRelationshipFieldId)
        {
            return (Find (
                    businessRelationshipField =>
                        (businessRelationshipField.BusinessRelationshipFieldId == businessRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetByBusinessRelationshipFieldIdAsync(int? businessRelationshipFieldId)
        {
            return (await FindAsync (
                    businessRelationshipField =>
                        (businessRelationshipField.BusinessRelationshipFieldId == businessRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetRichEntityByBusinessRelationshipFieldId(int? businessRelationshipFieldId)
        {
            return (Find(
                    businessRelationshipField =>
                        (businessRelationshipField.BusinessRelationshipFieldId == businessRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetRichEntityByBusinessRelationshipFieldIdAsync(int? businessRelationshipFieldId)
        {
            return (await FindAsync(
                    businessRelationshipField =>
                        (businessRelationshipField.BusinessRelationshipFieldId == businessRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find (
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync (
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    businessRelationshipField =>
                        (businessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (businessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (businessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (businessRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find (
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync (
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.BusinessRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find(
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.BusinessRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync(
                    businessRelationshipField =>
                        (businessRelationshipField.RelationshipId == relationshipId)
                        && (businessRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
