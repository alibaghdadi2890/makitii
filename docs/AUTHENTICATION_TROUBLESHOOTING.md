# Authentication Troubleshooting Guide

## Issue: Signature validation failed. No security keys were provided

This error occurs when the JWT middleware cannot retrieve the public keys from Keycloak to validate the token signature.

### Quick Diagnostic Steps

1. **Test Keycloak Accessibility:**
```bash
curl http://localhost:5001/admin/keycloak-test
```
This endpoint will test if your API can reach Keycloak's metadata endpoint.

2. **Check Keycloak Metadata Directly:**
```bash
curl http://localhost:8080/realms/makitii/.well-known/openid_configuration
```
This should return JSON with `jwks_uri` field pointing to the public keys.

3. **Check JWKS Endpoint:**
```bash
curl http://localhost:8080/realms/makitii/protocol/openid-connect/certs
```
This should return the public keys used for signature validation.

### Quick Fix for Development

I've temporarily disabled all validation in your `appsettings.Development.json`:
```json
{
  "Keycloak": {
    "ValidateIssuer": false,
    "ValidateAudience": false,
    "ValidateLifetime": false,
    "ValidateIssuerSigningKey": false
  }
}
```

**⚠️ WARNING: This configuration is ONLY for development testing. Never use this in production!**

### Common Causes and Solutions

#### 1. Keycloak Not Running
**Symptom**: API can't reach Keycloak metadata endpoint
**Solution**: Start Keycloak server
```bash
# If using Docker
docker start keycloak-container

# If using standalone
cd keycloak-directory/bin
./standalone.sh (Linux/Mac) or standalone.bat (Windows)
```

#### 2. Network/Firewall Issues
**Symptom**: Connection timeouts to Keycloak
**Solutions**:
- Check if port 8080 is open
- Verify Keycloak is bound to correct interface (not just 127.0.0.1)
- Test with `telnet localhost 8080`

#### 3. Wrong Metadata URL
**Symptom**: 404 errors when fetching metadata
**Solutions**:
- Verify realm name is correct and case-sensitive
- Check if realm exists in Keycloak admin console
- Test URL in browser: `http://localhost:8080/realms/makitii/.well-known/openid_configuration`

#### 4. SSL/TLS Certificate Issues
**Symptom**: SSL handshake failures
**Solutions**:
- Set `RequireHttpsMetadata: false` for development with HTTP
- For HTTPS: ensure certificates are properly configured

### Step-by-Step Debugging

1. **Restart your API** and watch console output
2. **Make an authenticated request** and observe the detailed logging
3. **Check these log messages**:
   - "Token received" - confirms token is being sent
   - "Security keys issue detected!" - confirms the specific problem
   - "Metadata Address: ..." - shows the URL being used

### Re-enabling Security (After Fix)

Once Keycloak connectivity is working, gradually re-enable validation:

```json
{
  "Keycloak": {
    "ValidateLifetime": true,        // Enable this first
    "ValidateIssuerSigningKey": true, // Then this
    "ValidateIssuer": true,          // Then issuer
    "ValidateAudience": true         // Finally audience
  }
}
```

## Issue: SecurityTokenInvalidIssuerException

This error occurs when the JWT token issuer doesn't match the expected issuer configuration.

### Quick Fix Options

#### Option 1: Temporarily Disable Validation (Development Only)
In your `appsettings.Development.json`, I've already set:
```json
{
  "Keycloak": {
    "ValidateIssuer": false,
    "ValidateAudience": false
  }
}
```

This will help you test the authentication flow while we debug the issuer issue.

#### Option 2: Check Your Keycloak Token

1. **Get a token from Keycloak:**
```bash
curl -X POST "http://localhost:8080/realms/makitii/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=makitii-admin" \
  -d "client_secret=YOUR_CLIENT_SECRET" \
  -d "username=admin-test" \
  -d "password=admin-password"
```

2. **Decode the token at jwt.io** and check the `iss` (issuer) claim. It should match your Authority setting.

### Common Issuer Mismatches

#### Problem 1: Port Mismatch
- **Token issuer**: `http://localhost:8080/realms/makitii`  
- **Your config**: `http://localhost:8080/realms/makitii`
- ✅ **Match** - This should work

#### Problem 2: Protocol Mismatch  
- **Token issuer**: `https://localhost:8080/realms/makitii`
- **Your config**: `http://localhost:8080/realms/makitii`
- ❌ **Mismatch** - Update your config to use HTTPS

#### Problem 3: Realm Name Case Sensitivity
- **Token issuer**: `http://localhost:8080/realms/Makitii`
- **Your config**: `http://localhost:8080/realms/makitii`  
- ❌ **Mismatch** - Keycloak is case-sensitive

### Debugging Steps

1. **Enable Debug Logging** (already done in Development config):
```json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.AspNetCore.Authentication": "Debug"
    }
  }
}
```

2. **Check Console Output** - The enhanced logging will show:
   - Received token details
   - Authority and Audience settings
   - Detailed authentication failure information

3. **Verify Keycloak is Running:**
```bash
curl http://localhost:8080/realms/makitii/.well-known/openid_configuration
```

This should return the OpenID configuration. Check the `issuer` field in the response.

### Test Authentication

Once you make the changes, test with:

```bash
# Test health endpoint (no auth required)
curl http://localhost:5001/admin/health

# Test protected endpoint
curl -X GET "http://localhost:5001/admin/categories" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

### Production Configuration

Once working in development, re-enable validation for production:

```json
{
  "Keycloak": {
    "ValidateIssuer": true,
    "ValidateAudience": true,
    "RequireHttpsMetadata": true
  }
}
```

### Common Solutions

1. **If using Docker for Keycloak**: Make sure the issuer in the token matches how you're accessing Keycloak from your API
2. **If behind a proxy**: The issuer might include the proxy URL instead of localhost
3. **If using HTTPS**: Ensure your Authority URL uses HTTPS scheme
4. **Check Keycloak realm settings**: Verify the realm name matches exactly

The temporary configuration in `appsettings.Development.json` should allow authentication to work while we identify the exact issuer format your Keycloak is using.