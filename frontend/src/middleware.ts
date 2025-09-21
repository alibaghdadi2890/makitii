import { NextResponse } from 'next/server';
import type { NextRequest } from 'next/server';

// Define protected routes
const PROTECTED_ROUTES = [
  '/dashboard',
  '/admin',
];

// Define admin-only routes
const ADMIN_ROUTES = [
  '/admin',
];

// Define auth routes (redirect if already authenticated)
const AUTH_ROUTES = [
  '/auth/login',
  '/auth/register',
];

export function middleware(request: NextRequest) {
  const { pathname } = request.nextUrl;
  const token = request.cookies.get('makitii_auth_token')?.value;
  const userRole = request.cookies.get('makitii_user_role')?.value;

  // Temporary: Skip middleware logic for debugging
  const DEBUGGING_LOGIN = process.env.NODE_ENV === 'development';
  if (DEBUGGING_LOGIN && pathname.startsWith('/auth/')) {
    const response = NextResponse.next();
    return response;
  }

  // Check if route is protected
  const isProtectedRoute = PROTECTED_ROUTES.some(route => pathname.startsWith(route));
  const isAdminRoute = ADMIN_ROUTES.some(route => pathname.startsWith(route));
  const isAuthRoute = AUTH_ROUTES.some(route => pathname.startsWith(route));

  // Add security headers (disabled in development for debugging)
  const response = NextResponse.next();
  const isDev = process.env.NODE_ENV === 'development';
  
  if (!isDev) {
    // Only set security headers in production
    response.headers.set('X-Frame-Options', 'DENY');
    response.headers.set('X-Content-Type-Options', 'nosniff');
    response.headers.set('Referrer-Policy', 'strict-origin-when-cross-origin');
    response.headers.set('Permissions-Policy', 'camera=(), microphone=(), geolocation=()');
    
    const cspDirectives = [
      "default-src 'self'",
      "script-src 'self' 'unsafe-inline'",
      "style-src 'self' 'unsafe-inline'",
      "img-src 'self' data: blob: http: https:",
      "font-src 'self' data:",
      "connect-src 'self' http://localhost:* https://localhost:* ws://localhost:* wss://localhost:*",
      "media-src 'self'",
      "object-src 'none'",
      "base-uri 'self'",
      "form-action 'self'",
      "frame-ancestors 'none'",
    ].join('; ');
    
    response.headers.set('Content-Security-Policy', cspDirectives);
  } else {
    console.log('🛡️ Middleware: DEVELOPMENT MODE - Security headers disabled for debugging');
  }

  // If accessing auth routes while authenticated, redirect to dashboard
  if (isAuthRoute && token) {
    return NextResponse.redirect(new URL('/dashboard', request.url));
  }

  // If accessing protected routes without authentication, redirect to login
  if (isProtectedRoute && !token) {
    const loginUrl = new URL('/auth/login', request.url);
    loginUrl.searchParams.set('redirectTo', pathname);
    return NextResponse.redirect(loginUrl);
  }
  
  // If accessing admin routes without admin role, redirect to dashboard
  if (isAdminRoute && token && !['admin', 'super-admin', 'moderator'].includes(userRole || '')) {
    // Temporary: Allow access in development for debugging
    if (process.env.NODE_ENV === 'development') {
      console.log('🛡️ Middleware: DEVELOPMENT MODE - Allowing admin access despite role mismatch');
      return response;
    }
    
    return NextResponse.redirect(new URL('/dashboard', request.url));
  }

  return response;
}

export const config = {
  matcher: [
    /*
     * Match all request paths except for the ones starting with:
     * - api (API routes)
     * - _next/static (static files)
     * - _next/image (image optimization files)
     * - favicon.ico (favicon file)
     * - public assets
     */
    '/((?!api|_next/static|_next/image|favicon.ico|.*\\.(?:svg|png|jpg|jpeg|gif|webp)$).*)',
  ],
};