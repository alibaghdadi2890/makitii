import Link from 'next/link';
import { MainLayout } from '@/components/layout/main-layout';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { APP_CONFIG, ROUTES } from '@/config';

export default function Home() {
  return (
    <MainLayout>
      {/* Hero Section */}
      <section className="bg-white py-20">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <h1 className="text-4xl font-bold tracking-tight text-gray-900 sm:text-6xl">
              Welcome to {APP_CONFIG.NAME}
            </h1>
            <p className="mt-6 text-lg leading-8 text-gray-600">
              {APP_CONFIG.DESCRIPTION}. Buy, sell, and discover amazing deals in your local community.
            </p>
            <div className="mt-10 flex items-center justify-center gap-x-6">
              <Link href={ROUTES.ADS}>
                <Button variant="primary" size="lg">
                  Browse Ads
                </Button>
              </Link>
              <Link href={ROUTES.CREATE_AD}>
                <Button variant="outline" size="lg">
                  Post Your Ad
                </Button>
              </Link>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-16">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <h2 className="text-3xl font-bold tracking-tight text-gray-900">
              Why Choose {APP_CONFIG.NAME}?
            </h2>
            <p className="mt-4 text-lg text-gray-600">
              Everything you need to buy and sell with confidence
            </p>
          </div>

          <div className="mt-16 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
            <Card>
              <CardHeader>
                <CardTitle className="text-xl">Easy to Use</CardTitle>
                <CardDescription>
                  Post your ad in minutes with our simple, intuitive interface
                </CardDescription>
              </CardHeader>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle className="text-xl">Safe & Secure</CardTitle>
                <CardDescription>
                  Your data is protected with industry-standard security measures
                </CardDescription>
              </CardHeader>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle className="text-xl">Local Community</CardTitle>
                <CardDescription>
                  Connect with buyers and sellers in your local area
                </CardDescription>
              </CardHeader>
            </Card>
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="bg-blue-600 py-16">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="text-center">
            <h2 className="text-3xl font-bold tracking-tight text-white">
              Ready to get started?
            </h2>
            <p className="mt-4 text-xl text-blue-100">
              Join thousands of users buying and selling on {APP_CONFIG.NAME}
            </p>
            <div className="mt-8">
              <Link href={ROUTES.REGISTER}>
                <Button variant="secondary" size="lg">
                  Sign Up Now
                </Button>
              </Link>
            </div>
          </div>
        </div>
      </section>
    </MainLayout>
  );
}
