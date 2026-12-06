/****************************
 * LogicalRelationshipField.java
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
 * A field that appears within the logical variant of a Relationship in order to support navigation between Entities
 */
@Entity
@Table(name = "LogicalRelationshipField", schema = "dbo")
public class LogicalRelationshipField {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LogicalRelationshipFieldId")
    private Integer logicalRelationshipFieldId;

    @Column(name = "ModelId")
    private Integer modelId;

    @Column(name = "ModelName")
    private String modelName;

    @Column(name = "ChildEntityId")
    private Integer childEntityId;

    @Column(name = "ChildEntityName")
    private String childEntityName;

    @Column(name = "ParentEntityId")
    private Integer parentEntityId;

    @Column(name = "ParentEntityName")
    private String parentEntityName;

    @Column(name = "ParentIndexId")
    private Integer parentIndexId;

    @Column(name = "ParentIndexName")
    private String parentIndexName;

    @Column(name = "RelationshipId")
    private Integer relationshipId;

    @Column(name = "RelationshipName")
    private String relationshipName;

    @Column(name = "DataTypeId")
    private Integer dataTypeId;

    @Column(name = "DataTypeName")
    private String dataTypeName;

    @Column(name = "ChildFieldId")
    private Integer childFieldId;

    @Column(name = "ChildFieldName")
    private String childFieldName;

    @Column(name = "ParentFieldId")
    private Integer parentFieldId;

    @Column(name = "ParentFieldName")
    private String parentFieldName;

    @Column(name = "ParentLogicalIndexFieldId")
    private Integer parentLogicalIndexFieldId;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "RelationshipId")
    private Relationship relationship;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ChildFieldId")
    private Field childField;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ParentLogicalIndexFieldId")
    private LogicalIndexField parentLogicalIndexField;

    // end of region

    // Instance Properties region

    /**
     * The ID of the LogicalRelationshipField
     */
    public Integer getLogicalRelationshipFieldId {
        return this.logicalRelationshipFieldId;
    }
    public void setLogicalRelationshipFieldId {
        logicalRelationshipFieldId = value;
    }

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
     * The ID of the child Field
     */
    public Integer getChildFieldId {
        return this.childFieldId;
    }
    public void setChildFieldId {
        childFieldId = value;
    }

    /**
     * The ID of the Parent LogicalIndexField
     */
    public Integer getParentLogicalIndexFieldId {
        return this.parentLogicalIndexFieldId;
    }
    public void setParentLogicalIndexFieldId {
        parentLogicalIndexFieldId = value;
    }

    /**
     * the associated Relationship object
     * that is referenced using the RelationshipId property
     */
    public Relationship getRelationship {
        return this.relationship;
    }
    public void setRelationship {
        relationship = value;
    }

    /**
     * the Child Field object
     * that is referenced using the ChildFieldId property
     */
    public Field getChildField {
        return this.childField;
    }
    public void setChildField {
        childField = value;
    }

    /**
     * the Parent LogicalIndexField object
     * that is referenced using the ParentLogicalIndexFieldId property
     */
    public LogicalIndexField getParentLogicalIndexField {
        return this.parentLogicalIndexField;
    }
    public void setParentLogicalIndexField {
        parentLogicalIndexField = value;
    }

    // end of region
}
