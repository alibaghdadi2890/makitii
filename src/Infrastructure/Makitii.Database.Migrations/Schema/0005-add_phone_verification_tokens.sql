-- Add phone verification tokens table
-- PostgreSQL Database Schema Update

-- Phone verification tokens table
CREATE TABLE user_phone_verification_tokens (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id UUID,
    phone_number VARCHAR(20) NOT NULL,
    verification_code VARCHAR(10) NOT NULL,
    expires_at TIMESTAMP NOT NULL,
    verified_at TIMESTAMP,
    is_verified BOOLEAN NOT NULL DEFAULT false,
    attempts INTEGER NOT NULL DEFAULT 0,
    max_attempts INTEGER NOT NULL DEFAULT 3,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Add unique constraint to ensure one active verification per phone number
CREATE UNIQUE INDEX idx_phone_verification_active 
ON user_phone_verification_tokens(phone_number) 
WHERE is_verified = false;

-- Indexes for performance
CREATE INDEX idx_phone_verification_tokens_user_id ON user_phone_verification_tokens(user_id);
CREATE INDEX idx_phone_verification_tokens_phone ON user_phone_verification_tokens(phone_number);
CREATE INDEX idx_phone_verification_tokens_code ON user_phone_verification_tokens(verification_code);
CREATE INDEX idx_phone_verification_tokens_expires_at ON user_phone_verification_tokens(expires_at);

-- Add unique constraint for phone numbers in users table
ALTER TABLE users ADD CONSTRAINT unique_phone_number UNIQUE(phone_number);

-- Add index for phone number lookups
CREATE INDEX idx_users_phone_number ON users(phone_number) WHERE phone_number IS NOT NULL;