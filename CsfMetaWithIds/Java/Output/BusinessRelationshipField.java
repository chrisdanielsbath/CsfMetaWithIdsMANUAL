/****************************
 * BusinessRelationshipField.java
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
 * A field that appears within the business variant of a Relationship in order to support navigation between Entities
 */
@Entity
@Table(name = "BusinessRelationshipField", schema = "dbo")
public class BusinessRelationshipField {

    // Instance Variables region

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "BusinessRelationshipFieldId")
    private Integer businessRelationshipFieldId;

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

    @Column(name = "ParentBusinessIndexFieldId")
    private Integer parentBusinessIndexFieldId;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "RelationshipId")
    private Relationship relationship;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ChildFieldId")
    private Field childField;

    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name = "ParentBusinessIndexFieldId")
    private BusinessIndexField parentBusinessIndexField;

    // end of region

    // Instance Properties region

    /**
     * The ID of the BusinessRelationshipField
     */
    public Integer getBusinessRelationshipFieldId {
        return this.businessRelationshipFieldId;
    }
    public void setBusinessRelationshipFieldId {
        businessRelationshipFieldId = value;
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
     * The ID of the Parent BusinessIndexField
     */
    public Integer getParentBusinessIndexFieldId {
        return this.parentBusinessIndexFieldId;
    }
    public void setParentBusinessIndexFieldId {
        parentBusinessIndexFieldId = value;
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
     * the Parent BusinessIndexField object
     * that is referenced using the ParentBusinessIndexFieldId property
     */
    public BusinessIndexField getParentBusinessIndexField {
        return this.parentBusinessIndexField;
    }
    public void setParentBusinessIndexField {
        parentBusinessIndexField = value;
    }

    // end of region
}
