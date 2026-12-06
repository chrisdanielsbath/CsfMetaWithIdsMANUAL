/****************************
 * Index.java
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
 * An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
 */
@Entity
@Table(name = "Index", schema = "dbo")
public class Index {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "IndexId")
    private Integer indexId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "EntityId")
    private Integer entityId;

    @Column(name = "EntityName")
    private String entityName;

    @Column(name = "IndexName")
    private String indexName;

    @Column(name = "DbIndexName")
    private String dbIndexName;

    @Column(name = "IndexType")
    private String indexType;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "EntityId")
    private Entity entity;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="index")
    private Set<IndexField> indexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="index")
    private Set<LogicalIndexField> logicalIndexFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="index")
    private Set<LogicalBusinessIndexField> logicalBusinessFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="index")
    private Set<BusinessIndexField> businessFields;

    @OneToMany(fetch=FetchType.LAZY, mappedBy="index")
    private Set<Relationship> childRelationships;

    // end of region

    // Instance Properties region

    /**
     * The ID of the Index
     */
    public Integer getIndexId {
        return this.indexId;
    }
    public void setIndexId {
        indexId = value;
    }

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
     * The name of the index
     */
    public String getIndexName {
        return this.indexName;
    }
    public void setIndexName {
        indexName = value;
    }

    /**
     * The name of the database index
     */
    public String getDbIndexName {
        return this.dbIndexName;
    }
    public void setDbIndexName {
        dbIndexName = value;
    }

    /**
     * The type of index
     */
    public String getIndexType {
        return this.indexType;
    }
    public void setIndexType {
        indexType = value;
    }

    /**
     * the associated Entity object
     * that is referenced using the EntityId property
     */
    public Entity getEntity {
        return this.entity;
    }
    public void setEntity {
        entity = value;
    }

    /**
     * the set of child IndexField objects
     */
    public Set<IndexField> getIndexFields {
        return this.indexField;
    }
    public void setIndexFields {
        indexField = value;
    }

    /**
     * the set of child LogicalIndexField objects
     */
    public Set<LogicalIndexField> getLogicalIndexFields {
        return this.logicalIndexField;
    }
    public void setLogicalIndexFields {
        logicalIndexField = value;
    }

    /**
     * the set of child LogicalBusinessIndexField objects
     */
    public Set<LogicalBusinessIndexField> getLogicalBusinessFields {
        return this.logicalBusinessIndexField;
    }
    public void setLogicalBusinessFields {
        logicalBusinessIndexField = value;
    }

    /**
     * the set of child BusinessIndexField objects
     */
    public Set<BusinessIndexField> getBusinessFields {
        return this.businessIndexField;
    }
    public void setBusinessFields {
        businessIndexField = value;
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
