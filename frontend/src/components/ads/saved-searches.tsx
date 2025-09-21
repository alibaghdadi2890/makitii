'use client';

import { useState } from 'react';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { FormField } from '@/components/forms/form-field';
import type { SearchFilters } from '@/types';

interface SavedSearch {
  id: string;
  name: string;
  filters: SearchFilters;
  createdAt: string;
  notificationEnabled: boolean;
}

interface SavedSearchesProps {
  onLoadSearch: (filters: SearchFilters) => void;
  currentFilters?: SearchFilters;
}

export function SavedSearches({ onLoadSearch, currentFilters }: SavedSearchesProps) {
  const [savedSearches, setSavedSearches] = useState<SavedSearch[]>(() => {
    if (typeof window !== 'undefined') {
      const stored = localStorage.getItem('makitii_saved_searches');
      return stored ? JSON.parse(stored) : [];
    }
    return [];
  });
  const [showSaveForm, setShowSaveForm] = useState(false);
  const [searchName, setSearchName] = useState('');
  const [notificationEnabled, setNotificationEnabled] = useState(false);

  const saveSavedSearches = (searches: SavedSearch[]) => {
    setSavedSearches(searches);
    if (typeof window !== 'undefined') {
      localStorage.setItem('makitii_saved_searches', JSON.stringify(searches));
    }
  };

  const saveCurrentSearch = () => {
    if (!searchName.trim() || !currentFilters || Object.keys(currentFilters).length === 0) {
      return;
    }

    const newSearch: SavedSearch = {
      id: Date.now().toString(),
      name: searchName.trim(),
      filters: { ...currentFilters },
      createdAt: new Date().toISOString(),
      notificationEnabled,
    };

    const updatedSearches = [...savedSearches, newSearch];
    saveSavedSearches(updatedSearches);
    
    setSearchName('');
    setNotificationEnabled(false);
    setShowSaveForm(false);
  };

  const deleteSearch = (id: string) => {
    if (confirm('Are you sure you want to delete this saved search?')) {
      const updatedSearches = savedSearches.filter(s => s.id !== id);
      saveSavedSearches(updatedSearches);
    }
  };

  const toggleNotification = (id: string) => {
    const updatedSearches = savedSearches.map(search =>
      search.id === id 
        ? { ...search, notificationEnabled: !search.notificationEnabled }
        : search
    );
    saveSavedSearches(updatedSearches);
  };

  const getSearchSummary = (filters: SearchFilters) => {
    const parts = [];
    if (filters.query) parts.push(`"${filters.query}"`);
    if (filters.categoryId) parts.push('in category');
    if (filters.minPrice || filters.maxPrice) {
      if (filters.minPrice && filters.maxPrice) {
        parts.push(`$${filters.minPrice}-$${filters.maxPrice}`);
      } else if (filters.minPrice) {
        parts.push(`min $${filters.minPrice}`);
      } else {
        parts.push(`max $${filters.maxPrice}`);
      }
    }
    if (filters.city) parts.push(`in ${filters.city}`);
    if (filters.hasImages) parts.push('with photos');
    if (filters.dateRange) parts.push(`posted ${filters.dateRange}`);
    
    return parts.length > 0 ? parts.join(', ') : 'All ads';
  };

  const hasValidFilters = currentFilters && Object.keys(currentFilters).length > 0;

  return (
    <Card>
      <CardContent className="p-6">
        <div className="flex items-center justify-between mb-4">
          <h3 className="text-lg font-semibold text-gray-900">Saved Searches</h3>
          {hasValidFilters && !showSaveForm && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => setShowSaveForm(true)}
            >
              Save Current Search
            </Button>
          )}
        </div>

        {/* Save Search Form */}
        {showSaveForm && (
          <div className="mb-6 p-4 border border-gray-200 rounded-lg bg-gray-50">
            <FormField
              label="Search Name"
              required
            >
              <Input
                value={searchName}
                onChange={(e) => setSearchName(e.target.value)}
                placeholder="Enter a name for this search"
              />
            </FormField>

            <div className="mt-3">
              <label className="flex items-center space-x-2">
                <input
                  type="checkbox"
                  checked={notificationEnabled}
                  onChange={(e) => setNotificationEnabled(e.target.checked)}
                  className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                />
                <span className="text-sm text-gray-700">
                  Get notified when new ads match this search
                </span>
              </label>
            </div>

            <div className="flex gap-2 mt-4">
              <Button
                onClick={saveCurrentSearch}
                disabled={!searchName.trim()}
                size="sm"
              >
                Save Search
              </Button>
              <Button
                variant="outline"
                onClick={() => {
                  setShowSaveForm(false);
                  setSearchName('');
                  setNotificationEnabled(false);
                }}
                size="sm"
              >
                Cancel
              </Button>
            </div>
          </div>
        )}

        {/* Saved Searches List */}
        {savedSearches.length === 0 ? (
          <div className="text-center py-8 text-gray-500">
            <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 5a2 2 0 012-2h10a2 2 0 012 2v16l-7-3.5L5 21V5z" />
            </svg>
            <p>No saved searches yet</p>
            <p className="text-sm mt-1">
              {hasValidFilters 
                ? 'Click "Save Current Search" to save your current filters'
                : 'Apply some filters and save your search for quick access later'
              }
            </p>
          </div>
        ) : (
          <div className="space-y-3">
            {savedSearches.map((search) => (
              <div
                key={search.id}
                className="p-3 border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors"
              >
                <div className="flex items-start justify-between">
                  <div className="flex-1 min-w-0">
                    <h4 className="text-sm font-medium text-gray-900 truncate">
                      {search.name}
                    </h4>
                    <p className="text-xs text-gray-500 mt-1">
                      {getSearchSummary(search.filters)}
                    </p>
                    <p className="text-xs text-gray-400 mt-1">
                      Saved {new Date(search.createdAt).toLocaleDateString()}
                    </p>
                  </div>
                  
                  <div className="flex items-center space-x-2 ml-4">
                    {search.notificationEnabled && (
                      <svg className="w-4 h-4 text-blue-500" fill="currentColor" viewBox="0 0 20 20">
                        <path d="M10 2a6 6 0 00-6 6v3.586l-.707.707A1 1 0 004 14h12a1 1 0 00.707-1.707L16 11.586V8a6 6 0 00-6-6zM10 18a3 3 0 01-3-3h6a3 3 0 01-3 3z" />
                      </svg>
                    )}
                    
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => onLoadSearch(search.filters)}
                      className="text-blue-600 hover:text-blue-700"
                    >
                      Load
                    </Button>
                    
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => toggleNotification(search.id)}
                      className="text-gray-600 hover:text-gray-700"
                    >
                      {search.notificationEnabled ? (
                        <svg className="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                          <path d="M10 2a6 6 0 00-6 6v3.586l-.707.707A1 1 0 004 14h12a1 1 0 00.707-1.707L16 11.586V8a6 6 0 00-6-6zM10 18a3 3 0 01-3-3h6a3 3 0 01-3 3z" />
                        </svg>
                      ) : (
                        <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 17h5l-5 5v-5zM4.828 4.828a9 9 0 0112.344 0M9 9a9 9 0 0110.125 10.125M9 9L4.828 4.828M9 9h.01" />
                        </svg>
                      )}
                    </Button>
                    
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => deleteSearch(search.id)}
                      className="text-red-600 hover:text-red-700"
                    >
                      <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                      </svg>
                    </Button>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  );
}