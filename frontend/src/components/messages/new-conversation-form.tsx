'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { FormField } from '@/components/forms/form-field';
import { useStartConversation } from '@/hooks/use-messages';
import type { Conversation } from '@/types';

const newConversationSchema = z.object({
  recipientId: z.string().min(1, 'Recipient is required'),
  initialMessage: z.string().min(1, 'Message is required').max(1000, 'Message is too long'),
});

type NewConversationFormData = z.infer<typeof newConversationSchema>;

interface NewConversationFormProps {
  recipientId?: string;
  recipientName?: string;
  adId?: string;
  adTitle?: string;
  onSuccess?: (conversation: Conversation) => void;
  onCancel?: () => void;
}

export function NewConversationForm({
  recipientId,
  recipientName,
  adId,
  adTitle,
  onSuccess,
  onCancel,
}: NewConversationFormProps) {
  const startConversation = useStartConversation();

  const form = useForm<NewConversationFormData>({
    resolver: zodResolver(newConversationSchema),
    defaultValues: {
      recipientId: recipientId || '',
      initialMessage: '',
    },
  });

  const onSubmit = async (data: NewConversationFormData) => {
    try {
      const conversation = await startConversation.mutateAsync({
        recipientId: data.recipientId,
        adId,
        initialMessage: data.initialMessage,
      });
      
      form.reset();
      onSuccess?.(conversation);
    } catch (error) {
      console.error('Failed to start conversation:', error);
    }
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>
          {recipientName ? `Send Message to ${recipientName}` : 'New Message'}
        </CardTitle>
        {adTitle && (
          <p className="text-sm text-gray-600">
            Regarding: <span className="font-medium">{adTitle}</span>
          </p>
        )}
      </CardHeader>
      
      <CardContent>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">
          {/* Recipient ID (if not pre-filled) */}
          {!recipientId && (
            <FormField
              label="Recipient ID"
              required
              error={form.formState.errors.recipientId?.message}
              description="Enter the user ID you want to message"
            >
              <Input
                {...form.register('recipientId')}
                placeholder="Enter recipient user ID"
                className={form.formState.errors.recipientId ? 'border-red-500' : ''}
              />
            </FormField>
          )}

          {/* Message */}
          <FormField
            label="Message"
            required
            error={form.formState.errors.initialMessage?.message}
          >
            <Textarea
              {...form.register('initialMessage')}
              placeholder="Type your message here..."
              rows={4}
              className={form.formState.errors.initialMessage ? 'border-red-500' : ''}
            />
            <div className="text-xs text-gray-500 mt-1">
              {form.watch('initialMessage')?.length || 0} / 1000 characters
            </div>
          </FormField>

          {/* Guidelines */}
          <div className="bg-blue-50 p-4 rounded-lg">
            <h4 className="text-sm font-medium text-blue-900 mb-2">Messaging Guidelines</h4>
            <ul className="text-xs text-blue-800 space-y-1">
              <li>• Be respectful and professional</li>
              <li>• Stay on topic related to the ad or transaction</li>
              <li>• Don't share personal information like phone numbers or addresses in messages</li>
              <li>• Report any suspicious or inappropriate messages</li>
            </ul>
          </div>

          {/* Action Buttons */}
          <div className="flex space-x-3">
            <Button
              type="submit"
              disabled={startConversation.isPending || !form.formState.isValid}
              className="flex-1"
            >
              {startConversation.isPending ? 'Sending...' : 'Send Message'}
            </Button>
            {onCancel && (
              <Button type="button" variant="outline" onClick={onCancel}>
                Cancel
              </Button>
            )}
          </div>
        </form>
      </CardContent>
    </Card>
  );
}