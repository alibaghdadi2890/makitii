-- Anonymous tracking system for user behavior analysis
-- PostgreSQL Database Schema

-- Anonymous sessions table
CREATE TABLE anonymous_sessions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    session_token VARCHAR(255) NOT NULL UNIQUE,
    ip_address VARCHAR(45), -- Support both IPv4 and IPv6
    user_agent TEXT,
    country VARCHAR(100),
    city VARCHAR(100),
    region VARCHAR(100),
    last_activity_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    expires_at TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'anonymous_system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255)
);

-- Create index for session token lookups
CREATE INDEX idx_anonymous_sessions_token ON anonymous_sessions(session_token);
CREATE INDEX idx_anonymous_sessions_expires_at ON anonymous_sessions(expires_at);
CREATE INDEX idx_anonymous_sessions_last_activity ON anonymous_sessions(last_activity_at);
CREATE INDEX idx_anonymous_sessions_country ON anonymous_sessions(country);

-- Anonymous activities table - tracks user interactions
CREATE TABLE anonymous_activities (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    anonymous_session_id UUID NOT NULL,
    activity_type INTEGER NOT NULL, -- 1=AdView, 2=AdClick, 3=SearchQuery, 4=CategoryBrowse, 5=FilterApplied, etc.
    ad_id UUID,
    category_id UUID,
    search_query VARCHAR(500),
    search_filters JSONB, -- Store filter data as JSON
    dwell_time_seconds INTEGER,
    referrer_url VARCHAR(1000),
    page_url VARCHAR(1000),
    additional_data JSONB, -- Store additional tracking data as JSON
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'anonymous_system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    
    CONSTRAINT fk_anonymous_activities_session 
        FOREIGN KEY (anonymous_session_id) REFERENCES anonymous_sessions(id) ON DELETE CASCADE,
    CONSTRAINT fk_anonymous_activities_ad 
        FOREIGN KEY (ad_id) REFERENCES ads(id) ON DELETE SET NULL,
    CONSTRAINT fk_anonymous_activities_category 
        FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE SET NULL
);

-- Create indexes for performance
CREATE INDEX idx_anonymous_activities_session_id ON anonymous_activities(anonymous_session_id);
CREATE INDEX idx_anonymous_activities_type ON anonymous_activities(activity_type);
CREATE INDEX idx_anonymous_activities_ad_id ON anonymous_activities(ad_id);
CREATE INDEX idx_anonymous_activities_category_id ON anonymous_activities(category_id);
CREATE INDEX idx_anonymous_activities_created_at ON anonymous_activities(created_at);
CREATE INDEX idx_anonymous_activities_search_query ON anonymous_activities USING gin(to_tsvector('english', search_query));

-- Anonymous interests table - tracks user category preferences
CREATE TABLE anonymous_interests (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    anonymous_session_id UUID NOT NULL,
    category_id UUID NOT NULL,
    interaction_count INTEGER NOT NULL DEFAULT 1,
    interest_score DECIMAL(10,4) NOT NULL DEFAULT 1.0,
    last_interaction_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP,
    created_by VARCHAR(255) NOT NULL DEFAULT 'anonymous_system',
    updated_by VARCHAR(255),
    is_deleted BOOLEAN NOT NULL DEFAULT false,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(255),
    
    CONSTRAINT fk_anonymous_interests_session 
        FOREIGN KEY (anonymous_session_id) REFERENCES anonymous_sessions(id) ON DELETE CASCADE,
    CONSTRAINT fk_anonymous_interests_category 
        FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE CASCADE,
    CONSTRAINT unique_session_category 
        UNIQUE (anonymous_session_id, category_id)
);

-- Create indexes for performance
CREATE INDEX idx_anonymous_interests_session_id ON anonymous_interests(anonymous_session_id);
CREATE INDEX idx_anonymous_interests_category_id ON anonymous_interests(category_id);
CREATE INDEX idx_anonymous_interests_score ON anonymous_interests(interest_score DESC);
CREATE INDEX idx_anonymous_interests_last_interaction ON anonymous_interests(last_interaction_at);

-- Add comments for documentation
COMMENT ON TABLE anonymous_sessions IS 'Stores anonymous user sessions for tracking behavior without requiring registration';
COMMENT ON TABLE anonymous_activities IS 'Tracks anonymous user activities like ad views, searches, and category browsing';
COMMENT ON TABLE anonymous_interests IS 'Calculates and stores user interest scores based on their activity patterns';

COMMENT ON COLUMN anonymous_activities.activity_type IS 'Activity type enum: 1=AdView, 2=AdClick, 3=SearchQuery, 4=CategoryBrowse, 5=FilterApplied, 6=AdContactView, 7=AdImageView, 8=AdShare, 9=PageVisit, 10=SimilarAdsView';
COMMENT ON COLUMN anonymous_activities.search_filters IS 'JSON object containing search filters applied by the user';
COMMENT ON COLUMN anonymous_activities.additional_data IS 'JSON object for storing additional context-specific tracking data';
COMMENT ON COLUMN anonymous_interests.interest_score IS 'Calculated score representing user interest in a category, higher values indicate stronger interest';