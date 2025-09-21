import { z } from 'zod';

export const createAdSchema = z.object({
  title: z
    .string()
    .min(3, 'Title must be at least 3 characters')
    .max(100, 'Title must be less than 100 characters')
    .trim(),
  
  description: z
    .string()
    .min(10, 'Description must be at least 10 characters')
    .max(5000, 'Description must be less than 5000 characters')
    .trim(),
  
  price: z
    .number()
    .min(0, 'Price must be positive')
    .optional()
    .nullable(),
  
  currency: z
    .string()
    .length(3, 'Currency must be a 3-letter code')
    .optional()
    .nullable(),

  isPriceNegotiable: z
    .boolean()
    .optional(),
  
  contactPhone: z
    .string()
    .regex(/^\+?[\d\s\-\(\)]{10,}$/, 'Please enter a valid phone number')
    .optional()
    .nullable(),
  
  contactEmail: z
    .string()
    .email('Please enter a valid email address')
    .optional()
    .nullable(),
  
  location: z
    .string()
    .max(200, 'Location must be less than 200 characters')
    .optional()
    .nullable(),
  
  city: z
    .string()
    .max(100, 'City must be less than 100 characters')
    .optional()
    .nullable(),
  
  country: z
    .string()
    .max(100, 'Country must be less than 100 characters')
    .optional()
    .nullable(),

  latitude: z
    .number()
    .min(-90, 'Latitude must be between -90 and 90')
    .max(90, 'Latitude must be between -90 and 90')
    .optional()
    .nullable(),

  longitude: z
    .number()
    .min(-180, 'Longitude must be between -180 and 180')
    .max(180, 'Longitude must be between -180 and 180')
    .optional()
    .nullable(),
  
  categoryId: z
    .string()
    .uuid('Please select a valid category'),
  
  tags: z
    .string()
    .max(500, 'Tags must be less than 500 characters')
    .optional()
    .nullable(),
  
  expiresAt: z
    .date()
    .min(new Date(), 'Expiry date must be in the future')
    .optional()
    .nullable(),

  properties: z
    .record(z.string())
    .optional()
    .default({}),
});

export const adPropertySchema = z.object({
  categoryPropertyId: z.string().uuid('Invalid property ID'),
  value: z.string().min(1, 'Property value is required'),
});

export const adImageMetadataSchema = z.object({
  tempId: z.string().min(1, 'Image temp ID is required'),
  fileName: z.string().min(1, 'File name is required'),
  displayOrder: z.number().min(0, 'Display order must be positive'),
  isPrimary: z.boolean(),
  altText: z.string().optional().nullable(),
});

export type CreateAdFormData = z.infer<typeof createAdSchema>;

export type AdPropertyFormData = z.infer<typeof adPropertySchema>;
export type AdImageMetadataFormData = z.infer<typeof adImageMetadataSchema>;