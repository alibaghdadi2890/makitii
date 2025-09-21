-- Initial schema for Makitii Classified Ads platform
-- PostgreSQL Database Schema

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Users table
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    email VARCHAR(255) NOT NULL UNIQUE,
    password_hash VARCHAR(500) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    phone_number VARCHAR(20),
    role INTEGER NOT NULL DEFAULT 0, -- 0=User, 1=Admin, 2=SuperAdmin
    is_email_confirmed BOOLEAN NOT NULL DEFAULT false,
    email_confirmed_at TIMESTAMP,
    is_phone_confirmed BOOLEAN NOT NULL DEFAULT false,
    phone_confirmed_at TIMESTAMP,
    last_login_at TIMESTAMP,
    profile_image_url VARCHAR(500),
    bio TEXT,
    city VARCHAR(100),
    country VARCHAR(100),
    is_active BOOLEAN NOT NULL DEFAULT true,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255)
);

-- Categories table (hierarchical structure)
CREATE TABLE categories (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(255) NOT NULL,
    description TEXT,
    slug VARCHAR(255) NOT NULL UNIQUE,
    icon_url VARCHAR(500),
    image_url VARCHAR(500),
    display_order INTEGER NOT NULL DEFAULT 0,
    is_active BOOLEAN NOT NULL DEFAULT true,
    is_featured BOOLEAN NOT NULL DEFAULT false,
    parent_category_id UUID,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (parent_category_id) REFERENCES categories(id) ON DELETE SET NULL
);

-- Category properties (dynamic fields per category)
CREATE TABLE category_properties (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    category_id UUID NOT NULL,
    name VARCHAR(100) NOT NULL,
    display_name VARCHAR(255) NOT NULL,
    description TEXT,
    property_type INTEGER NOT NULL, -- 0=Text, 1=Number, 2=Boolean, 3=Date, 4=Dropdown, 5=MultiSelect, 6=Currency, 7=Email, 8=Phone, 9=Url
    is_required BOOLEAN NOT NULL DEFAULT false,
    is_searchable BOOLEAN NOT NULL DEFAULT false,
    is_filterable BOOLEAN NOT NULL DEFAULT false,
    display_order INTEGER NOT NULL DEFAULT 0,
    default_value TEXT,
    validation_rules TEXT,
    options TEXT, -- JSON array for dropdown/multiselect options
    min_length INTEGER,
    max_length INTEGER,
    min_value DECIMAL(18,2),
    max_value DECIMAL(18,2),
    placeholder VARCHAR(255),
    help_text TEXT,
    is_active BOOLEAN NOT NULL DEFAULT true,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE CASCADE
);

-- Ads table
CREATE TABLE ads (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    title VARCHAR(500) NOT NULL,
    description TEXT NOT NULL,
    price DECIMAL(18,2),
    currency VARCHAR(3) DEFAULT 'USD',
    is_price_negotiable BOOLEAN NOT NULL DEFAULT false,
    status INTEGER NOT NULL DEFAULT 0, -- 0=Draft, 1=PendingApproval, 2=Approved, 3=Rejected, 4=Expired, 5=Sold
    published_at TIMESTAMP,
    expires_at TIMESTAMP,
    views_count INTEGER NOT NULL DEFAULT 0,
    contact_phone VARCHAR(20),
    contact_email VARCHAR(255),
    location VARCHAR(255),
    city VARCHAR(100),
    country VARCHAR(100),
    latitude DECIMAL(10,8),
    longitude DECIMAL(11,8),
    is_featured BOOLEAN NOT NULL DEFAULT false,
    featured_until TIMESTAMP,
    is_urgent BOOLEAN NOT NULL DEFAULT false,
    urgent_until TIMESTAMP,
    rejection_reason TEXT,
    rejected_at TIMESTAMP,
    rejected_by VARCHAR(255),
    approved_at TIMESTAMP,
    approved_by VARCHAR(255),
    tags TEXT, -- Comma-separated tags
    slug VARCHAR(500) NOT NULL,
    user_id UUID NOT NULL,
    category_id UUID NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE RESTRICT
);

-- Ad properties (dynamic property values)
CREATE TABLE ad_properties (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    ad_id UUID NOT NULL,
    category_property_id UUID NOT NULL,
    value TEXT NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (ad_id) REFERENCES ads(id) ON DELETE CASCADE,
    FOREIGN KEY (category_property_id) REFERENCES category_properties(id) ON DELETE CASCADE,
    UNIQUE(ad_id, category_property_id)
);

