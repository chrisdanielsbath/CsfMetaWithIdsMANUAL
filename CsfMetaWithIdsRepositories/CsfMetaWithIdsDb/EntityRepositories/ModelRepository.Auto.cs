/****************************
 * ModelRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;
using CsfMetaWithIds.Collections;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DbEntities.Model" /> entity
    /// </summary>
    public partial class ModelRepository
        : CsfMetaWithIdsDbAggregateRootRepository<DbEntities.Model>,
        IModelRepository
    {

        #region Instance Properties
        protected IDataTypeRepository DataTypeRepository => DbUnitOfWork.DataTypes;
        protected IEnumerationRepository EnumerationRepository => DbUnitOfWork.Enumerations;
        protected IEnumerationMemberRepository EnumerationMemberRepository => DbUnitOfWork.EnumerationMembers;
        protected IDomainRepository DomainRepository => DbUnitOfWork.Domains;
        protected IEntityRepository EntityRepository => DbUnitOfWork.Entities;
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
        protected IRelationshipRepository RelationshipRepository => DbUnitOfWork.Relationships;
        protected IRelationshipFieldRepository RelationshipFieldRepository => DbUnitOfWork.RelationshipFields;
        protected ILogicalRelationshipFieldRepository LogicalRelationshipFieldRepository => DbUnitOfWork.LogicalRelationshipFields;
        protected ILogicalBusinessRelationshipFieldRepository LogicalBusinessRelationshipFieldRepository => DbUnitOfWork.LogicalBusinessRelationshipFields;
        protected IBusinessRelationshipFieldRepository BusinessRelationshipFieldRepository => DbUnitOfWork.BusinessRelationshipFields;

        #endregion

        #region Constructors
        public ModelRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Model model)
        {
            return new object[] { model.ModelId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the model with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Model, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelId == (int)keyValues[0]) && (e.ModelId != default && e.ModelId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Model, bool>> GetPrimaryKeyPredicate(DbEntities.Model model)
        {
            return (e => 
                (e.ModelId == model.ModelId) && (e.ModelId != default && e.ModelId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Model, bool>> GetLogicalKeyPredicate(DbEntities.Model model)
        {
            return (e => 
                (e.ModelName == model.ModelName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified model
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Model model)
        {
            return new object[] { model.ModelName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the model with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Model, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Model from,
            DbEntities.Model to)
        {
            to.ModelName = from.ModelName;
            to.ModelPurpose = from.ModelPurpose;
            to.DefaultStringLength = from.DefaultStringLength;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Model model)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="model"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Model model,
            out DbEntities.Model sterilisedEntity)
        {
            sterilisedEntity = null;
        }

        /// <summary>
        /// Adds child entities to the set of items to be returned by queries
        /// </summary>
        protected override void PopulateAggregateIncludes()
        {
            // add the paths to included entities
            AggregateIncludes.Add("DataTypes");
            AggregateIncludes.Add("Entities");
            AggregateIncludes.Add("Enumerations");
            AggregateIncludes.Add("Entities.Includes");
            AggregateIncludes.Add("Entities.FieldFamilies");
            AggregateIncludes.Add("Entities.SubTypes");
            AggregateIncludes.Add("Entities.Indexes");
            AggregateIncludes.Add("Enumerations.EnumeratedValues");
            AggregateIncludes.Add("Domains");
            AggregateIncludes.Add("Entities.SubTypes.SubTypeFieldFamilies");
            AggregateIncludes.Add("Relationships");
            AggregateIncludes.Add("Entities.Fields");
            AggregateIncludes.Add("Entities.Indexes.IndexFields");
            AggregateIncludes.Add("Entities.Indexes.LogicalIndexFields");
            AggregateIncludes.Add("Entities.Indexes.LogicalBusinessFields");
            AggregateIncludes.Add("Entities.Indexes.BusinessFields");
            AggregateIncludes.Add("Relationships.RelationshipFields");
            AggregateIncludes.Add("Relationships.LogicalRelationshipFields");
            AggregateIncludes.Add("Relationships.LogicalBusinessRelationshipFields");
            AggregateIncludes.Add("Relationships.BusinessRelationshipFields");
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Model e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.ModelId == default || e.ModelId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int modelId = GetModelIdByModelName(
                    e.ModelName);

                // test whether the item has been found within the database
                if (modelId != default && modelId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.ModelId = modelId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Model e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.ModelId == default || e.ModelId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int modelId = await GetModelIdByModelNameAsync(
                    e.ModelName);

                // test whether the item has been found within the database
                if (modelId != default && modelId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.ModelId = modelId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Model> items)
        {
            foreach (DbEntities.Model item in items)
            {
                // populate foreign key fields
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Model> items)
        {
            foreach (DbEntities.Model item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.DataTypes != null)
                {
                    foreach (DbEntities.DataType childItem in item.DataTypes)
                    {
                        if (item.ModelId != default && item.ModelId != default(int))
                        {
                            childItem.ModelId = item.ModelId;
                        }
                    }
                }
                if (item.Enumerations != null)
                {
                    foreach (DbEntities.Enumeration childItem in item.Enumerations)
                    {
                        if (item.ModelId != default && item.ModelId != default(int))
                        {
                            childItem.ModelId = item.ModelId;
                        }
                    }
                }
                if (item.Domains != null)
                {
                    foreach (DbEntities.Domain childItem in item.Domains)
                    {
                        if (item.ModelId != default && item.ModelId != default(int))
                        {
                            childItem.ModelId = item.ModelId;
                        }
                    }
                }
                if (item.Entities != null)
                {
                    foreach (DbEntities.Entity childItem in item.Entities)
                    {
                        if (item.ModelId != default && item.ModelId != default(int))
                        {
                            childItem.ModelId = item.ModelId;
                        }
                    }
                }
                if (item.Relationships != null)
                {
                    foreach (DbEntities.Relationship childItem in item.Relationships)
                    {
                        if (item.ModelId != default && item.ModelId != default(int))
                        {
                            childItem.ModelId = item.ModelId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a model to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Model, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + (e.ModelName != null ? e.ModelName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Model, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.ModelId == default || e.ModelId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Model fromEntity,
            IEnumerable<DbEntities.Model> toObjects)
        {
            foreach (DbEntities.Model obj in toObjects)
            {
                // populate the primary key within the object
                obj.ModelId = fromEntity.ModelId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the ModelId of the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public int GetModelIdByModelName(string modelName)
        {
            return (Find(
                    model =>
                        (model.ModelName == modelName)))
                .Select(model => model.ModelId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the ModelId of the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<int> GetModelIdByModelNameAsync(string modelName)
        {
            return (await FindAsync(
                    model =>
                        (model.ModelName == modelName)))
                .Select(model => model.ModelId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DbEntities.Model GetByModelId(int? modelId)
        {
            return (Find (
                    model =>
                        (model.ModelId == modelId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetByModelIdAsync(int? modelId)
        {
            return (await FindAsync (
                    model =>
                        (model.ModelId == modelId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DbEntities.Model GetRichEntityByModelId(int? modelId)
        {
            return (Find(
                    model =>
                        (model.ModelId == modelId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetRichEntityByModelIdAsync(int? modelId)
        {
            return (await FindAsync(
                    model =>
                        (model.ModelId == modelId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DbEntities.Model GetAggregateByModelId(int? modelId)
        {
            return (Find(
                    model =>
                        (model.ModelId == modelId),
                    AggregateIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetAggregateByModelIdAsync(int? modelId)
        {
            return (await FindAsync(
                    model =>
                        (model.ModelId == modelId),
                    AggregateIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public DbEntities.Model GetByModelName(string modelName)
        {
            return (Find (
                    model =>
                        (model.ModelName == modelName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetByModelNameAsync(string modelName)
        {
            return (await FindAsync (
                    model =>
                        (model.ModelName == modelName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public DbEntities.Model GetRichEntityByModelName(string modelName)
        {
            return (Find(
                    model =>
                        (model.ModelName == modelName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetRichEntityByModelNameAsync(string modelName)
        {
            return (await FindAsync(
                    model =>
                        (model.ModelName == modelName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public DbEntities.Model GetAggregateByModelName(string modelName)
        {
            return (Find(
                    model =>
                        (model.ModelName == modelName),
                    AggregateIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetAggregateByModelNameAsync(string modelName)
        {
            return (await FindAsync(
                    model =>
                        (model.ModelName == modelName),
                    AggregateIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
