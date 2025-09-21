'use client';

import { useState } from 'react';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { ConversationsList } from '@/components/messages/conversations-list';
import { ChatInterface } from '@/components/messages/chat-interface';
import { NewConversationForm } from '@/components/messages/new-conversation-form';
import { useAuthStore } from '@/stores/auth-store';
import type { Conversation } from '@/types';

export default function MessagesPage() {
  const { user } = useAuthStore();
  const [selectedConversation, setSelectedConversation] = useState<Conversation | null>(null);
  const [showNewMessage, setShowNewMessage] = useState(false);

  if (!user) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-600">Please log in to view your messages.</p>
      </div>
    );
  }

  const handleConversationStart = (conversation: Conversation) => {
    setSelectedConversation(conversation);
    setShowNewMessage(false);
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Messages</h1>
          <p className="mt-2 text-gray-600">
            Communicate with other users
          </p>
        </div>
        <Button onClick={() => setShowNewMessage(true)}>
          New Message
        </Button>
      </div>

      {/* Content */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 h-[600px]">
        {/* Conversations List */}
        <div className="lg:col-span-1">
          <ConversationsList
            onSelectConversation={setSelectedConversation}
            selectedConversationId={selectedConversation?.id}
          />
        </div>

        {/* Chat Interface or Empty State */}
        <div className="lg:col-span-2">
          {showNewMessage ? (
            <NewConversationForm
              onSuccess={handleConversationStart}
              onCancel={() => setShowNewMessage(false)}
            />
          ) : selectedConversation ? (
            <ChatInterface conversation={selectedConversation} />
          ) : (
            <Card className="h-full">
              <CardContent className="p-6">
                <div className="flex items-center justify-center h-full text-center">
                  <div>
                    <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
                    </svg>
                    <h3 className="text-lg font-medium text-gray-900 mb-2">
                      Select a conversation
                    </h3>
                    <p className="text-gray-600 mb-4">
                      Choose a conversation from the list to start messaging
                    </p>
                    <Button onClick={() => setShowNewMessage(true)}>
                      Start New Conversation
                    </Button>
                  </div>
                </div>
              </CardContent>
            </Card>
          )}
        </div>
      </div>

      {/* Message Guidelines */}
      <Card>
        <CardContent className="p-6">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Messaging Guidelines</h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div>
              <h4 className="font-medium text-gray-900 mb-2">Do's</h4>
              <ul className="text-sm text-gray-600 space-y-1">
                <li>• Be respectful and professional</li>
                <li>• Stay on topic related to the ad</li>
                <li>• Respond promptly to messages</li>
                <li>• Use clear and concise language</li>
                <li>• Negotiate fairly and honestly</li>
              </ul>
            </div>
            <div>
              <h4 className="font-medium text-gray-900 mb-2">Don'ts</h4>
              <ul className="text-sm text-gray-600 space-y-1">
                <li>• Share personal information like phone numbers</li>
                <li>• Use inappropriate or offensive language</li>
                <li>• Spam or send unsolicited messages</li>
                <li>• Attempt to conduct transactions outside the platform</li>
                <li>• Share suspicious links or files</li>
              </ul>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}