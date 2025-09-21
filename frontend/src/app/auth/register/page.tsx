'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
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
import { registerSchema, type RegisterFormData } from '@/lib/validations/auth';
import { ROUTES } from '@/config';

export default function RegisterPage() {
  const router = useRouter();
  const { register: registerUser } = useAuthStore();
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<RegisterFormData>({
    resolver: zodResolver(registerSchema),
  });

  const onSubmit = async (data: RegisterFormData) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await registerUser(data);

      if (result.success) {
        setSuccess(true);
        setTimeout(() => {
          router.push(ROUTES.LOGIN);
        }, 2000);
      } else {
        setError(result.error || 'Registration failed');
      }
    } catch (err) {
      setError('An unexpected error occurred');
    } finally {
      setIsLoading(false);
    }
  };

  if (success) {
    return (
      <MainLayout>
        <div className="min-h-[calc(100vh-200px)] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
          <div className="w-full max-w-md">
            <Card>
              <CardContent className="pt-6">
                <Alert variant="success">
                  <AlertDescription>
                    Registration successful! You will be redirected to the login page.
                  </AlertDescription>
                </Alert>
              </CardContent>
            </Card>
          </div>
        </div>
      </MainLayout>
    );
  }

  return (
    <MainLayout>
      <div className="min-h-[calc(100vh-200px)] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
        <div className="w-full max-w-md">
          <Card>
            <CardHeader className="text-center">
              <CardTitle className="text-2xl font-bold">Create account</CardTitle>
              <CardDescription>
                Sign up to start buying and selling on Makitii
              </CardDescription>
            </CardHeader>

            <CardContent>
              {error && (
                <Alert variant="destructive" className="mb-6">
                  <AlertDescription>{error}</AlertDescription>
                </Alert>
              )}

              <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                <div className="grid grid-cols-2 gap-4">
                  <FormField
                    label="First Name"
                    error={errors.firstName?.message}
                    required
                  >
                    <Input
                      placeholder="John"
                      {...register('firstName')}
                    />
                  </FormField>

                  <FormField
                    label="Last Name"
                    error={errors.lastName?.message}
                    required
                  >
                    <Input
                      placeholder="Doe"
                      {...register('lastName')}
                    />
                  </FormField>
                </div>

                <FormField
                  label="Email"
                  error={errors.email?.message}
                  required
                >
                  <Input
                    type="email"
                    placeholder="john@example.com"
                    {...register('email')}
                  />
                </FormField>

                <FormField
                  label="Phone Number"
                  error={errors.phoneNumber?.message}
                >
                  <Input
                    type="tel"
                    placeholder="+1234567890 (optional)"
                    {...register('phoneNumber')}
                  />
                </FormField>

                <div className="grid grid-cols-2 gap-4">
                  <FormField
                    label="City"
                    error={errors.city?.message}
                  >
                    <Input
                      placeholder="New York (optional)"
                      {...register('city')}
                    />
                  </FormField>

                  <FormField
                    label="Country"
                    error={errors.country?.message}
                  >
                    <Input
                      placeholder="USA (optional)"
                      {...register('country')}
                    />
                  </FormField>
                </div>

                <FormField
                  label="Password"
                  error={errors.password?.message}
                  required
                >
                  <Input
                    type="password"
                    placeholder="Create a strong password"
                    {...register('password')}
                  />
                </FormField>

                <FormField
                  label="Confirm Password"
                  error={errors.confirmPassword?.message}
                  required
                >
                  <Input
                    type="password"
                    placeholder="Confirm your password"
                    {...register('confirmPassword')}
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
                      Creating account...
                    </>
                  ) : (
                    'Create account'
                  )}
                </Button>
              </form>

              <div className="mt-6 text-center">
                <p className="text-sm text-gray-600">
                  Already have an account?{' '}
                  <Link
                    href={ROUTES.LOGIN}
                    className="font-medium text-blue-600 hover:text-blue-500"
                  >
                    Sign in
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