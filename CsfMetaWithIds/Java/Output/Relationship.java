/****************************
 * Relationship.java
 ****************************/
Package CsfMetaWithIds.entity;

import java.io.Serializable;
import javax.persistence.Column;
import javax.persistence.Entity;
import javax.persistence.Table;
import javax.persistence.GeneratedValue;
import javax.persistence.GenerationType;
import javax.persistence.Id;
import javax.persistence.JoinColumn;
import javax.persistence.ManyToOne;
import javax.persistence.OneToMany;
import org.hibernate.annotations.Type;

/**
 * A relationship that exists between two classes of record (i.e. between two Entities)
 */
@Entity
@Table(name = "Relationship", schema = "dbo")
public class Relationship {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RelationshipId")
    private Integer relationshipId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "RelationshipName")
    private String relationshipName;

    @Column(name = "DbForeignKeyName")
    private String dbForeignKeyName;

    @Column(name = "ChildCollectionName")
    private String childCollectionName;

    @Column(name = "ChildItemName")
    private String childItemName;

    @Column(name = "ChildPropertySeq")
    private Integer childPropertySeq;

    @Column(name = "ChildPropertyDescription")
    private String childPropertyDescription;

    @Column(name = "ChildVerbPhrase")
    private String childVerbPhrase;

    @Column(name = "ChildQualifier")
    private String childQualifier;

    @Column(name = "ChildEntityId")
    private Integer childEntityId;

    @Column(name = "ChildEntityName")
    private String childEntityName;

    @Column(name = "ParentPropertyName")
    private String parentPropertyName;

    @Column(name = "ParentPropertyDescription")
    private String parentPropertyDescription;

    @Column(name = "ParentPropertySeq")
    private Integer parentPropertySeq;

    @Column(name = "ParentVerbPhrase")
    private String parentVerbPhrase;

    @Column(name = "ParentQualifier")
    private String parentQualifier;

    @Column(name = "ParentEntityId")
    private Integer parentEntityId;

    @Column(name = "ParentEntityName")
    private String parentEntityName;

    @Column(name = "ParentIndexId")
    private Integer parentIndexId;

    @Column(name = "ParentIndexName")
    private String parentIndexName;

    @Column(name = "ChildFieldFamilyId")
    private Integer childFieldFamilyId;

    @Column(name = "ChildFieldFamilyName")
    private String childFieldFamilyName;

    @Column(name = "ParentFieldFamilyId")
    private Integer parentFieldFamilyId;

    @Column(name = "ParentFieldFamilyName")
    private String parentFieldFamilyName;

    @Column(name = "GrandparentQualifier")
    private String grandparentQualifier;

    @Column(name = "ConceptualRelationshipType")
    private String conceptualRelationshipType;

    @Column(name = "IsPropagating")
    private Boolean isPropagating;

    @Column(name = "MinOccurrences")
    private Integer minOccurrences;

    @Column(name = "MaxOccurrences")
    private Integer maxOccurrences;

    @Column(name = "SelectorType")
    private String selectorType;

    @Column(name = "RelationshipType")
    private String relationshipType;

    @Column(name = "OutputExplicitXmlCollectionElement")
    private Boolean outputExplicitXmlCollectionElement;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ModelId")
    private Model model;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ChildEntityId")
    private Entity childEntity;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ParentEntityId")
    private Entity parentEntity;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ParentIndexId")
    private Index parentIndex;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ChildFieldFamilyId")
    private FieldFamily childFieldFamily;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ParentFieldFamilyId")
    private FieldFamily parentFieldFamily;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="relationship")
    private Set<RelationshipField> relationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="relationship")
    private Set<LogicalRelationshipField> logicalRelationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="relationship")
    private Set<LogicalBusinessRelationshipField> logicalBusinessRelationshipFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="relationship")
    private Set<BusinessRelationshipField> businessRelationshipFields;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Relationship
     */
    public Integer getRelationshipId {
        return this.relationshipId;
    }
    public void setRelationshipId {
        relationshipId = value;
    }

    /**
     * The ID of the Model
     */
    public Integer getModelId {
        return this.modelId;
    }
    public void setModelId {
        modelId = value;
    }

    /**
     * The name of the Relationship
     */
    public String getRelationshipName {
        return this.relationshipName;
    }
    public void setRelationshipName {
        relationshipName = value;
    }

    /**
     * The name of the database foreign key constraint that represents the relationship
     */
    public String getDbForeignKeyName {
        return this.dbForeignKeyName;
    }
    public void setDbForeignKeyName {
        dbForeignKeyName = value;
    }

    /**
     * The name that is used to describe the collection of child entities
     */
    public String getChildCollectionName {
        return this.childCollectionName;
    }
    public void setChildCollectionName {
        childCollectionName = value;
    }

    /**
     * The name of a single item within the collection of child entities
     */
    public String getChildItemName {
        return this.childItemName;
    }
    public void setChildItemName {
        childItemName = value;
    }

    /**
     * The sequence number of the property (of the parent entity) which returns the child entity or the collection of child entities
     */
    public Integer getChildPropertySeq {
        return this.childPropertySeq;
    }
    public void setChildPropertySeq {
        childPropertySeq = value;
    }

    /**
     * The description of the property (of the parent entity) which is used to access the child entity or the collection of child entities
     */
    public String getChildPropertyDescription {
        return this.childPropertyDescription;
    }
    public void setChildPropertyDescription {
        childPropertyDescription = value;
    }

    /**
     * The verb phrase that should appear in statements of the form 'A [parent entity] [VERB PHRASE] [a child entity | a number of child entities]'
     */
    public String getChildVerbPhrase {
        return this.childVerbPhrase;
    }
    public void setChildVerbPhrase {
        childVerbPhrase = value;
    }

    /**
     * The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] [a | a number of] [QUALIFIER] [child entity | child entities]'
     */
    public String getChildQualifier {
        return this.childQualifier;
    }
    public void setChildQualifier {
        childQualifier = value;
    }

    /**
     * The ID of the child Entity
     */
    public Integer getChildEntityId {
        return this.childEntityId;
    }
    public void setChildEntityId {
        childEntityId = value;
    }

    /**
     * The name of the property (of the child entity) which returns the parent entity
     */
    public String getParentPropertyName {
        return this.parentPropertyName;
    }
    public void setParentPropertyName {
        parentPropertyName = value;
    }

    /**
     * The description of the property (of the child entity) which returns the parent entity
     */
    public String getParentPropertyDescription {
        return this.parentPropertyDescription;
    }
    public void setParentPropertyDescription {
        parentPropertyDescription = value;
    }

    /**
     * The sequence number of the property (of the child entity) which returns the parent entity
     */
    public Integer getParentPropertySeq {
        return this.parentPropertySeq;
    }
    public void setParentPropertySeq {
        parentPropertySeq = value;
    }

    /**
     * The verb phrase that should appear in statements of the form 'A [child entity] [VERB PHRASE] a [parent entity]'
     */
    public String getParentVerbPhrase {
        return this.parentVerbPhrase;
    }
    public void setParentVerbPhrase {
        parentVerbPhrase = value;
    }

    /**
     * The qualifier that should appear in statements of the form 'A [child entity] [verb phrase] a [parent entity] (as a [QUALIFIER] [parent entity])'
     */
    public String getParentQualifier {
        return this.parentQualifier;
    }
    public void setParentQualifier {
        parentQualifier = value;
    }

    /**
     * The ID of the parent entity
     */
    public Integer getParentEntityId {
        return this.parentEntityId;
    }
    public void setParentEntityId {
        parentEntityId = value;
    }

    /**
     * The ID of the parent index
     */
    public Integer getParentIndexId {
        return this.parentIndexId;
    }
    public void setParentIndexId {
        parentIndexId = value;
    }

    /**
     * The ID of the Field Family of which fields that reference the Child Entity are a member
     */
    public Integer getChildFieldFamilyId {
        return this.childFieldFamilyId;
    }
    public void setChildFieldFamilyId {
        childFieldFamilyId = value;
    }

    /**
     * The ID of the Field Family of which fields that reference the Parent Entity are a member
     */
    public Integer getParentFieldFamilyId {
        return this.parentFieldFamilyId;
    }
    public void setParentFieldFamilyId {
        parentFieldFamilyId = value;
    }

    /**
     * The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] a [grandparent entity] (as a [QUALIFIER] [grandparent entity])'
     */
    public String getGrandparentQualifier {
        return this.grandparentQualifier;
    }
    public void setGrandparentQualifier {
        grandparentQualifier = value;
    }

    /**
     * The type of relationship to be used within conceptual models
     */
    public String getConceptualRelationshipType {
        return this.conceptualRelationshipType;
    }
    public void setConceptualRelationshipType {
        conceptualRelationshipType = value;
    }

    /**
     * Reflects whether the identifying properties of the parent object should be propagated down the object hierarchy
     */
    public Boolean getIsPropagating {
        return this.isPropagating;
    }
    public void setIsPropagating {
        isPropagating = value;
    }

    /**
     * The minimum permissible number of occurrences of the child Entity
     */
    public Integer getMinOccurrences {
        return this.minOccurrences;
    }
    public void setMinOccurrences {
        minOccurrences = value;
    }

    /**
     * The maximum permissible number of occurrences of the child Entity
     */
    public Integer getMaxOccurrences {
        return this.maxOccurrences;
    }
    public void setMaxOccurrences {
        maxOccurrences = value;
    }

    /**
     * The type of control that should be used when collecting data for this field
     */
    public String getSelectorType {
        return this.selectorType;
    }
    public void setSelectorType {
        selectorType = value;
    }

    /**
     * The detailed manner in which the relationship is expressed within hierarchical structures such as XML documents or JSON documents
     */
    public String getRelationshipType {
        return this.relationshipType;
    }
    public void setRelationshipType {
        relationshipType = value;
    }

    /**
     * Reflects whether an explicit complex xml element should be used to represent the collection as a whole, within XML renditions
     */
    public Boolean getOutputExplicitXmlCollectionElement {
        return this.outputExplicitXmlCollectionElement;
    }
    public void setOutputExplicitXmlCollectionElement {
        outputExplicitXmlCollectionElement = value;
    }

    /**
     * the associated Model object
     * that is referenced using the ModelId property
     */
    public Model getModel {
        return this.model;
    }
    public void setModel {
        model = value;
    }

    /**
     * the Child Entity object
     * that is referenced using the ChildEntityId property
     */
    public Entity getChildEntity {
        return this.childEntity;
    }
    public void setChildEntity {
        childEntity = value;
    }

    /**
     * the Parent Entity object
     * that is referenced using the ParentEntityId property
     */
    public Entity getParentEntity {
        return this.parentEntity;
    }
    public void setParentEntity {
        parentEntity = value;
    }

    /**
     * the Parent Index object
     * that is referenced using the ParentIndexId property
     */
    public Index getParentIndex {
        return this.parentIndex;
    }
    public void setParentIndex {
        parentIndex = value;
    }

    /**
     * the Child FieldFamily object
     * that is referenced using the ChildFieldFamilyId property
     */
    public FieldFamily getChildFieldFamily {
        return this.childFieldFamily;
    }
    public void setChildFieldFamily {
        childFieldFamily = value;
    }

    /**
     * the Parent FieldFamily object
     * that is referenced using the ParentFieldFamilyId property
     */
    public FieldFamily getParentFieldFamily {
        return this.parentFieldFamily;
    }
    public void setParentFieldFamily {
        parentFieldFamily = value;
    }

    /**
     * the set of child RelationshipField objects
     */
    public Set<RelationshipField> getRelationshipFields {
        return this.relationshipField;
    }
    public void setRelationshipFields {
        relationshipField = value;
    }

    /**
     * the set of child LogicalRelationshipField objects
     */
    public Set<LogicalRelationshipField> getLogicalRelationshipFields {
        return this.logicalRelationshipField;
    }
    public void setLogicalRelationshipFields {
        logicalRelationshipField = value;
    }

    /**
     * the set of child LogicalBusinessRelationshipField objects
     */
    public Set<LogicalBusinessRelationshipField> getLogicalBusinessRelationshipFields {
        return this.logicalBusinessRelationshipField;
    }
    public void setLogicalBusinessRelationshipFields {
        logicalBusinessRelationshipField = value;
    }

    /**
     * the set of child BusinessRelationshipField objects
     */
    public Set<BusinessRelationshipField> getBusinessRelationshipFields {
        return this.businessRelationshipField;
    }
    public void setBusinessRelationshipFields {
        businessRelationshipField = value;
    }

    // end of region
}
