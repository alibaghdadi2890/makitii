-- Add organizations support to Makitii platform
-- PostgreSQL Database Schema Migration

-- Organizations table
CREATE TABLE organizations (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(255) NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    contact_phone VARCHAR(20) NOT NULL DEFAULT '',
    logo_url VARCHAR(500),
    status INTEGER NOT NULL DEFAULT 0, -- 0=Draft, 1=PendingApproval, 2=Active, 3=Suspended, 4=Inactive
    website VARCHAR(500),
    address TEXT,
    city VARCHAR(100),
    country VARCHAR(100),
    contact_email VARCHAR(255),
    approved_at TIMESTAMP,
    approved_by VARCHAR(255),
    suspended_at TIMESTAMP,
    suspended_by VARCHAR(255),
    suspension_reason TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255)
);

-- Organization requests table
CREATE TABLE organization_requests (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id UUID NOT NULL,
    organization_name VARCHAR(255) NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    contact_phone VARCHAR(20) NOT NULL DEFAULT '',
    status INTEGER NOT NULL DEFAULT 0, -- 0=Pending, 1=Approved, 2=Rejected
    comments TEXT,
    reviewed_at TIMESTAMP,
    reviewed_by VARCHAR(255),
    rejection_reason TEXT,
    approved_organization_id UUID,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (approved_organization_id) REFERENCES organizations(id) ON DELETE SET NULL
);

-- Organization members table
CREATE TABLE organization_members (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    organization_id UUID NOT NULL,
    user_id UUID NOT NULL,
    role INTEGER NOT NULL DEFAULT 0, -- 0=Member, 1=Admin, 2=Owner
    joined_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    invited_by VARCHAR(255),
    invited_at TIMESTAMP,
    is_active BOOLEAN NOT NULL DEFAULT true,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (organization_id) REFERENCES organizations(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    UNIQUE(organization_id, user_id) -- One membership per user per organization
);

-- Add organization_id column to ads table
ALTER TABLE ads ADD COLUMN organization_id UUID;
ALTER TABLE ads ADD CONSTRAINT fk_ads_organization_id 
    FOREIGN KEY (organization_id) REFERENCES organizations(id) ON DELETE SET NULL;

-- Indexes for performance
CREATE INDEX idx_organizations_name ON organizations(name) WHERE NOT is_deleted;
CREATE INDEX idx_organizations_status ON organizations(status) WHERE NOT is_deleted;
CREATE INDEX idx_organizations_city ON organizations(city) WHERE NOT is_deleted;
CREATE INDEX idx_organizations_country ON organizations(country) WHERE NOT is_deleted;
CREATE INDEX idx_organizations_created_at ON organizations(created_at) WHERE NOT is_deleted;

CREATE INDEX idx_organization_requests_user_id ON organization_requests(user_id) WHERE NOT is_deleted;
CREATE INDEX idx_organization_requests_status ON organization_requests(status) WHERE NOT is_deleted;
CREATE INDEX idx_organization_requests_created_at ON organization_requests(created_at) WHERE NOT is_deleted;

CREATE INDEX idx_organization_members_organization_id ON organization_members(organization_id) WHERE NOT is_deleted;
CREATE INDEX idx_organization_members_user_id ON organization_members(user_id) WHERE NOT is_deleted;
CREATE INDEX idx_organization_members_role ON organization_members(role) WHERE NOT is_deleted;
CREATE INDEX idx_organization_members_is_active ON organization_members(is_active) WHERE NOT is_deleted;

CREATE INDEX idx_ads_organization_id ON ads(organization_id) WHERE NOT is_deleted;

-- Full-text search indexes
CREATE INDEX idx_organizations_name_description ON organizations 
    USING gin(to_tsvector('english', name || ' ' || COALESCE(description, ''))) 
    WHERE NOT is_deleted;

-- Constraints to ensure data integrity
-- Ensure only one owner per organization
ALTER TABLE organization_members ADD CONSTRAINT chk_one_owner_per_organization 
    EXCLUDE USING btree (organization_id WITH =) 
    WHERE (role = 2 AND is_active = true AND NOT is_deleted);

-- Ensure organization has at least one active member
-- Note: This constraint is enforced at application level to avoid circular dependency issues

-- Trigger to automatically update updated_at timestamps for new tables
CREATE TRIGGER update_organizations_updated_at 
    BEFORE UPDATE ON organizations 
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_organization_requests_updated_at 
    BEFORE UPDATE ON organization_requests 
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_organization_members_updated_at 
    BEFORE UPDATE ON organization_members 
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();