/****************************
 * Entity.java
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
 * A class with a set of properties that makes it suitable to represent a particular class of real-world object
 */
@Entity
@Table(name = "Entity", schema = "dbo")
public class Entity {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "DbSchemaName")
    private String dbSchemaName;

    @Column(name = "DbTableName")
    private String dbTableName;

    @Column(name = "EntityDescription")
    private String entityDescription;

    @Column(name = "IsCollectionItem")
    private Boolean isCollectionItem;

    @Column(name = "ToStringExpression")
    private String toStringExpression;

    @Column(name = "IsCreatable")
    private Boolean isCreatable;

    @Column(name = "IsUpdatable")
    private Boolean isUpdatable;

    @Column(name = "IsDeletable")
    private Boolean isDeletable;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ModelId")
    private Model model;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<EntityIncludePath> includes;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<FieldFamily> fieldFamilies;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<SubType> subTypes;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<Field> fields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<Index> indexes;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<Relationship> parentRelationships;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="entity")
    private Set<Relationship> childRelationships;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Entity
     */
    public Integer getEntityId {
        return this.entityId;
    }
    public void setEntityId {
        entityId = value;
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
     * The name of the Entity
     */
    public String getEntityName {
        return this.entityName;
    }
    public void setEntityName {
        entityName = value;
    }

    /**
     * The name of the database schema
     */
    public String getDbSchemaName {
        return this.dbSchemaName;
    }
    public void setDbSchemaName {
        dbSchemaName = value;
    }

    /**
     * The name of the database table
     */
    public String getDbTableName {
        return this.dbTableName;
    }
    public void setDbTableName {
        dbTableName = value;
    }

    /**
     * The definition that describes one instance of the entity, typically starting with one of the words 'A', 'An' or 'Reflects'
     */
    public String getEntityDescription {
        return this.entityDescription;
    }
    public void setEntityDescription {
        entityDescription = value;
    }

    /**
     * Reflects whether the entity represents a object within a collection of objects
     */
    public Boolean getIsCollectionItem {
        return this.isCollectionItem;
    }
    public void setIsCollectionItem {
        isCollectionItem = value;
    }

    /**
     * The .NET expression that should be used to derive a string represenatation of the entity, optionally involving the string {x.} as a placeholder for the entity itself
     */
    public String getToStringExpression {
        return this.toStringExpression;
    }
    public void setToStringExpression {
        toStringExpression = value;
    }

    /**
     * Reflects whether instances of the entity can be created by end users
     */
    public Boolean getIsCreatable {
        return this.isCreatable;
    }
    public void setIsCreatable {
        isCreatable = value;
    }

    /**
     * Reflects whether instances of the item can be updated by end users
     */
    public Boolean getIsUpdatable {
        return this.isUpdatable;
    }
    public void setIsUpdatable {
        isUpdatable = value;
    }

    /**
     * Reflects whether instances of the entity can be deleted by end users
     */
    public Boolean getIsDeletable {
        return this.isDeletable;
    }
    public void setIsDeletable {
        isDeletable = value;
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
     * the set of child EntityIncludePath objects
     */
    public Set<EntityIncludePath> getIncludes {
        return this.entityIncludePath;
    }
    public void setIncludes {
        entityIncludePath = value;
    }

    /**
     * the set of child FieldFamily objects
     */
    public Set<FieldFamily> getFieldFamilies {
        return this.fieldFamily;
    }
    public void setFieldFamilies {
        fieldFamily = value;
    }

    /**
     * the set of child SubType objects
     */
    public Set<SubType> getSubTypes {
        return this.subType;
    }
    public void setSubTypes {
        subType = value;
    }

    /**
     * the set of child Field objects
     */
    public Set<Field> getFields {
        return this.field;
    }
    public void setFields {
        field = value;
    }

    /**
     * the set of child Index objects
     */
    public Set<Index> getIndexes {
        return this.index;
    }
    public void setIndexes {
        index = value;
    }

    /**
     * the set of Parent Relationship objects
     */
    public Set<Relationship> getParentRelationships {
        return this.relationship;
    }
    public void setParentRelationships {
        relationship = value;
    }

    /**
     * the set of Child Relationship objects
     */
    public Set<Relationship> getChildRelationships {
        return this.relationship;
    }
    public void setChildRelationships {
        relationship = value;
    }

    // end of region
}
