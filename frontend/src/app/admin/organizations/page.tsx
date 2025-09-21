'use client';

import { useState } from 'react';
import { Building2, Plus, Search, Filter } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Spinner } from '@/components/ui/spinner';
import { useAdminOrganizations } from '@/hooks/use-admin-organizations';
import { formatDate } from '@/utils/format';
import Link from 'next/link';
import type { OrganizationFilters } from '@/types';

export default function AdminOrganizationsPage() {
  const [filters, setFilters] = useState<OrganizationFilters>({
    page: 1,
    limit: 20,
  });
  const [searchTerm, setSearchTerm] = useState('');

  const { data, isLoading, error } = useAdminOrganizations(filters);

  const handleSearch = (term: string) => {
    setSearchTerm(term);
    setFilters(prev => ({ ...prev, search: term || undefined, page: 1 }));
  };

  const handleStatusFilter = (status: string) => {
    setFilters(prev => ({ 
      ...prev, 
      status: status === 'all' ? undefined : status as any,
      page: 1 
    }));
  };

  const getStatusBadgeColor = (status: string) => {
    switch (status) {
      case 'Active':
        return 'bg-green-100 text-green-800';
      case 'PendingApproval':
        return 'bg-yellow-100 text-yellow-800';
      case 'Suspended':
        return 'bg-red-100 text-red-800';
      case 'Draft':
        return 'bg-gray-100 text-gray-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  if (error) {
    return (
      <div className="text-center py-12">
        <p className="text-red-600">Error loading organizations: {error.message}</p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
        {/* Header */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Organizations</h1>
            <p className="text-gray-600">Manage organizations and their members</p>
          </div>
          <Button asChild>
            <Link href="/admin/organizations/new">
              <Plus className="w-4 h-4 mr-2" />
              New Organization
            </Link>
          </Button>
        </div>

        {/* Filters */}
        <Card>
          <CardContent className="p-4">
            <div className="flex flex-col sm:flex-row gap-4">
              {/* Search */}
              <div className="flex-1 relative">
                <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 w-4 h-4" />
                <Input
                  placeholder="Search organizations..."
                  value={searchTerm}
                  onChange={(e) => handleSearch(e.target.value)}
                  className="pl-10"
                />
              </div>

              {/* Status Filter */}
              <div className="w-full sm:w-48">
                <Select
                  value={filters.status || 'all'}
                  onValueChange={handleStatusFilter}
                >
                  <SelectTrigger>
                    <Filter className="w-4 h-4 mr-2" />
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="all">All Status</SelectItem>
                    <SelectItem value="Active">Active</SelectItem>
                    <SelectItem value="PendingApproval">Pending Approval</SelectItem>
                    <SelectItem value="Suspended">Suspended</SelectItem>
                    <SelectItem value="Draft">Draft</SelectItem>
                    <SelectItem value="Inactive">Inactive</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>
          </CardContent>
        </Card>

        {/* Results */}
        {isLoading ? (
          <div className="flex justify-center py-12">
            <Spinner size="lg" />
          </div>
        ) : data?.data && data.data.length > 0 ? (
          <>
            {/* Summary */}
            <div className="text-sm text-gray-600">
              Showing {data.data.length} of {data.totalCount} organizations
            </div>

            {/* Organizations Grid */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {data.data.map((org) => (
                <Card key={org.id} className="hover:shadow-md transition-shadow">
                  <CardHeader>
                    <div className="flex items-start justify-between">
                      <div className="flex items-center space-x-3 min-w-0 flex-1">
                        <div className="flex-shrink-0 w-12 h-12">
                          {org.logoUrl ? (
                            <img
                              src={org.logoUrl}
                              alt={`${org.name} logo`}
                              className="w-full h-full object-contain rounded border"
                            />
                          ) : (
                            <div className="w-full h-full bg-gray-100 rounded border flex items-center justify-center">
                              <Building2 className="w-6 h-6 text-gray-400" />
                            </div>
                          )}
                        </div>
                        <div className="min-w-0 flex-1">
                          <CardTitle className="text-lg truncate">{org.name}</CardTitle>
                          <Badge className={`text-xs ${getStatusBadgeColor(org.status)}`}>
                            {org.status}
                          </Badge>
                        </div>
                      </div>
                    </div>
                  </CardHeader>
                  
                  <CardContent className="space-y-4">
                    <p className="text-sm text-gray-600 line-clamp-2">
                      {org.description}
                    </p>

                    <div className="space-y-2 text-xs text-gray-500">
                      <div className="flex justify-between">
                        <span>Members:</span>
                        <span className="font-medium">{org.memberCount || 0}</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Created:</span>
                        <span className="font-medium">{formatDate(org.createdAt)}</span>
                      </div>
                      {(org.city || org.country) && (
                        <div className="flex justify-between">
                          <span>Location:</span>
                          <span className="font-medium truncate">
                            {[org.city, org.country].filter(Boolean).join(', ')}
                          </span>
                        </div>
                      )}
                      {org.contactPhone && (
                        <div className="flex justify-between">
                          <span>Phone:</span>
                          <span className="font-medium">{org.contactPhone}</span>
                        </div>
                      )}
                    </div>

                    <div className="pt-2">
                      <Button asChild variant="outline" className="w-full">
                        <Link href={`/admin/organizations/${org.id}`}>
                          View Details
                        </Link>
                      </Button>
                    </div>
                  </CardContent>
                </Card>
              ))}
            </div>

            {/* Pagination */}
            {data.totalPages > 1 && (
              <div className="flex justify-center space-x-2">
                <Button
                  variant="outline"
                  disabled={filters.page === 1}
                  onClick={() => setFilters(prev => ({ ...prev, page: (prev.page || 1) - 1 }))}
                >
                  Previous
                </Button>
                <span className="flex items-center px-4 text-sm text-gray-600">
                  Page {filters.page} of {data.totalPages}
                </span>
                <Button
                  variant="outline"
                  disabled={filters.page === data.totalPages}
                  onClick={() => setFilters(prev => ({ ...prev, page: (prev.page || 1) + 1 }))}
                >
                  Next
                </Button>
              </div>
            )}
          </>
        ) : (
          <div className="text-center py-12">
            <Building2 className="w-16 h-16 text-gray-400 mx-auto mb-4" />
            <h3 className="text-lg font-semibold text-gray-900 mb-2">No Organizations</h3>
            <p className="text-gray-600 mb-6">
              {filters.search || filters.status 
                ? 'No organizations match your current filters.'
                : 'No organizations have been created yet.'
              }
            </p>
            <Button asChild>
              <Link href="/admin/organizations/new">
                <Plus className="w-4 h-4 mr-2" />
                Create First Organization
              </Link>
            </Button>
          </div>
        )}
    </div>
  );
}