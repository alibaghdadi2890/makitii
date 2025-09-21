-- Add user deactivation fields
-- PostgreSQL Database Schema Update

-- Add deactivation tracking fields to users table
ALTER TABLE users ADD COLUMN deactivated_at TIMESTAMP;
ALTER TABLE users ADD COLUMN deactivated_by VARCHAR(255);
ALTER TABLE users ADD COLUMN deactivation_reason TEXT;

-- Add indexes for performance on admin queries
CREATE INDEX idx_users_deactivated_at ON users(deactivated_at) WHERE deactivated_at IS NOT NULL;
CREATE INDEX idx_users_deactivated_by ON users(deactivated_by) WHERE deactivated_by IS NOT NULL;
CREATE INDEX idx_users_is_active ON users(is_active);

-- Add composite index for admin filtering
CREATE INDEX idx_users_admin_filters ON users(is_active, role, created_at);