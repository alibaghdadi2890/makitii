# Keycloak Configuration Guide for Makitii Classified Ads Platform

This document provides comprehensive instructions for configuring Keycloak authentication and authorization for the Makitii classified ads platform.

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Realm Setup](#realm-setup)
3. [Client Configuration](#client-configuration)
4. [Realm Roles Setup](#realm-roles-setup)
5. [Client Scopes Configuration](#client-scopes-configuration)
6. [Mappers Configuration](#mappers-configuration)
7. [User Management](#user-management)
8. [Testing Configuration](#testing-configuration)
9. [Troubleshooting](#troubleshooting)

## Prerequisites

- Keycloak server running (version 20+ recommended)
- Admin access to Keycloak Admin Console
- Understanding of OAuth 2.0 / OpenID Connect concepts

## Realm Setup

### 1. Create Makitii Realm

1. Login to Keycloak Admin Console
2. Click on the realm dropdown (top-left, usually shows "Master")
3. Click **Add realm**
4. Fill in the details:
   - **Realm name**: `makitii`
   - **Display name**: `Makitii Classified Ads`
   - **HTML Display name**: `<strong>Makitii</strong> Classified Ads`
5. Click **Create**

### 2. Configure Realm Settings

1. Go to **Realm settings** → **General**
2. Configure:
   - **User-managed access**: `ON`
   - **Endpoints**: Note down the OpenID Endpoint Configuration URL
   - **Require SSL**: `External requests` (for development) or `All requests` (for production)

3. Go to **Login** tab:
   - **User registration**: `ON` (if you want users to self-register)
   - **Forgot password**: `ON`
   - **Remember me**: `ON`
   - **Email as username**: `ON` (recommended)

4. Go to **Tokens** tab:
   - **Access token lifespan**: `30 minutes`
   - **Access token lifespan for implicit flow**: `15 minutes`
   - **SSO session idle**: `30 minutes`
   - **SSO session max**: `12 hours`

## Client Configuration

### 1. makitii-admin Client (Admin API)

#### Basic Settings
1. Go to **Clients** → **Create client**
2. **General Settings**:
   - **Client type**: `OpenID Connect`
   - **Client ID**: `makitii-admin`
   - **Name**: `Makitii Admin API`
   - **Description**: `Admin API client for managing categories and moderating ads`
3. Click **Next**

#### Capability config
1. **Client authentication**: `ON` (confidential client)
2. **Authorization**: `OFF`
3. **Authentication flow**:
   - **Standard flow**: `ON`
   - **Direct access grants**: `ON`
   - **Implicit flow**: `OFF`
   - **Service accounts roles**: `ON`
4. Click **Next**

#### Login settings
1. **Root URL**: `https://admin.yourdomain.com` (or `http://localhost:5001` for dev)
2. **Home URL**: `https://admin.yourdomain.com`
3. **Valid redirect URIs**: 
   ```
   https://admin.yourdomain.com/*
   http://localhost:5001/*
   ```
4. **Valid post logout redirect URIs**: Same as redirect URIs
5. **Web origins**: 
   ```
   https://admin.yourdomain.com
   http://localhost:5001
   ```
6. Click **Save**

#### Advanced Settings
1. Go to **Advanced** tab:
   - **Access Token Lifespan**: `15 minutes`
   - **Client Session Idle**: `30 minutes`
   - **Client Session Max**: `12 hours`

### 2. makitii-user Client (User API)

#### Basic Settings
1. Go to **Clients** → **Create client**
2. **General Settings**:
   - **Client type**: `OpenID Connect`
   - **Client ID**: `makitii-user`
   - **Name**: `Makitii User API`
   - **Description**: `User API client for classified ads management`
3. Click **Next**

#### Capability config
1. **Client authentication**: `ON` (confidential client)
2. **Authorization**: `OFF`
3. **Authentication flow**:
   - **Standard flow**: `ON`
   - **Direct access grants**: `ON`
   - **Implicit flow**: `OFF`
   - **Service accounts roles**: `OFF`
4. Click **Next**

#### Login settings
1. **Root URL**: `https://yourdomain.com` (or `http://localhost:3000` for Next.js dev)
2. **Home URL**: `https://yourdomain.com`
3. **Valid redirect URIs**:
   ```
   https://yourdomain.com/*
   http://localhost:3000/*
   http://localhost:5002/*
   ```
4. **Valid post logout redirect URIs**: Same as redirect URIs
5. **Web origins**:
   ```
   https://yourdomain.com
   http://localhost:3000
   http://localhost:5002
   ```
6. Click **Save**

#### Advanced Settings
1. Go to **Advanced** tab:
   - **Access Token Lifespan**: `30 minutes`
   - **Client Session Idle**: `30 minutes`
   - **Client Session Max**: `12 hours`

## Realm Roles Setup

### 1. Create Realm Roles

#### Create 'user' role
1. Go to **Realm roles**
2. Click **Create role**
3. Configure:
   - **Role name**: `user`
   - **Description**: `Regular user who can create and manage their own ads`
   - **Composite**: `OFF`
4. Click **Save**

#### Create 'moderator' role
1. Click **Create role**
2. Configure:
   - **Role name**: `moderator`
   - **Description**: `Content moderator who can approve/reject ads`
   - **Composite**: `OFF`
3. Click **Save**

#### Create 'admin' role
1. Click **Create role**
2. Configure:
   - **Role name**: `admin`
   - **Description**: `Administrator role for managing categories and moderating ads`
   - **Composite**: `ON`
3. Click **Save**
4. In **Composite roles** tab:
   - **Realm roles**: Add `moderator` and `user`

#### Create 'super-admin' role
1. Click **Create role**
2. Configure:
   - **Role name**: `super-admin`
   - **Description**: `Super administrator with full system access`
   - **Composite**: `ON`
3. Click **Save**
4. In **Composite roles** tab:
   - **Realm roles**: Add `admin`, `moderator`, and `user`

### 2. Set Default Roles

1. Go to **Realm settings** → **User registration**
2. In **Default roles** section:
   - Add `user` role (every new user gets this by default)

## Client Scopes Configuration

### 1. Create Custom Client Scopes

#### Create makitii:admin scope
1. Go to **Client scopes**
2. Click **Create client scope**
3. Configure:
   - **Name**: `makitii:admin`
   - **Description**: `Admin permissions for Makitii platform`
   - **Type**: `Default`
   - **Protocol**: `openid-connect`
   - **Display on consent screen**: `ON`
   - **Consent screen text**: `Admin access to Makitii`
   - **Include in token scope**: `ON`
4. Click **Save**

#### Create makitii:user scope
1. Click **Create client scope**
2. Configure:
   - **Name**: `makitii:user`
   - **Description**: `User permissions for Makitii platform`
   - **Type**: `Default`
   - **Protocol**: `openid-connect`
   - **Display on consent screen**: `ON`
   - **Consent screen text**: `User access to Makitii`
   - **Include in token scope**: `ON`
3. Click **Save**

#### Create makitii:read scope
1. Click **Create client scope**
2. Configure:
   - **Name**: `makitii:read`
   - **Description**: `Read access to Makitii resources`
   - **Type**: `Optional`
   - **Protocol**: `openid-connect`
   - **Display on consent screen**: `ON`
   - **Consent screen text**: `Read access to your data`
   - **Include in token scope**: `ON`
3. Click **Save**

#### Create makitii:write scope
1. Click **Create client scope**
2. Configure:
   - **Name**: `makitii:write`
   - **Description**: `Write access to Makitii resources`
   - **Type**: `Optional`
   - **Protocol**: `openid-connect`
   - **Display on consent screen**: `ON`
   - **Consent screen text**: `Modify your data`
   - **Include in token scope**: `ON`
3. Click **Save**

### 2. Assign Scopes to Clients

#### For makitii-admin client
1. Go to **Clients** → **makitii-admin** → **Client scopes**
2. In **Default client scopes**, click **Add client scope**
3. Select and add:
   - `makitii:admin`
   - `makitii:read`
   - `makitii:write`
   - `email`
   - `profile`
   - `roles`

#### For makitii-user client
1. Go to **Clients** → **makitii-user** → **Client scopes**
2. In **Default client scopes**, add:
   - `makitii:user`
   - `email`
   - `profile`
   - `roles`
3. In **Optional client scopes**, add:
   - `makitii:read`
   - `makitii:write`

## Mappers Configuration

### 1. Realm Roles Mapper

**For both makitii-admin and makitii-user clients:**

1. Go to **Clients** → **[client-name]** → **Client scopes**
2. Click on **[client-name]-dedicated** scope
3. Click **Add mapper** → **By configuration**
4. Select **User Realm Role**
5. Configure:
   - **Name**: `realm-roles`
   - **Mapper Type**: `User Realm Role`
   - **Multivalued**: `ON`
   - **Token Claim Name**: `realm_access.roles`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
   - **Add to userinfo**: `ON`
6. Click **Save**

### 2. Email Mapper

1. In the same client scope, click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `email`
   - **Mapper Type**: `User Property`
   - **Property**: `email`
   - **Token Claim Name**: `email`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
   - **Add to userinfo**: `ON`
4. Click **Save**

### 3. Profile Mappers

#### Full Name Mapper
1. Click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `full-name`
   - **Mapper Type**: `User Property`
   - **Property**: `firstName lastName`
   - **Token Claim Name**: `name`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
   - **Add to userinfo**: `ON`
4. Click **Save**

#### First Name Mapper
1. Click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `given-name`
   - **Property**: `firstName`
   - **Token Claim Name**: `given_name`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
4. Click **Save**

#### Last Name Mapper
1. Click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `family-name`
   - **Property**: `lastName`
   - **Token Claim Name**: `family_name`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
4. Click **Save**

### 4. Username Mapper

1. Click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `preferred-username`
   - **Property**: `username`
   - **Token Claim Name**: `preferred_username`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
   - **Add to userinfo**: `ON`
4. Click **Save**

### 5. Subject Identifier Mapper

1. Click **Add mapper** → **By configuration**
2. Select **User Property**
3. Configure:
   - **Name**: `subject-id`
   - **Property**: `id`
   - **Token Claim Name**: `sub`
   - **Claim JSON Type**: `String`
   - **Add to ID token**: `ON`
   - **Add to access token**: `ON`
4. Click **Save**

### 6. Audience Mapper

#### For makitii-admin client
1. Click **Add mapper** → **By configuration**
2. Select **Audience**
3. Configure:
   - **Name**: `admin-audience`
   - **Mapper Type**: `Audience`
   - **Included Client Audience**: `makitii-admin`
   - **Add to ID token**: `OFF`
   - **Add to access token**: `ON`
4. Click **Save**

#### For makitii-user client
1. Click **Add mapper** → **By configuration**
2. Select **Audience**
3. Configure:
   - **Name**: `user-audience`
   - **Mapper Type**: `Audience`
   - **Included Client Audience**: `makitii-user`
   - **Add to ID token**: `OFF`
   - **Add to access token**: `ON`
4. Click **Save**

## User Management

### 1. Create Test Users

#### Admin User
1. Go to **Users** → **Add user**
2. Configure:
   - **Username**: `admin-test`
   - **Email**: `admin@makitii.com`
   - **First name**: `Admin`
   - **Last name**: `User`
   - **Email verified**: `ON`
   - **Enabled**: `ON`
3. Click **Create**
4. Go to **Credentials** tab:
   - Set password (temporary or permanent)
5. Go to **Role mapping** tab:
   - Assign **Realm roles**: `super-admin`

#### Regular User
1. Go to **Users** → **Add user**
2. Configure:
   - **Username**: `user-test`
   - **Email**: `user@makitii.com`
   - **First name**: `Test`
   - **Last name**: `User`
   - **Email verified**: `ON`
   - **Enabled**: `ON`
3. Click **Create**
4. Set password in **Credentials** tab
5. In **Role mapping** tab:
   - Assign **Realm roles**: `user` (should be default)

#### Moderator User
1. Go to **Users** → **Add user**
2. Configure:
   - **Username**: `moderator-test`
   - **Email**: `moderator@makitii.com`
   - **First name**: `Moderator`
   - **Last name**: `User`
   - **Email verified**: `ON`
   - **Enabled**: `ON`
3. Click **Create**
4. Set password in **Credentials** tab
5. In **Role mapping** tab:
   - Assign **Realm roles**: `moderator`

### 2. Verify Role Assignment

1. Select each user
2. Go to **Role mapping** tab
3. Verify **Effective roles** shows inherited roles correctly:
   - **super-admin** should show: `super-admin`, `admin`, `moderator`, `user`
   - **admin** should show: `admin`, `moderator`, `user`
   - **moderator** should show: `moderator`, `user`
   - **user** should show: `user`

## Testing Configuration

### 1. Test Token Generation

1. Go to **Clients** → **makitii-admin** → **Client scopes**
2. Click **Evaluate** tab
3. Select a test user (e.g., admin-test)
4. Click **Generated access token**
5. Verify token contains:
   ```json
   {
     "realm_access": {
       "roles": ["user", "moderator", "admin", "super-admin"]
     },
     "email": "admin@makitii.com",
     "name": "Admin User",
     "preferred_username": "admin-test",
     "given_name": "Admin",
     "family_name": "User",
     "sub": "keycloak-user-id",
     "aud": "makitii-admin"
   }
   ```

### 2. Test API Endpoints

#### Test Admin API
```bash
# Get token first
curl -X POST "http://localhost:8080/realms/makitii/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=makitii-admin" \
  -d "client_secret=YOUR_CLIENT_SECRET" \
  -d "username=admin-test" \
  -d "password=admin-password"

# Test protected endpoint
curl -X GET "http://localhost:5001/admin/categories" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

#### Test User API
```bash
# Get token
curl -X POST "http://localhost:8080/realms/makitii/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=makitii-user" \
  -d "client_secret=YOUR_CLIENT_SECRET" \
  -d "username=user-test" \
  -d "password=user-password"

# Test protected endpoint
curl -X GET "http://localhost:5002/api/user/profile" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

### 3. Expected Behaviors

- **Admin user** should access both admin and user endpoints
- **Regular user** should only access user endpoints
- **Unauthenticated requests** to protected endpoints should return 401
- **Wrong role requests** should return 403

## Troubleshooting

### Common Issues and Solutions

#### 1. Token Validation Fails
**Problem**: APIs return 401 even with valid token

**Solutions**:
- Verify `Authority` URL in appsettings.json matches Keycloak realm
- Check `Audience` matches client ID
- Ensure `MetadataAddress` is accessible
- For development, set `RequireHttpsMetadata: false`

#### 2. Roles Not Found in Token
**Problem**: User roles are missing from JWT token

**Solutions**:
- Verify realm roles mapper is configured correctly
- Check user has assigned roles in Keycloak
- Ensure `realm_access.roles` claim is in token
- Verify client scopes include `roles` scope

#### 3. Audience Validation Error
**Problem**: Token audience doesn't match expected audience

**Solutions**:
- Add audience mapper to client
- Verify `Included Client Audience` matches your client ID
- Check `Audience` setting in appsettings.json

#### 4. Claims Mapping Issues
**Problem**: Username/email claims not found

**Solutions**:
- Verify profile mappers are configured
- Check claim names match expected values in .NET code
- Ensure mappers are added to access token

#### 5. CORS Issues
**Problem**: Browser blocks requests from frontend

**Solutions**:
- Add frontend URLs to `Web origins` in client settings
- Configure CORS in your .NET APIs
- For development, allow localhost origins

### Debugging Tips

1. **Enable Keycloak Logging**:
   - Add `jboss.logging.level` to see detailed logs
   
2. **Check Token Content**:
   - Use jwt.io to decode and inspect tokens
   - Verify all expected claims are present

3. **Test with Postman**:
   - Create collection for OAuth 2.0 flows
   - Test different user roles and permissions

4. **Monitor Network Traffic**:
   - Use browser dev tools to inspect authentication requests
   - Check for proper redirect URIs and response handling

## Security Considerations

### Production Settings

1. **SSL/HTTPS**:
   - Set `RequireHttpsMetadata: true`
   - Use HTTPS for all redirect URIs
   - Configure proper SSL certificates

2. **Token Lifespans**:
   - Shorter access token lifetimes (5-15 minutes)
   - Appropriate refresh token settings
   - Consider offline access requirements

3. **Client Secrets**:
   - Use strong, randomly generated secrets
   - Store secrets securely (environment variables, key vaults)
   - Rotate secrets regularly

4. **Redirect URIs**:
   - Be specific about allowed redirect URIs
   - Don't use wildcards in production
   - Regularly audit configured URIs

5. **Rate Limiting**:
   - Configure rate limiting on token endpoints
   - Monitor for brute force attacks
   - Implement account lockout policies

This completes the comprehensive Keycloak configuration for the Makitii classified ads platform. Follow these steps in order, and test each configuration before moving to the next step.