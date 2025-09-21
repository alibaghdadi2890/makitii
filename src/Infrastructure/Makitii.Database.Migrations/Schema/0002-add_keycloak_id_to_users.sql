-- Add Keycloak ID to users table for IAM integration
-- PostgreSQL Database Schema Update

-- Add KeycloakId column to users table
ALTER TABLE users ADD COLUMN keycloak_id VARCHAR(255);

-- Create unique index on keycloak_id for fast lookups
CREATE UNIQUE INDEX idx_users_keycloak_id ON users(keycloak_id) WHERE keycloak_id IS NOT NULL AND NOT is_deleted;

-- Remove password_hash column since authentication is handled by Keycloak
ALTER TABLE users DROP COLUMN password_hash;