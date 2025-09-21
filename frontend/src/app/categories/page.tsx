'use client';

import Link from 'next/link';
import { MainLayout } from '@/components/layout/main-layout';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Spinner } from '@/components/ui/spinner';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { useCategories } from '@/hooks/use-categories';
import { ROUTES } from '@/config';

export default function CategoriesPage() {
  const { data: categories = [], isLoading, error } = useCategories();

  return (
    <MainLayout>
      <div className="py-8">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          {/* Header */}
          <div className="mb-8">
            <h1 className="text-3xl font-bold text-gray-900">Categories</h1>
            <p className="mt-2 text-gray-600">
              Browse ads by category
            </p>
          </div>

          {/* Loading State */}
          {isLoading && (
            <div className="flex justify-center items-center py-12">
              <Spinner size="lg" />
            </div>
          )}

          {/* Error State */}
          {error && (
            <Alert variant="destructive">
              <AlertDescription>
                Failed to load categories. Please try again later.
              </AlertDescription>
            </Alert>
          )}

          {/* Categories Grid */}
          {!isLoading && !error && (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
              {categories.map((category) => (
                <Link 
                  key={category.id} 
                  href={`${ROUTES.ADS}?categoryId=${category.id}`}
                >
                  <Card className="hover:shadow-md transition-shadow cursor-pointer h-full">
                    <CardHeader className="text-center">
                      {category.iconUrl && (
                        <div className="w-16 h-16 mx-auto mb-4 bg-gray-100 rounded-full flex items-center justify-center">
                          <img
                            src={category.iconUrl}
                            alt={category.name}
                            className="w-8 h-8"
                          />
                        </div>
                      )}
                      <CardTitle className="text-lg">{category.name}</CardTitle>
                    </CardHeader>
                    {category.description && (
                      <CardContent className="pt-0">
                        <p className="text-sm text-gray-600 text-center line-clamp-2">
                          {category.description}
                        </p>
                      </CardContent>
                    )}
                  </Card>
                </Link>
              ))}
            </div>
          )}

          {/* Empty State */}
          {!isLoading && !error && categories.length === 0 && (
            <div className="text-center py-12">
              <div className="text-gray-500 text-lg mb-2">
                No categories available
              </div>
              <p className="text-gray-400">
                Categories will appear here once they are created.
              </p>
            </div>
          )}
        </div>
      </div>
    </MainLayout>
  );
}