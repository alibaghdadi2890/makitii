'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { Card } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { useAdminCategory, useDeleteAdminCategory, useUpdateAdminCategory } from '@/hooks/use-admin-categories';
import { CategoryPropertyManagement, type PropertyUpdateData } from '@/components/admin/category-property-management';
import type { CategoryProperty, ChangeStatus } from '@/types/api';

interface CategoryDetailsPageProps {
  params: Promise<{
    id: string;
  }>;
}

export default function CategoryDetailsPage({ params }: CategoryDetailsPageProps) {
  const router = useRouter();
  const [resolvedParams, setResolvedParams] = useState<{ id: string } | null>(null);
  
  useEffect(() => {
    params.then(setResolvedParams);
  }, [params]);

  const { data: category, isLoading, error } = useAdminCategory(resolvedParams?.id || '');
  const deleteCategory = useDeleteAdminCategory();
  const updateCategory = useUpdateAdminCategory();

  const handleDeleteCategory = async () => {
    if (!category) return;
    
    if (confirm(`Are you sure you want to delete the category "${category.name}"? This action cannot be undone.`)) {
      try {
        await deleteCategory.mutateAsync(category.id);
        router.push('/admin/categories');
      } catch (error) {
        console.error('Failed to delete category:', error);
      }
    }
  };

  const handlePropertiesUpdate = async (data: PropertyUpdateData) => {
    if (!category) return;
    
    try {
      // Combine active and deleted properties for the update request
      const allPropertiesToUpdate = [
        ...data.properties.map(prop => {
          // Calculate change status based on property state
          let changeStatus: ChangeStatus;
          const isNewProperty = typeof prop.id === 'string' && prop.id.startsWith('new-');
          
          if (isNewProperty) {
            changeStatus = 'Added';
          } else {
            // Find the original property to compare changes
            const originalProperty = category.properties?.find(p => p.id === prop.id);
            if (originalProperty) {
              // Check if any field has changed
              const hasChanged = (
                originalProperty.name !== prop.name ||
                originalProperty.displayName !== prop.displayName ||
                originalProperty.description !== prop.description ||
                originalProperty.propertyType !== prop.propertyType ||
                originalProperty.isRequired !== prop.isRequired ||
                originalProperty.isSearchable !== prop.isSearchable ||
                originalProperty.isFilterable !== prop.isFilterable ||
                originalProperty.displayOrder !== prop.displayOrder ||
                originalProperty.defaultValue !== prop.defaultValue ||
                originalProperty.validationRules !== prop.validationRules ||
                JSON.stringify(originalProperty.options) !== JSON.stringify(prop.options) ||
                originalProperty.minLength !== prop.minLength ||
                originalProperty.maxLength !== prop.maxLength ||
                originalProperty.minValue !== prop.minValue ||
                originalProperty.maxValue !== prop.maxValue ||
                originalProperty.placeholder !== prop.placeholder ||
                originalProperty.helpText !== prop.helpText ||
                originalProperty.isActive !== prop.isActive
              );
              changeStatus = hasChanged ? 'Modified' : 'Unchanged';
            } else {
              changeStatus = 'Added'; // Fallback
            }
          }
          
          return {
            id: isNewProperty ? undefined : prop.id,
            changeStatus,
            name: prop.name,
            displayName: prop.displayName,
            description: prop.description || undefined,
            propertyType: prop.propertyType,
            isRequired: prop.isRequired,
            isSearchable: prop.isSearchable,
            isFilterable: prop.isFilterable,
            displayOrder: prop.displayOrder,
            defaultValue: prop.defaultValue || undefined,
            validationRules: prop.validationRules || undefined,
            options: Array.isArray(prop.options) ? prop.options.filter(opt => opt.trim()) : [],
            minLength: prop.minLength || undefined,
            maxLength: prop.maxLength || undefined,
            minValue: prop.minValue || undefined,
            maxValue: prop.maxValue || undefined,
            placeholder: prop.placeholder || undefined,
            helpText: prop.helpText || undefined,
            isActive: prop.isActive
          };
        }),
        // Add deleted properties with Deleted status
        ...data.deletedProperties.map(prop => {
          
          return {
            id: prop.id,
            changeStatus: 'Deleted' as ChangeStatus,
            name: prop.name,
            displayName: prop.displayName,
            description: prop.description || undefined,
            propertyType: prop.propertyType,
            isRequired: prop.isRequired,
            isSearchable: prop.isSearchable,
            isFilterable: prop.isFilterable,
            displayOrder: prop.displayOrder,
            defaultValue: prop.defaultValue || undefined,
            validationRules: prop.validationRules || undefined,
            options: Array.isArray(prop.options) ? prop.options.filter(opt => opt.trim()) : [],
            minLength: prop.minLength || undefined,
            maxLength: prop.maxLength || undefined,
            minValue: prop.minValue || undefined,
            maxValue: prop.maxValue || undefined,
            placeholder: prop.placeholder || undefined,
            helpText: prop.helpText || undefined,
            isActive: prop.isActive
          };
        })
      ];
      
      const updateRequest = {
        id: category.id,
        name: category.name,
        description: category.description,
        slug: category.slug,
        iconUrl: category.iconUrl,
        imageUrl: category.imageUrl,
        displayOrder: category.displayOrder,
        isActive: category.isActive,
        isFeatured: category.isFeatured,
        parentCategoryId: category.parentCategoryId || undefined,
        properties: allPropertiesToUpdate
      };
      
      await updateCategory.mutateAsync(updateRequest);
    } catch (error) {
      alert('Failed to save category properties. Check console for details.');
      throw error;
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

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">{category.name}</h1>
          <p className="mt-1 text-gray-600">Category details and management</p>
        </div>
        <div className="flex space-x-2">
          <Link href={`/admin/categories/${category.id}/edit`}>
            <Button>Edit Category</Button>
          </Link>
          <Button
            variant="outline"
            onClick={() => router.push('/admin/categories')}
          >
            Back to Categories
          </Button>
        </div>
      </div>

      {/* Category Information */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Basic Information */}
        <div className="lg:col-span-2">
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Basic Information</h3>
            <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div>
                <dt className="text-sm font-medium text-gray-500">Name</dt>
                <dd className="mt-1 text-sm text-gray-900">{category.name}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Slug</dt>
                <dd className="mt-1 text-sm text-gray-900">{category.slug || '-'}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Status</dt>
                <dd className="mt-1">
                  <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
                    category.isActive
                      ? 'bg-green-100 text-green-800'
                      : 'bg-red-100 text-red-800'
                  }`}>
                    {category.isActive ? 'Active' : 'Inactive'}
                  </span>
                </dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Display Order</dt>
                <dd className="mt-1 text-sm text-gray-900">{category.displayOrder}</dd>
              </div>
              <div className="sm:col-span-2">
                <dt className="text-sm font-medium text-gray-500">Description</dt>
                <dd className="mt-1 text-sm text-gray-900">{category.description || 'No description provided'}</dd>
              </div>
              {category.iconUrl && (
                <div className="sm:col-span-2">
                  <dt className="text-sm font-medium text-gray-500">Icon</dt>
                  <dd className="mt-1 flex items-center space-x-2">
                    <img src={category.iconUrl} alt={category.name} className="w-8 h-8 object-cover rounded" />
                    <span className="text-sm text-gray-900">{category.iconUrl}</span>
                  </dd>
                </div>
              )}
            </dl>
          </Card>
        </div>

        {/* Actions and Stats */}
        <div className="space-y-6">
          {/* Actions */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Actions</h3>
            <div className="space-y-3">
              <Link href={`/admin/categories/${category.id}/edit`}>
                <Button variant="outline" className="w-full justify-start">
                  <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                  </svg>
                  Edit Category
                </Button>
              </Link>
              
              <Button
                variant="outline"
                className="w-full justify-start text-red-600 hover:text-red-700 hover:bg-red-50"
                onClick={handleDeleteCategory}
                disabled={deleteCategory.isPending}
              >
                <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
                {deleteCategory.isPending ? 'Deleting...' : 'Delete Category'}
              </Button>
            </div>
          </Card>

          {/* Stats */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Statistics</h3>
            <div className="space-y-4">
              <div className="text-center">
                <div className="text-2xl font-bold text-blue-600">
                  {category.properties?.length || 0}
                </div>
                <div className="text-sm text-gray-500">Properties</div>
              </div>
              
              <div className="text-center">
                <div className="text-2xl font-bold text-green-600">-</div>
                <div className="text-sm text-gray-500">Active Ads</div>
              </div>
            </div>
          </Card>

          {/* Metadata */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Metadata</h3>
            <dl className="space-y-2">
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">Created</dt>
                <dd className="text-sm text-gray-900">
                  {new Date(category.createdAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit',
                  })}
                </dd>
              </div>
              
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">Modified</dt>
                <dd className="text-sm text-gray-900">
                  {new Date(category.modifiedAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit',
                  })}
                </dd>
              </div>
              
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">ID</dt>
                <dd className="text-xs text-gray-900 font-mono break-all">{category.id}</dd>
              </div>
            </dl>
          </Card>
        </div>
      </div>

      {/* Properties Section */}
      <Card className="p-6">
        <CategoryPropertyManagement 
          properties={category.properties || []}
          onUpdate={handlePropertiesUpdate}
          isLoading={updateCategory.isPending}
        />
      </Card>
    </div>
  );
}