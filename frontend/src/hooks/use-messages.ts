import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import { useAuthStore } from '@/stores/auth-store';
import type { Message, Conversation } from '@/types';

// Message hooks

export interface StartConversationRequest {
  recipientId: string;
  adId?: string;
  initialMessage: string;
}

export interface SendMessageRequest {
  conversationId: string;
  content: string;
  messageType?: 'text' | 'image';
}

export interface ConversationListResponse {
  conversations: Conversation[];
  totalCount: number;
  unreadCount: number;
}

export interface ConversationResponse {
  conversation: Conversation;
  messages: Message[];
  totalMessages: number;
}

export function useConversations() {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['conversations'],
    queryFn: async () => {
      const response = await apiClient.get<ConversationListResponse>(API_ENDPOINTS.MESSAGES.CONVERSATIONS);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch conversations');
      }
      
      return response.data!;
    },
    enabled: isAuthenticated,
  });
}

export function useConversation(conversationId: string, enabled = true) {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['conversation', conversationId],
    queryFn: async () => {
      const response = await apiClient.get<ConversationResponse>(
        API_ENDPOINTS.MESSAGES.CONVERSATION(conversationId)
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch conversation');
      }
      
      return response.data!;
    },
    enabled: !!conversationId && enabled && isAuthenticated,
    refetchInterval: 5000, // Poll for new messages every 5 seconds
  });
}

export function useStartConversation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (data: StartConversationRequest) => {
      const response = await apiClient.post<Conversation>(
        API_ENDPOINTS.MESSAGES.START_CONVERSATION,
        data
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to start conversation');
      }
      
      return response.data!;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['conversations'] });
    },
  });
}

export function useSendMessage() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (data: SendMessageRequest) => {
      const response = await apiClient.post<Message>(API_ENDPOINTS.MESSAGES.SEND, data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to send message');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['conversations'] });
      queryClient.invalidateQueries({ queryKey: ['conversation', data.conversationId] });
    },
  });
}

export function useMarkAsRead() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (conversationId: string) => {
      const response = await apiClient.put(
        API_ENDPOINTS.MESSAGES.MARK_READ(conversationId),
        {}
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to mark messages as read');
      }
      
      return response.data;
    },
    onSuccess: (_, conversationId) => {
      queryClient.invalidateQueries({ queryKey: ['conversations'] });
      queryClient.invalidateQueries({ queryKey: ['conversation', conversationId] });
    },
  });
}

// Hook for getting unread message count
export function useUnreadCount() {
  const { data } = useConversations();
  return data?.unreadCount || 0;
}