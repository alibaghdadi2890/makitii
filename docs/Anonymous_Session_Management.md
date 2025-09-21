# Anonymous Session Management Documentation

This document provides comprehensive details on how anonymous sessions work in the Makitii platform, including creation flow, data management, and frontend integration requirements.

## 🔄 Anonymous Session Creation & Management Flow

### **Step 1: Frontend Session Check**
When a user first visits the website:
1. Frontend checks `localStorage` for existing session token
2. If found, validates session with backend (optional health check)
3. If not found or expired, proceeds to create new session

### **Step 2: Session Creation Request**
Frontend makes POST request to `/api/anonymous-tracking/session` with optional data:

**Frontend Data to Send:**
```json
{
  "country": "US",           // Optional: From geolocation API
  "city": "New York",        // Optional: From geolocation API  
  "region": "NY",            // Optional: From geolocation API
  "expiryHours": 168         // Optional: Default 7 days (168 hours)
}
```

**Auto-Enriched by Backend:**
- `ipAddress` - Extracted from connection
- `userAgent` - Extracted from request headers
- Session token generation (UUID-based)
- Timestamps and expiration calculation

### **Step 3: Backend Session Creation Process**
1. **Generate unique session token**: `anon_{guid}_{timestamp}`
2. **Create database record** with all session data
3. **Set expiration date** (default 7 days, configurable)
4. **Return session details** to frontend

### **Step 4: Frontend Session Storage**
Frontend receives and stores in `localStorage`:
```json
{
  "sessionToken": "anon_abc123def456_1699123456789",
  "createdAt": "2024-01-15T10:30:00Z",
  "expiresAt": "2024-01-22T10:30:00Z",
  "country": "US",
  "city": "New York"
}
```

## 📊 Data Storage Breakdown

### **Backend Database Storage** (PostgreSQL)
```sql
anonymous_sessions table:
- id (UUID, Primary Key)
- session_token (VARCHAR(255), Unique)
- ip_address (VARCHAR(45)) 
- user_agent (TEXT)
- country (VARCHAR(100))
- city (VARCHAR(100)) 
- region (VARCHAR(100))
- last_activity_at (TIMESTAMP)
- expires_at (TIMESTAMP)
- created_at (TIMESTAMP)
- updated_at (TIMESTAMP)
- created_by (VARCHAR(255))
- updated_by (VARCHAR(255))
- is_deleted (BOOLEAN)
- deleted_at (TIMESTAMP)
- deleted_by (VARCHAR(255))
```

### **Frontend Local Storage** (Browser)
```javascript
// Key: 'makitii_anonymous_session'
{
  sessionToken: "anon_abc123...",
  createdAt: "ISO_TIMESTAMP",
  expiresAt: "ISO_TIMESTAMP", 
  country: "country_code",
  city: "city_name",
  lastActivity: "ISO_TIMESTAMP"
}
```

## 🔄 Session Lifecycle Management

### **Session Validation Flow**
1. **On every page load**: Check localStorage for session token
2. **Before tracking**: Validate session hasn't expired locally
3. **Periodic validation**: Optional backend health check every 30 minutes
4. **Auto-renewal**: Extend session when user is active

### **Session Update Triggers**
- **Activity tracking**: Updates `last_activity_at` automatically
- **Location changes**: Update location data if user travels
- **Session extension**: Extend expiry when user is engaged

### **Session Expiration Handling**
1. **Frontend check**: Compare current time with `expiresAt`
2. **Backend validation**: Server validates on each request
3. **Auto-cleanup**: Background service removes expired sessions
4. **Graceful degradation**: App works without session (reduced features)

## 📱 Frontend Integration Requirements

### **Data Collection Points**
Frontend should collect session token for:
- **Ad views**: Include in track-view requests
- **Search queries**: Include in search tracking
- **Category browsing**: Include in browse requests
- **Filter applications**: Include in filter tracking

