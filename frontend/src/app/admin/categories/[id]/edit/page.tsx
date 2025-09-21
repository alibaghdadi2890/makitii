'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Card } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Spinner } from '@/components/ui/spinner';
import { FormField } from '@/components/forms/form-field';
import { useAdminCategory, useUpdateAdminCategory, useAdminCategories } from '@/hooks/use-admin-categories';

const updateCategorySchema = z.object({
  name: z.string().min(1, 'Category name is required').max(100, 'Name must be less than 100 characters'),
  description: z.string().optional(),
  slug: z.string().optional(),
  iconUrl: z.string().url('Must be a valid URL').optional().or(z.literal('')),
  parentCategoryId: z.string().uuid().nullable().optional(),
  isActive: z.boolean().default(true),
  displayOrder: z.number().min(0, 'Display order must be a positive number').default(0),
});

type UpdateCategoryFormData = z.infer<typeof updateCategorySchema>;

interface EditCategoryPageProps {
  params: Promise<{
    id: string;
  }>;
}

export default function EditCategoryPage({ params }: EditCategoryPageProps) {
  const router = useRouter();
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [resolvedParams, setResolvedParams] = useState<{ id: string } | null>(null);
  
  useEffect(() => {
    params.then(setResolvedParams);
  }, [params]);

  const { data: category, isLoading, error } = useAdminCategory(resolvedParams?.id || '');
  const { data: categories } = useAdminCategories(true);
  const updateCategory = useUpdateAdminCategory();

  const form = useForm<UpdateCategoryFormData>({
    resolver: zodResolver(updateCategorySchema),
    defaultValues: {
      name: '',
      description: '',
      slug: '',
      iconUrl: '',
      parentCategoryId: '',
      isActive: true,
      displayOrder: 0,
    },
  });

  // Update form when category data is loaded
  useEffect(() => {
    if (category) {
      form.reset({
        name: category.name,
        description: category.description || '',
        slug: category.slug || '',
        iconUrl: category.iconUrl || '',
        parentCategoryId: category.parentCategoryId || '',
        isActive: category.isActive,
        displayOrder: category.displayOrder,
      });
    }
  }, [category, form]);

  const onSubmit = async (data: UpdateCategoryFormData) => {
    if (!category) return;
    
    setIsSubmitting(true);
    try {
      // Clean up empty strings to undefined
      const cleanData = {
        id: category.id,
        ...data,
        description: data.description || undefined,
        slug: data.slug || undefined,
        iconUrl: data.iconUrl || undefined,
        parentCategoryId: data.parentCategoryId || undefined,
      };

      await updateCategory.mutateAsync(cleanData);
      router.push('/admin/categories');
    } catch (error) {
      console.error('Failed to update category:', error);
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12">
        <Spinner size="lg" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="text-center py-12">
        <p className="text-red-600">Error loading category: {error.message}</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/categories')}
          className="mt-4"
        >
          Back to Categories
        </Button>
      </div>
    );
  }

  if (!category) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-600">Category not found</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/categories')}
          className="mt-4"
        >
          Back to Categories
        </Button>
      </div>
    );
  }

  // Get parent categories (exclude current category and its children)
  const parentCategories = categories?.filter(cat => 
    cat.isActive && cat.id !== category.id && cat.parentCategoryId !== category.id
  ) || [];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Edit Category</h1>
          <p className="mt-1 text-gray-600">
            Update category information and settings
          </p>
        </div>
        <div className="flex space-x-2">
          <Button
            variant="outline"
            onClick={() => router.push(`/admin/categories/${category.id}`)}
          >
            View Details
          </Button>
          <Button
            variant="outline"
            onClick={() => router.push('/admin/categories')}
          >
            Cancel
          </Button>
        </div>
      </div>

      {/* Form */}
      <Card className="p-6">
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            {/* Basic Information */}
            <div className="space-y-4">
              <h3 className="text-lg font-medium text-gray-900">Basic Information</h3>
              
              <FormField
                label="Category Name"
                required
                error={form.formState.errors.name?.message}
              >
                <Input
                  {...form.register('name')}
                  placeholder="Enter category name"
                  className={form.formState.errors.name ? 'border-red-500' : ''}
                />
              </FormField>

              <FormField
                label="Description"
                error={form.formState.errors.description?.message}
              >
                <Textarea
                  {...form.register('description')}
                  placeholder="Enter category description"
                  rows={3}
                  className={form.formState.errors.description ? 'border-red-500' : ''}
                />
              </FormField>

              <FormField
                label="Slug"
                description="URL-friendly version of the name"
                error={form.formState.errors.slug?.message}
              >
                <Input
                  {...form.register('slug')}
                  placeholder="category-slug"
                  className={form.formState.errors.slug ? 'border-red-500' : ''}
                />
              </FormField>
            </div>

            {/* Configuration */}
            <div className="space-y-4">
              <h3 className="text-lg font-medium text-gray-900">Configuration</h3>
              
              <FormField
                label="Parent Category"
                description="Select a parent category to create a subcategory"
                error={form.formState.errors.parentCategoryId?.message}
              >
                <select
                  {...form.register('parentCategoryId', {
                    setValueAs: (v) => (v === "" ? null : v),
                  })}
                  className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                >
                  <option value="">No parent (top-level category)</option>
                  {parentCategories.map((cat) => (
                    <option key={cat.id} value={cat.id}>
                      {cat.name}
                    </option>
                  ))}
                </select>
              </FormField>

              <FormField
                label="Icon URL"
                description="URL to an icon image for this category"
                error={form.formState.errors.iconUrl?.message}
              >
                <Input
                  {...form.register('iconUrl')}
                  placeholder="https://example.com/icon.png"
                  className={form.formState.errors.iconUrl ? 'border-red-500' : ''}
                />
              </FormField>

              <FormField
                label="Display Order"
                description="Lower numbers appear first"
                error={form.formState.errors.displayOrder?.message}
              >
                <Input
                  {...form.register('displayOrder', { valueAsNumber: true })}
                  type="number"
                  min="0"
                  placeholder="0"
                  className={form.formState.errors.displayOrder ? 'border-red-500' : ''}
                />
              </FormField>

              <FormField label="Status">
                <label className="flex items-center space-x-2">
                  <input
                    {...form.register('isActive')}
                    type="checkbox"
                    className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                  />
                  <span className="text-sm text-gray-700">Active</span>
                </label>
              </FormField>
            </div>
          </div>

          {/* Submit Buttons */}
          <div className="flex justify-end space-x-4 pt-6 border-t border-gray-200">
            <Button
              type="button"
              variant="outline"
              onClick={() => router.push('/admin/categories')}
              disabled={isSubmitting}
            >
              Cancel
            </Button>
            <Button
              type="submit"
              disabled={isSubmitting || !form.formState.isValid}
            >
              {isSubmitting ? 'Updating...' : 'Update Category'}
            </Button>
          </div>
        </form>
      </Card>
    </div>
  );
}