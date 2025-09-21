# Keycloak Application User ID Configuration

This document explains how to configure Keycloak to include the application user ID in JWT tokens for optimal performance.

## Overview

By including the application user ID directly in the JWT token, we eliminate the need for database lookups on every authenticated request, significantly improving API performance.

## Configuration Steps

### Step 1: Add Custom User Attribute

1. Open Keycloak Admin Console
2. Navigate to your realm
3. Go to **Users** → Select a user → **Attributes** tab
4. Add a new attribute:
   - **Key**: `application_user_id`
   - **Value**: `{their-application-uuid}` (e.g., `123e4567-e89b-12d3-a456-426614174000`)

### Step 2: Create Protocol Mapper

1. Navigate to **Clients** → Select your client (e.g., `makitii-admin` or `makitii-user`)
2. Go to **Mappers** tab
3. Click **Create** and configure:
   - **Name**: `Application User ID Mapper`
   - **Mapper Type**: `User Attribute`
   - **User Attribute**: `application_user_id`
   - **Token Claim Name**: `app_user_id`
   - **Claim JSON Type**: `String`
   - **Add to access token**: `ON`
   - **Add to ID token**: `ON`
   - **Add to userinfo**: `ON`

### Step 3: Bulk Update Existing Users

For existing users, you can bulk update the application_user_id attribute using Keycloak Admin REST API:

```bash
# Example script to update user attributes
KEYCLOAK_URL="http://localhost:8080"
REALM="your-realm"
ACCESS_TOKEN="your-admin-token"

# Get all users and update their application_user_id
curl -X GET "$KEYCLOAK_URL/admin/realms/$REALM/users" \
  -H "Authorization: Bearer $ACCESS_TOKEN" \
  -H "Content-Type: application/json" | \
jq -r '.[] | .id' | while read user_id; do
  # You'll need to map Keycloak ID to your application user ID
  app_user_id=$(get_app_user_id_for_keycloak_id "$user_id")
  
  curl -X PUT "$KEYCLOAK_URL/admin/realms/$REALM/users/$user_id" \
    -H "Authorization: Bearer $ACCESS_TOKEN" \
    -H "Content-Type: application/json" \
    -d '{
      "attributes": {
        "application_user_id": ["'$app_user_id'"]
      }
    }'
done
```

### Step 4: Update User Registration Process

Modify your user registration process to set the application_user_id attribute in Keycloak when creating users:

```csharp
// In your user registration service
public async Task<Result> RegisterUserAsync(RegisterRequest request)
{
    // 1. Create user in local database first
    var localUser = await _userRepository.CreateAsync(newUser);
    
    // 2. Create user in Keycloak with application_user_id attribute
    var keycloakUser = new KeycloakUserCreateRequest
    {
        // ... other properties
        Attributes = new Dictionary<string, string[]>
        {
            ["application_user_id"] = new[] { localUser.Id.ToString() }
        }
    };
    
    var keycloakResult = await _keycloakAdminService.CreateUserAsync(keycloakUser);
    
    // 3. Update local user with Keycloak ID
    localUser.KeycloakId = keycloakResult.Data.Id;
    await _userRepository.UpdateAsync(localUser);
}
```

## Verification

### Check JWT Token Structure

After configuration, your JWT tokens should include the `app_user_id` claim:

```json
{
  "sub": "keycloak-user-id-here",
  "app_user_id": "123e4567-e89b-12d3-a456-426614174000",
  "email": "user@example.com",
  "preferred_username": "user",
  "realm_access": {
    "roles": ["user"]
  }
}
```

### Test the Implementation

1. Generate a new token after configuration
2. Decode the JWT at [jwt.io](https://jwt.io) to verify the `app_user_id` claim
3. Test API calls - they should no longer require database lookups for user ID resolution

## Benefits

✅ **Performance**: Eliminates database lookup on every authenticated request  
✅ **Scalability**: Reduces database load significantly  
✅ **Security**: User ID is cryptographically signed in the JWT  
✅ **Backward Compatibility**: Fallback to database lookup for older tokens  

## Security Considerations

- The application user ID is signed with the JWT, preventing tampering
- User validation middleware still verifies the user exists and is active
- Short token expiration limits exposure window
- Revoked or deactivated users are handled by the validation middleware

## Troubleshooting

### Missing app_user_id Claim
- Verify the protocol mapper is configured correctly
- Check that the user has the `application_user_id` attribute set
- Ensure the mapper is added to the correct client

### Fallback Behavior
- If `app_user_id` claim is missing, the system falls back to database lookup
- Monitor logs for fallback usage to identify tokens without the claim
- Gradually update all users to include the application_user_id attribute