### **Location Data Collection**
```javascript
// Optional: Get user location for better recommendations
if (navigator.geolocation) {
  navigator.geolocation.getCurrentPosition(position => {
    const locationData = {
      country: getCountryFromCoordinates(position.coords),
      city: getCityFromCoordinates(position.coords),
      region: getRegionFromCoordinates(position.coords)
    };
    // Include in session creation or update
  });
}
```

### **Session Management Utils**
Frontend needs utilities for:
- **Session creation**: Create new anonymous session
- **Session validation**: Check if session is valid/expired
- **Session cleanup**: Remove expired sessions from localStorage
- **Session renewal**: Extend session lifetime
- **Activity tracking**: Include session token in all tracking calls

## 🔒 Privacy & Security Considerations

### **Data Minimization**
- **No PII collection**: No names, emails, or identifying information
- **IP anonymization**: Store only for geo-targeting, not tracking
- **Configurable retention**: Default 7 days, maximum 1 year
- **Automatic cleanup**: Expired sessions automatically deleted

### **User Control**
- **Opt-out capability**: Users can delete session data
- **Session reset**: Users can generate new session tokens
- **Data export**: Users can see their tracked data
- **Clear storage**: Frontend can clear all tracking data

### **Security Measures**
- **Token uniqueness**: UUID-based tokens prevent collisions
- **Expiration enforcement**: Both frontend and backend validate expiry
- **Rate limiting**: Prevent session creation abuse
- **No cross-session tracking**: Each session is independent

## 🚀 Implementation Benefits

### **For Users**
- **No registration required**: Immediate personalized experience
- **Privacy preserved**: Anonymous tracking with no PII
- **Cross-device flexibility**: New session per device/browser
- **Performance**: Local storage for fast session access

### **For Business**
- **Rich analytics**: User behavior insights without privacy concerns
- **Personalization**: Recommendation engine without user accounts
- **Scalability**: Lightweight session management
- **Compliance**: GDPR-friendly anonymous tracking

### **For Developers**
- **Simple integration**: Easy frontend implementation
- **Flexible configuration**: Adjustable session parameters
- **Robust error handling**: Graceful degradation when sessions fail
- **Testing friendly**: Easy to create test sessions

## 📋 API Endpoints Summary

### **Session Management**
- `POST /api/anonymous-tracking/session` - Create new anonymous session
- `GET /api/anonymous-tracking/session/{sessionToken}` - Get session details

### **Activity Tracking**
- `POST /api/ads/{id}/track-view` - Track ad view with session data
- `POST /api/anonymous-tracking/search` - Track search query
- `POST /api/categories/{id}/browse` - Track category browsing
- `POST /api/anonymous-tracking/filter-apply` - Track filter application

### **Interest Management**
- `GET /api/interests/profile/{sessionToken}` - Get user interest profile
- `POST /api/interests/update` - Update category interest score
- `GET /api/interests/top/{sessionToken}` - Get top interests
- `GET /api/interests/affinity/{sessionToken}` - Get category affinity scores

### **Analytics**
- `GET /api/anonymous-tracking/analytics/{sessionToken}` - Get search analytics
- `GET /api/anonymous-tracking/activity/{sessionToken}` - Get activity summary
- `GET /api/anonymous-tracking/popular-searches` - Get trending searches

## 🔧 Configuration Options

### **Session Configuration**
- Default expiry: 7 days (configurable)
- Maximum expiry: 1 year
- Cleanup frequency: Daily background job
- Activity tracking: Automatic on all interactions

### **Data Retention**
- Sessions: 7 days default, configurable
- Activities: 90 days retention
- Interests: 180 days retention
- Analytics snapshots: 30 days

### **Privacy Settings**
- Location tracking: Optional
- IP address storage: Anonymized
- User agent tracking: For analytics only
- Cross-session tracking: Disabled

This architecture provides a **privacy-first, scalable foundation** for anonymous user tracking that enables personalized recommendations while respecting user privacy and maintaining high performance.