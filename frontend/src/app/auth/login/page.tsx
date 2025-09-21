'use client';

import { useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Link from 'next/link';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { MainLayout } from '@/components/layout/main-layout';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { FormField } from '@/components/forms/form-field';
import { Input } from '@/components/ui/input';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { Spinner } from '@/components/ui/spinner';
import { useAuthStore } from '@/stores/auth-store';
import { loginSchema, type LoginFormData } from '@/lib/validations/auth';
import { ROUTES } from '@/config';

export default function LoginPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { login } = useAuthStore();
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const redirectTo = searchParams.get('redirectTo') || ROUTES.DASHBOARD;

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormData>({
    resolver: zodResolver(loginSchema),
  });

  const onSubmit = async (data: LoginFormData) => {
    console.log('🔐 Login attempt started', { email: data.email, redirectTo });
    setIsLoading(true);
    setError(null);

    try {
      console.log('📡 Calling login service...');
      const result = await login(data);
      console.log('📡 Login service result:', result);

      if (result.success) {
        console.log('✅ Login successful, waiting for token propagation...');
        
        // Wait longer for tokens to be fully set and auth state to stabilize
        // This prevents race conditions during navigation and subsequent API calls
        await new Promise(resolve => setTimeout(resolve, 1000));
        
        console.log('🔄 Redirecting to:', redirectTo);
        router.push(redirectTo);
      } else {
        console.log('❌ Login failed:', result.error);
        setError(result.error || 'Login failed');
      }
    } catch (err) {
      console.error('💥 Login error caught:', err);
      setError('An unexpected error occurred');
    } finally {
      setIsLoading(false);
      console.log('🔐 Login attempt finished');
    }
  };

  return (
    <MainLayout>
      <div className="min-h-[calc(100vh-200px)] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
        <div className="w-full max-w-md">
          <Card>
            <CardHeader className="text-center">
              <CardTitle className="text-2xl font-bold">Welcome back</CardTitle>
              <CardDescription>
                Sign in to your account to continue
              </CardDescription>
            </CardHeader>

            <CardContent>
              {error && (
                <Alert variant="destructive" className="mb-6">
                  <AlertDescription>{error}</AlertDescription>
                </Alert>
              )}

              <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                <FormField
                  label="Email"
                  error={errors.email?.message}
                  required
                >
                  <Input
                    type="email"
                    placeholder="Enter your email"
                    {...register('email')}
                  />
                </FormField>

                <FormField
                  label="Password"
                  error={errors.password?.message}
                  required
                >
                  <Input
                    type="password"
                    placeholder="Enter your password"
                    {...register('password')}
                  />
                </FormField>

                <Button
                  type="submit"
                  className="w-full"
                  variant="primary"
                  disabled={isLoading}
                >
                  {isLoading ? (
                    <>
                      <Spinner size="sm" className="mr-2" />
                      Signing in...
                    </>
                  ) : (
                    'Sign in'
                  )}
                </Button>
              </form>

              <div className="mt-6 text-center">
                <p className="text-sm text-gray-600">
                  Don't have an account?{' '}
                  <Link
                    href={ROUTES.REGISTER}
                    className="font-medium text-blue-600 hover:text-blue-500"
                  >
                    Sign up
                  </Link>
                </p>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </MainLayout>
  );
}