/****************************
 * EnumContext.Auto.cs
 ****************************/
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums
{
    /// <summary>
    /// Context providing access to enumerations within the CsfMetaWithIds model
    /// </summary>
    public partial class EnumContext
    {

        #region Instance Variables
        public BoolSet BoolSet = new BoolSet();
        public EnumSet<BasicDataType> BasicDataTypeSet = new EnumSet<BasicDataType>(new BasicDataTypeDefn());
        public EnumSet<ConceptualRelationshipType> ConceptualRelationshipTypeSet = new EnumSet<ConceptualRelationshipType>(new ConceptualRelationshipTypeDefn());
        public EnumSet<DomainType> DomainTypeSet = new EnumSet<DomainType>(new DomainTypeDefn());
        public EnumSet<ErsDataType> ErsDataTypeSet = new EnumSet<ErsDataType>(new ErsDataTypeDefn());
        public EnumSet<FieldUsage> FieldUsageSet = new EnumSet<FieldUsage>(new FieldUsageDefn());
        public EnumSet<IndexFieldType> IndexFieldTypeSet = new EnumSet<IndexFieldType>(new IndexFieldTypeDefn());
        public EnumSet<IndexType> IndexTypeSet = new EnumSet<IndexType>(new IndexTypeDefn());
        public EnumSet<JsonDataType> JsonDataTypeSet = new EnumSet<JsonDataType>(new JsonDataTypeDefn());
        public EnumSet<ModelPurpose> ModelPurposeSet = new EnumSet<ModelPurpose>(new ModelPurposeDefn());
        public EnumSet<ModelStyle> ModelStyleSet = new EnumSet<ModelStyle>(new ModelStyleDefn());
        public EnumSet<OpenApiDataType> OpenApiDataTypeSet = new EnumSet<OpenApiDataType>(new OpenApiDataTypeDefn());
        public EnumSet<RelationshipDirection> RelationshipDirectionSet = new EnumSet<RelationshipDirection>(new RelationshipDirectionDefn());
        public EnumSet<RelationshipFieldType> RelationshipFieldTypeSet = new EnumSet<RelationshipFieldType>(new RelationshipFieldTypeDefn());
        public EnumSet<RelationshipType> RelationshipTypeSet = new EnumSet<RelationshipType>(new RelationshipTypeDefn());
        public EnumSet<SelectorType> SelectorTypeSet = new EnumSet<SelectorType>(new SelectorTypeDefn());
        public EnumSet<SimpleRelationshipType> SimpleRelationshipTypeSet = new EnumSet<SimpleRelationshipType>(new SimpleRelationshipTypeDefn());

        #endregion
    }
}
