'use client';

import { useEffect } from 'react';
import { useFormContext, useController } from 'react-hook-form';
import { FormField } from './form-field';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import type { CategoryProperty, PropertyType } from '@/types';

interface DynamicPropertiesProps {
  properties: CategoryProperty[];
  className?: string;
}

interface PropertyFieldProps {
  property: CategoryProperty;
}

function PropertyField({ property }: PropertyFieldProps) {
  const fieldName = `properties.${property.id}`;
  const { control } = useFormContext();
  
  const {
    field,
    fieldState: { error }
  } = useController({
    name: fieldName,
    control,
    rules: {
      required: property.isRequired ? `${property.displayName} is required` : false,
    },
    defaultValue: property.defaultValue || '',
  });

  console.log('PropertyField render:', property.displayName, 'Value:', field.value, 'Field name:', fieldName);

  const renderInput = () => {
    switch (property.propertyTypeName) {
      case 'Text':
        return (
          <Input
           {...field}
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
            maxLength={property.maxLength}
          />
        );

      case 'Number':
        return (
          <Input
            {...field}
            type="number"
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
            min={property.minValue}
            max={property.maxValue}
          />
        );

      case 'Email':
        return (
          <Input
            {...field}
            type="email"
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
          />
        );

      case 'Phone':
        return (
          <Input
            {...field}
            type="tel"
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
          />
        );

      case 'Url':
        return (
          <Input
            {...field}
            type="url"
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
          />
        );

      case 'Date':
        return (
          <Input
            {...field}
            type="date"
          />
        );

      case 'Boolean':
      case 'Checkbox':
        return (
          <div className="flex items-center space-x-2">
            <input
              {...field}
              type="checkbox"
              checked={!!field.value}
              onChange={(e) => field.onChange(e.target.checked)}
              className="rounded border-gray-300 text-blue-600 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
            />
            <span className="text-sm text-gray-700">{property.helpText || 'Yes'}</span>
          </div>
        );

      case 'Dropdown':
        return (
          <select
            {...field}
            className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
          >
            <option value="">Select {property.displayName.toLowerCase()}</option>
            {property.options.map((option, index) => (
              <option key={index} value={option}>
                {option}
              </option>
            ))}
          </select>
        );

      case 'Radio':
        return (
          <div className="space-y-2">
            {property.options.map((option, index) => (
              <div key={index} className="flex items-center space-x-2">
                <input
                  {...field}
                  type="radio"
                  value={option}
                  checked={field.value === option}
                  onChange={() => field.onChange(option)}
                  className="border-gray-300 text-blue-600 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                />
                <span className="text-sm text-gray-700">{option}</span>
              </div>
            ))}
          </div>
        );

      default:
        console.log('Unknown property type:', property.propertyTypeName, 'falling back to text');
        return (
          <Input
            {...field}
            placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
          />
        );
    }
  };

  return renderInput();
}

export function DynamicProperties({ properties, className = '' }: DynamicPropertiesProps) {
  if (!properties.length) {
    return null;
  };

  return (
    <div className={`space-y-6 ${className}`}>
      <div>
        <h3 className="text-lg font-medium text-gray-900 mb-4">
          Category Properties
        </h3>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {properties.map((property) => (
            <FormField
              key={property.id}
              label={property.displayName || property.name}
              required={property.isRequired}
              description={property.description || property.helpText}
            >
              <PropertyField property={property} />
            </FormField>
          ))}
        </div>
      </div>
    </div>
  );
}