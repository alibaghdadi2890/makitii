'use client';

import { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Card, CardContent } from '@/components/ui/card';
import { useCategories } from '@/hooks/use-categories';
import { useMyOrganizations } from '@/hooks/use-organizations';
import type { SearchFilters, Category, Organization } from '@/types';

interface SearchFiltersProps {
  onFiltersChange: (filters: SearchFilters) => void;
  initialFilters?: SearchFilters;
}

export function SearchFilters({ onFiltersChange, initialFilters }: SearchFiltersProps) {
  const [isExpanded, setIsExpanded] = useState(false);
  const [selectedCategory, setSelectedCategory] = useState<Category | null>(null);
  const [selectedOrganization, setSelectedOrganization] = useState<Organization | null>(null);
  const { data: categories = [] } = useCategories();
  const { data: organizations = [] } = useMyOrganizations();

  const { register, handleSubmit, reset, watch, setValue } = useForm<SearchFilters>({
    defaultValues: initialFilters,
  });

  const watchedCategoryId = watch('categoryId');
  const watchedOrganizationId = watch('organizationId');
  const watchedDateRange = watch('dateRange');

  // Update selected category when categoryId changes
  useEffect(() => {
    if (watchedCategoryId) {
      const category = categories.find(c => c.id === watchedCategoryId);
      setSelectedCategory(category || null);
    } else {
      setSelectedCategory(null);
    }
  }, [watchedCategoryId, categories]);

  // Update selected organization when organizationId changes
  useEffect(() => {
    if (watchedOrganizationId) {
      const organization = organizations.find(o => o.id === watchedOrganizationId);
      setSelectedOrganization(organization || null);
    } else {
      setSelectedOrganization(null);
    }
  }, [watchedOrganizationId, organizations]);

  const onSubmit = (data: SearchFilters) => {
    // Clean up empty strings and prepare data
    const cleanedData = Object.fromEntries(
      Object.entries(data).filter(([_, value]) => {
        if (value === '' || value === undefined || value === null) return false;
        if (typeof value === 'boolean') return true;
        if (typeof value === 'number') return !isNaN(value);
        return true;
      })
    );

    // Handle custom date range
    if (cleanedData.dateRange === 'custom') {
      if (!cleanedData.customDateFrom || !cleanedData.customDateTo) {
        delete cleanedData.dateRange;
        delete cleanedData.customDateFrom;
        delete cleanedData.customDateTo;
      }
    } else {
      delete cleanedData.customDateFrom;
      delete cleanedData.customDateTo;
    }

    // Handle organization ad filtering
    if (cleanedData.isOrganizationAd && !cleanedData.organizationId) {
      // If "organization ads only" is checked but no specific organization is selected,
      // we keep the isOrganizationAd flag to filter for any organization ads
    } else if (cleanedData.organizationId) {
      // If a specific organization is selected, remove the general flag
      delete cleanedData.isOrganizationAd;
    }

    onFiltersChange(cleanedData);
  };

  const handleReset = () => {
    reset();
    setSelectedCategory(null);
    setSelectedOrganization(null);
    onFiltersChange({});
  };

  const handleQuickFilter = (filters: Partial<SearchFilters>) => {
    Object.entries(filters).forEach(([key, value]) => {
      setValue(key as keyof SearchFilters, value);
    });
    handleSubmit(onSubmit)();
  };

  return (
    <div className="space-y-4">
      {/* Quick Filters */}
      <Card>
        <CardContent className="p-4">
          <h3 className="text-sm font-medium text-gray-900 mb-3">Quick Filters</h3>
          <div className="flex flex-wrap gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleQuickFilter({ hasImages: true })}
            >
              With Photos
            </Button>
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleQuickFilter({ hasPrice: true })}
            >
              Priced Items
            </Button>
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleQuickFilter({ dateRange: 'today' })}
            >
              Posted Today
            </Button>
            <Button
              variant="outline"
              size="sm"
              onClick={() => handleQuickFilter({ dateRange: 'week' })}
            >
              This Week
            </Button>
            {organizations.length > 0 && (
              <Button
                variant="outline"
                size="sm"
                onClick={() => handleQuickFilter({ isOrganizationAd: true })}
              >
                Organization Ads
              </Button>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Main Search Form */}
      <Card>
        <CardContent className="p-6">
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            {/* Search Query */}
            <div>
              <Label htmlFor="query">Search</Label>
              <Input
                id="query"
                placeholder="What are you looking for?"
                {...register('query')}
              />
            </div>

            {/* Sort By */}
            <div>
              <Label htmlFor="sortBy">Sort By</Label>
              <select
                id="sortBy"
                className="w-full h-10 px-3 py-2 border border-gray-300 rounded-md bg-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                {...register('sortBy')}
              >
                <option value="">Relevance</option>
                <option value="newest">Newest First</option>
                <option value="oldest">Oldest First</option>
                <option value="price_low_high">Price: Low to High</option>
                <option value="price_high_low">Price: High to Low</option>
                <option value="title_a_z">Title: A to Z</option>
                <option value="title_z_a">Title: Z to A</option>
              </select>
            </div>

            {/* Toggle Advanced Filters */}
            <Button
              type="button"
              variant="ghost"
              size="sm"
              onClick={() => setIsExpanded(!isExpanded)}
              className="p-0 h-auto font-normal text-blue-600 hover:text-blue-700"
            >
              {isExpanded ? 'Hide' : 'Show'} advanced filters
            </Button>

            {/* Advanced Filters */}
            {isExpanded && (
              <div className="space-y-4 pt-4 border-t">
                {/* Category */}
                <div>
                  <Label htmlFor="categoryId">Category</Label>
                  <select
                    id="categoryId"
                    className="w-full h-10 px-3 py-2 border border-gray-300 rounded-md bg-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                    {...register('categoryId')}
                  >
                    <option value="">All categories</option>
                    {categories.map((category) => (
                      <option key={category.id} value={category.id}>
                        {category.name}
                      </option>
                    ))}
                  </select>
                </div>

                {/* Organization Filter */}
                {organizations.length > 0 && (
                  <div>
                    <Label htmlFor="organizationId">Organization</Label>
                    <select
                      id="organizationId"
                      className="w-full h-10 px-3 py-2 border border-gray-300 rounded-md bg-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      {...register('organizationId')}
                    >
                      <option value="">All ads</option>
                      {organizations.map((organization) => (
                        <option key={organization.id} value={organization.id}>
                          {organization.name}
                        </option>
                      ))}
                    </select>
                  </div>
                )}

                {/* Category Properties */}
                {selectedCategory && selectedCategory.properties && selectedCategory.properties.length > 0 && (
                  <div className="space-y-3">
                    <Label className="text-sm font-medium text-gray-700">Category Filters</Label>
                    {selectedCategory.properties.map((property) => (
                      <div key={property.id}>
                        <Label htmlFor={`property_${property.id}`} className="text-xs text-gray-600">
                          {property.name}
                        </Label>
                        {property.type === 'dropdown' && property.options ? (
                          <select
                            id={`property_${property.id}`}
                            className="w-full h-9 px-2 py-1 border border-gray-300 rounded text-sm focus:outline-none focus:ring-1 focus:ring-blue-500 focus:border-blue-500"
                            {...register(`properties.${property.id}`)}
                          >
                            <option value="">Any {property.name}</option>
                            {property.options.map((option) => (
                              <option key={option} value={option}>
                                {option}
                              </option>
                            ))}
                          </select>
                        ) : property.type === 'boolean' ? (
                          <select
                            id={`property_${property.id}`}
                            className="w-full h-9 px-2 py-1 border border-gray-300 rounded text-sm focus:outline-none focus:ring-1 focus:ring-blue-500 focus:border-blue-500"
                            {...register(`properties.${property.id}`)}
                          >
                            <option value="">Any</option>
                            <option value="true">Yes</option>
                            <option value="false">No</option>
                          </select>
                        ) : (
                          <Input
                            id={`property_${property.id}`}
                            placeholder={`Enter ${property.name.toLowerCase()}`}
                            size="sm"
                            {...register(`properties.${property.id}`)}
                          />
                        )}
                      </div>
                    ))}
                  </div>
                )}

                {/* Price Range */}
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <Label htmlFor="minPrice">Min Price</Label>
                    <Input
                      id="minPrice"
                      type="number"
                      placeholder="0"
                      {...register('minPrice', { valueAsNumber: true })}
                    />
                  </div>
                  <div>
                    <Label htmlFor="maxPrice">Max Price</Label>
                    <Input
                      id="maxPrice"
                      type="number"
                      placeholder="Any"
                      {...register('maxPrice', { valueAsNumber: true })}
                    />
                  </div>
                </div>

                {/* Location */}
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <Label htmlFor="city">City</Label>
                    <Input
                      id="city"
                      placeholder="Any city"
                      {...register('city')}
                    />
                  </div>
                  <div>
                    <Label htmlFor="country">Country</Label>
                    <Input
                      id="country"
                      placeholder="Any country"
                      {...register('country')}
                    />
                  </div>
                </div>

                {/* Date Range */}
                <div>
                  <Label htmlFor="dateRange">Posted</Label>
                  <select
                    id="dateRange"
                    className="w-full h-10 px-3 py-2 border border-gray-300 rounded-md bg-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                    {...register('dateRange')}
                  >
                    <option value="">Any time</option>
                    <option value="today">Today</option>
                    <option value="week">This week</option>
                    <option value="month">This month</option>
                    <option value="year">This year</option>
                    <option value="custom">Custom range</option>
                  </select>
                </div>

                {/* Custom Date Range */}
                {watchedDateRange === 'custom' && (
                  <div className="grid grid-cols-2 gap-4">
                    <div>
                      <Label htmlFor="customDateFrom">From Date</Label>
                      <Input
                        id="customDateFrom"
                        type="date"
                        {...register('customDateFrom')}
                      />
                    </div>
                    <div>
                      <Label htmlFor="customDateTo">To Date</Label>
                      <Input
                        id="customDateTo"
                        type="date"
                        {...register('customDateTo')}
                      />
                    </div>
                  </div>
                )}

                {/* Additional Filters */}
                <div className="space-y-3">
                  <Label className="text-sm font-medium text-gray-700">Additional Filters</Label>
                  
                  <label className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                      {...register('hasImages')}
                    />
                    <span className="text-sm text-gray-700">Has photos</span>
                  </label>
                  
                  <label className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                      {...register('hasPrice')}
                    />
                    <span className="text-sm text-gray-700">Has price listed</span>
                  </label>
                  
                  {organizations.length > 0 && (
                    <label className="flex items-center space-x-2">
                      <input
                        type="checkbox"
                        className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                        {...register('isOrganizationAd')}
                      />
                      <span className="text-sm text-gray-700">Organization ads only</span>
                    </label>
                  )}
                </div>
              </div>
            )}

            {/* Action Buttons */}
            <div className="flex gap-3 pt-4">
              <Button type="submit" variant="primary" className="flex-1">
                Search
              </Button>
              <Button type="button" variant="outline" onClick={handleReset}>
                Reset
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>

      {/* Active Filters Display */}
      {initialFilters && Object.keys(initialFilters).length > 0 && (
        <Card>
          <CardContent className="p-4">
            <div className="flex items-center justify-between mb-2">
              <h3 className="text-sm font-medium text-gray-900">Active Filters</h3>
              <Button variant="ghost" size="sm" onClick={handleReset}>
                Clear All
              </Button>
            </div>
            <div className="flex flex-wrap gap-2">
              {Object.entries(initialFilters).map(([key, value]) => {
                if (!value || key === 'page' || key === 'limit') return null;
                
                let displayValue = value;
                let displayKey = key;
                
                if (key === 'categoryId') {
                  const category = categories.find(c => c.id === value);
                  displayValue = category?.name || value;
                  displayKey = 'Category';
                } else if (key === 'organizationId') {
                  const organization = organizations.find(o => o.id === value);
                  displayValue = organization?.name || value;
                  displayKey = 'Organization';
                } else if (key === 'isOrganizationAd' && value) {
                  displayKey = 'Organization';
                  displayValue = 'Ads Only';
                }
                
                return (
                  <span
                    key={key}
                    className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800"
                  >
                    {displayKey}: {String(displayValue)}
                  </span>
                );
              })}
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}