-- Ad images table
CREATE TABLE ad_images (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    ad_id UUID NOT NULL,
    file_name VARCHAR(255) NOT NULL,
    original_file_name VARCHAR(255) NOT NULL,
    image_url VARCHAR(500) NOT NULL,
    thumbnail_url VARCHAR(500),
    file_size BIGINT NOT NULL,
    content_type VARCHAR(100) NOT NULL,
    display_order INTEGER NOT NULL DEFAULT 0,
    is_primary BOOLEAN NOT NULL DEFAULT false,
    width INTEGER,
    height INTEGER,
    alt_text VARCHAR(255),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    FOREIGN KEY (ad_id) REFERENCES ads(id) ON DELETE CASCADE
);

-- Indexes for performance
CREATE INDEX idx_users_email ON users(email) WHERE NOT is_deleted;
CREATE INDEX idx_users_role ON users(role) WHERE NOT is_deleted;
CREATE INDEX idx_users_is_active ON users(is_active) WHERE NOT is_deleted;

CREATE INDEX idx_categories_slug ON categories(slug) WHERE NOT is_deleted;
CREATE INDEX idx_categories_parent_id ON categories(parent_category_id) WHERE NOT is_deleted;
CREATE INDEX idx_categories_is_active ON categories(is_active) WHERE NOT is_deleted;
CREATE INDEX idx_categories_is_featured ON categories(is_featured) WHERE NOT is_deleted;
CREATE INDEX idx_categories_display_order ON categories(display_order) WHERE NOT is_deleted;

CREATE INDEX idx_category_properties_category_id ON category_properties(category_id) WHERE NOT is_deleted;
CREATE INDEX idx_category_properties_is_active ON category_properties(is_active) WHERE NOT is_deleted;
CREATE INDEX idx_category_properties_display_order ON category_properties(display_order) WHERE NOT is_deleted;

CREATE INDEX idx_ads_user_id ON ads(user_id) WHERE NOT is_deleted;
CREATE INDEX idx_ads_category_id ON ads(category_id) WHERE NOT is_deleted;
CREATE INDEX idx_ads_status ON ads(status) WHERE NOT is_deleted;
CREATE INDEX idx_ads_published_at ON ads(published_at) WHERE NOT is_deleted;
CREATE INDEX idx_ads_expires_at ON ads(expires_at) WHERE NOT is_deleted;
CREATE INDEX idx_ads_is_featured ON ads(is_featured) WHERE NOT is_deleted;
CREATE INDEX idx_ads_is_urgent ON ads(is_urgent) WHERE NOT is_deleted;
CREATE INDEX idx_ads_city ON ads(city) WHERE NOT is_deleted;
CREATE INDEX idx_ads_country ON ads(country) WHERE NOT is_deleted;
CREATE INDEX idx_ads_price ON ads(price) WHERE NOT is_deleted;
CREATE INDEX idx_ads_location ON ads(latitude, longitude) WHERE NOT is_deleted;
CREATE INDEX idx_ads_slug ON ads(slug) WHERE NOT is_deleted;

CREATE INDEX idx_ad_properties_ad_id ON ad_properties(ad_id) WHERE NOT is_deleted;
CREATE INDEX idx_ad_properties_category_property_id ON ad_properties(category_property_id) WHERE NOT is_deleted;

CREATE INDEX idx_ad_images_ad_id ON ad_images(ad_id) WHERE NOT is_deleted;
CREATE INDEX idx_ad_images_is_primary ON ad_images(is_primary) WHERE NOT is_deleted;
CREATE INDEX idx_ad_images_display_order ON ad_images(display_order) WHERE NOT is_deleted;

-- Full-text search indexes
CREATE INDEX idx_ads_title_description ON ads USING gin(to_tsvector('english', title || ' ' || description)) WHERE NOT is_deleted;
CREATE INDEX idx_categories_name_description ON categories USING gin(to_tsvector('english', name || ' ' || COALESCE(description, ''))) WHERE NOT is_deleted;

-- Constraints to ensure data integrity
ALTER TABLE ad_images ADD CONSTRAINT chk_one_primary_per_ad 
    EXCLUDE USING btree (ad_id WITH =) WHERE (is_primary = true AND NOT is_deleted);

-- Trigger to automatically update updated_at timestamps
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER update_users_updated_at BEFORE UPDATE ON users FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_categories_updated_at BEFORE UPDATE ON categories FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_category_properties_updated_at BEFORE UPDATE ON category_properties FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_ads_updated_at BEFORE UPDATE ON ads FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_ad_properties_updated_at BEFORE UPDATE ON ad_properties FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
CREATE TRIGGER update_ad_images_updated_at BEFORE UPDATE ON ad_images FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();