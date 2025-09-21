'use client';

import { useState } from 'react';
import { Clock, CheckCircle, XCircle, Eye, Search, Filter } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { Textarea } from '@/components/ui/textarea';
import { Label } from '@/components/ui/label';
import { Spinner } from '@/components/ui/spinner';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { useAdminOrganizationRequests, useAdminApproveRequest, useAdminRejectRequest, type OrganizationRequestFilters } from '@/hooks/use-admin-organizations';
import { formatDate, formatRelativeTime } from '@/utils/format';
import type { OrganizationRequest } from '@/types';

export default function AdminOrganizationRequestsPage() {
  const [filters, setFilters] = useState<OrganizationRequestFilters>({
    page: 1,
    limit: 20,
  });
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedRequest, setSelectedRequest] = useState<OrganizationRequest | null>(null);
  const [actionType, setActionType] = useState<'approve' | 'reject' | null>(null);
  const [adminComments, setAdminComments] = useState('');

  const { data, isLoading, error } = useAdminOrganizationRequests(filters);
  const approveRequestMutation = useAdminApproveRequest();
  const rejectRequestMutation = useAdminRejectRequest();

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

  const handleViewRequest = (request: OrganizationRequest) => {
    setSelectedRequest(request);
    setActionType(null);
    setAdminComments('');
  };

  const handleActionClick = (request: OrganizationRequest, action: 'approve' | 'reject') => {
    setSelectedRequest(request);
    setActionType(action);
    setAdminComments('');
  };

  const handleApprove = async () => {
    if (!selectedRequest) return;

    try {
      await approveRequestMutation.mutateAsync({
        id: selectedRequest.id,
        data: {
          approvalNotes: adminComments.trim() || undefined,
        },
      });
      setSelectedRequest(null);
      setActionType(null);
      setAdminComments('');
    } catch (error) {
      console.error('Error approving request:', error);
    }
  };

  const handleReject = async () => {
    if (!selectedRequest) return;

    try {
      await rejectRequestMutation.mutateAsync({
        id: selectedRequest.id,
        data: {
          rejectionReason: adminComments.trim() || 'No reason provided',
        },
      });
      setSelectedRequest(null);
      setActionType(null);
      setAdminComments('');
    } catch (error) {
      console.error('Error rejecting request:', error);
    }
  };

  const getStatusBadgeColor = (status: string) => {
    switch (status) {
      case 'Pending':
        return 'bg-yellow-100 text-yellow-800';
      case 'Approved':
        return 'bg-green-100 text-green-800';
      case 'Rejected':
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case 'Pending':
        return <Clock className="w-4 h-4" />;
      case 'Approved':
        return <CheckCircle className="w-4 h-4" />;
      case 'Rejected':
        return <XCircle className="w-4 h-4" />;
      default:
        return <Clock className="w-4 h-4" />;
    }
  };

  if (error) {
    return (
      <Alert variant="destructive">
        <AlertDescription>
          Error loading organization requests: {error.message}
        </AlertDescription>
      </Alert>
    );
  }

  return (
    <div className="space-y-6">
        {/* Header */}
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Organization Requests</h1>
          <p className="text-gray-600">Review and manage organization requests from users</p>
        </div>

        {/* Filters */}
        <Card>
          <CardContent className="p-4">
            <div className="flex flex-col sm:flex-row gap-4">
              {/* Search */}
              <div className="flex-1 relative">
                <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 w-4 h-4" />
                <Input
                  placeholder="Search requests..."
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
                    <SelectItem value="Pending">Pending</SelectItem>
                    <SelectItem value="Approved">Approved</SelectItem>
                    <SelectItem value="Rejected">Rejected</SelectItem>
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
              Showing {data.data.length} of {data.totalCount} requests
            </div>

            {/* Requests List */}
            <div className="space-y-4">
              {data.data.map((request) => (
                <Card key={request.id}>
                  <CardContent className="p-6">
                    <div className="flex items-start justify-between">
                      <div className="flex-1 min-w-0">
                        <div className="flex items-center space-x-3 mb-2">
                          <h3 className="text-lg font-semibold text-gray-900 truncate">
                            {request.organizationName}
                          </h3>
                          <Badge className={`flex items-center space-x-1 ${getStatusBadgeColor(request.status)}`}>
                            {getStatusIcon(request.status)}
                            <span>{request.status}</span>
                          </Badge>
                        </div>
                        
                        <p className="text-gray-600 mb-3 line-clamp-2">
                          {request.description}
                        </p>

                        <div className="flex flex-wrap gap-4 text-sm text-gray-500">
                          <div>
                            <span className="font-medium">Submitted by:</span> {request.user?.fullName}
                          </div>
                          <div>
                            <span className="font-medium">Email:</span> {request.user?.email}
                          </div>
                          <div>
                            <span className="font-medium">Phone:</span> {request.contactPhone}
                          </div>
                          <div>
                            <span className="font-medium">Submitted:</span> {formatRelativeTime(request.createdAt)}
                          </div>
                        </div>
                      </div>

                      <div className="flex items-center space-x-2 ml-4">
                        <Button
                          variant="outline"
                          size="sm"
                          onClick={() => handleViewRequest(request)}
                        >
                          <Eye className="w-4 h-4 mr-2" />
                          View
                        </Button>

                        {request.status === 'Pending' && (
                          <>
                            <Button
                              variant="default"
                              size="sm"
                              onClick={() => handleActionClick(request, 'approve')}
                              disabled={approveRequestMutation.isPending}
                            >
                              <CheckCircle className="w-4 h-4 mr-2" />
                              Approve
                            </Button>
                            <Button
                              variant="destructive"
                              size="sm"
                              onClick={() => handleActionClick(request, 'reject')}
                              disabled={rejectRequestMutation.isPending}
                            >
                              <XCircle className="w-4 h-4 mr-2" />
                              Reject
                            </Button>
                          </>
                        )}
                      </div>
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
            <Clock className="w-16 h-16 text-gray-400 mx-auto mb-4" />
            <h3 className="text-lg font-semibold text-gray-900 mb-2">No Requests</h3>
            <p className="text-gray-600">
              {filters.search || filters.status 
                ? 'No requests match your current filters.'
                : 'No organization requests have been submitted yet.'
              }
            </p>
          </div>
        )}

        {/* Request Details/Action Dialog */}
        <Dialog open={!!selectedRequest} onOpenChange={() => setSelectedRequest(null)}>
          <DialogContent className="max-w-2xl">
            {selectedRequest && (
              <>
                <DialogHeader>
                  <DialogTitle className="flex items-center space-x-2">
                    {actionType === 'approve' && <CheckCircle className="w-5 h-5 text-green-600" />}
                    {actionType === 'reject' && <XCircle className="w-5 h-5 text-red-600" />}
                    {!actionType && <Eye className="w-5 h-5" />}
                    <span>
                      {actionType === 'approve' && 'Approve Request'}
                      {actionType === 'reject' && 'Reject Request'}
                      {!actionType && 'Organization Request Details'}
                    </span>
                  </DialogTitle>
                </DialogHeader>

                <div className="space-y-6">
                  {/* Request Details */}
                  <div className="space-y-4">
                    <div>
                      <Label className="text-sm font-medium text-gray-700">Organization Name</Label>
                      <p className="text-gray-900 font-semibold">{selectedRequest.organizationName}</p>
                    </div>

                    <div>
                      <Label className="text-sm font-medium text-gray-700">Description</Label>
                      <p className="text-gray-900 whitespace-pre-wrap">{selectedRequest.description}</p>
                    </div>

                    <div className="grid grid-cols-2 gap-4">
                      <div>
                        <Label className="text-sm font-medium text-gray-700">Contact Phone</Label>
                        <p className="text-gray-900">{selectedRequest.contactPhone}</p>
                      </div>
                      <div>
                        <Label className="text-sm font-medium text-gray-700">Submitted</Label>
                        <p className="text-gray-900">{formatDate(selectedRequest.createdAt)}</p>
                      </div>
                    </div>

                    <div>
                      <Label className="text-sm font-medium text-gray-700">Requesting User</Label>
                      <div className="text-gray-900">
                        <p className="font-medium">{selectedRequest.user?.fullName}</p>
                        <p className="text-sm text-gray-600">{selectedRequest.user?.email}</p>
                        {selectedRequest.user?.city && (
                          <p className="text-sm text-gray-600">{selectedRequest.user.city}</p>
                        )}
                      </div>
                    </div>

                    {selectedRequest.comments && (
                      <div>
                        <Label className="text-sm font-medium text-gray-700">Additional Comments</Label>
                        <p className="text-gray-900 whitespace-pre-wrap">{selectedRequest.comments}</p>
                      </div>
                    )}

                    {selectedRequest.adminComments && (
                      <div>
                        <Label className="text-sm font-medium text-gray-700">Admin Comments</Label>
                        <p className="text-gray-900 whitespace-pre-wrap">{selectedRequest.adminComments}</p>
                      </div>
                    )}
                  </div>

                  {/* Action Section */}
                  {actionType && (
                    <div className="border-t pt-6">
                      <div className="space-y-4">
                        <div>
                          <Label htmlFor="admin-comments">Admin Comments (Optional)</Label>
                          <Textarea
                            id="admin-comments"
                            value={adminComments}
                            onChange={(e) => setAdminComments(e.target.value)}
                            placeholder={
                              actionType === 'approve' 
                                ? 'Add any comments for the approval...'
                                : 'Explain why this request is being rejected...'
                            }
                            rows={3}
                          />
                        </div>

                        <div className="flex justify-end space-x-3">
                          <Button
                            variant="outline"
                            onClick={() => {
                              setActionType(null);
                              setAdminComments('');
                            }}
                          >
                            Cancel
                          </Button>
                          
                          {actionType === 'approve' ? (
                            <Button
                              onClick={handleApprove}
                              disabled={approveRequestMutation.isPending}
                            >
                              {approveRequestMutation.isPending ? (
                                <>
                                  <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                                  Approving...
                                </>
                              ) : (
                                <>
                                  <CheckCircle className="w-4 h-4 mr-2" />
                                  Approve Request
                                </>
                              )}
                            </Button>
                          ) : (
                            <Button
                              variant="destructive"
                              onClick={handleReject}
                              disabled={rejectRequestMutation.isPending}
                            >
                              {rejectRequestMutation.isPending ? (
                                <>
                                  <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                                  Rejecting...
                                </>
                              ) : (
                                <>
                                  <XCircle className="w-4 h-4 mr-2" />
                                  Reject Request
                                </>
                              )}
                            </Button>
                          )}
                        </div>
                      </div>
                    </div>
                  )}
                </div>

                {/* Error Display */}
                {(approveRequestMutation.error || rejectRequestMutation.error) && (
                  <Alert variant="destructive">
                    <AlertDescription>
                      {approveRequestMutation.error?.error || rejectRequestMutation.error?.error || 'An error occurred'}
                    </AlertDescription>
                  </Alert>
                )}
              </>
            )}
          </DialogContent>
        </Dialog>
    </div>
  );
}