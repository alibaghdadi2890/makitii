'use client';

import React, { useState, useEffect } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { FormField } from '@/components/forms/form-field';
import type { CategoryProperty, PropertyType } from '@/types/api';

export interface PropertyUpdateData {
  properties: CategoryProperty[];
  deletedProperties: CategoryProperty[];
}

interface CategoryPropertyManagementProps {
  properties: CategoryProperty[];
  onUpdate: (data: PropertyUpdateData) => Promise<void>;
  isLoading?: boolean;
}

const PROPERTY_TYPES: { value: PropertyType; label: string; description: string }[] = [
  { value: 'Text', label: 'Text', description: 'Single line text input' },
  { value: 'Number', label: 'Number', description: 'Numeric input with validation' },
  { value: 'Boolean', label: 'Boolean', description: 'True/false checkbox' },
  { value: 'Date', label: 'Date', description: 'Date picker' },
  { value: 'Dropdown', label: 'Dropdown', description: 'Single selection dropdown' },
  { value: 'MultiSelect', label: 'Multi-Select', description: 'Multiple selection dropdown' },
  { value: 'Currency', label: 'Currency', description: 'Money amount input' },
  { value: 'Email', label: 'Email', description: 'Email address with validation' },
  { value: 'Phone', label: 'Phone', description: 'Phone number input' },
  { value: 'Url', label: 'URL', description: 'Website URL input' },
  { value: 'Range', label: 'Range', description: 'Numeric range with min/max' },
  { value: 'Checkbox', label: 'Checkbox', description: 'Multiple checkboxes' },
  { value: 'Radio', label: 'Radio', description: 'Single selection radio buttons' },
  { value: 'File', label: 'File', description: 'File upload' }
];

interface PropertyFormData extends Omit<CategoryProperty, 'id' | 'categoryId' | 'createdAt' | 'updatedAt'> {
  id: string;
}

export function CategoryPropertyManagement({ properties, onUpdate, isLoading }: CategoryPropertyManagementProps) {
  const [localProperties, setLocalProperties] = useState<PropertyFormData[]>([]);
  const [deletedProperties, setDeletedProperties] = useState<CategoryProperty[]>([]);
  const [editingId, setEditingId] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    // Reset deleted properties when original properties change
    setDeletedProperties([]);
    
    const mappedProperties = properties.map(prop => {
      console.log('Raw property from backend:', prop);
      
      // Handle property type mapping from backend enum
      let mappedPropertyType: PropertyType = 'Text'; // default fallback
      
      // Try multiple approaches to map the property type
      if (typeof prop.propertyType === 'number') {
        // Backend is sending enum as number
        const enumToStringMap: Record<number, PropertyType> = {
          0: 'Text',
          1: 'Number',
          2: 'Boolean',
          3: 'Date',
          4: 'Dropdown',
          5: 'MultiSelect',
          6: 'Currency',
          7: 'Email',
          8: 'Phone',
          9: 'Url',
          10: 'Range',
          11: 'Checkbox',
          12: 'Radio',
          13: 'File'
        };
        mappedPropertyType = enumToStringMap[prop.propertyType as number] || 'Text';
      } else if (typeof prop.propertyType === 'string') {
        // Check if it's a valid PropertyType
        const validType = PROPERTY_TYPES.find(t => t.value === prop.propertyType || t.label === prop.propertyType);
        if (validType) {
          mappedPropertyType = validType.value;
        } else {
          // Try propertyTypeName as fallback
          const typeByName = PROPERTY_TYPES.find(t => t.label === prop.propertyTypeName);
          mappedPropertyType = typeByName?.value || 'Text';
        }
      } else {
        // Last resort: try propertyTypeName
        const typeByName = PROPERTY_TYPES.find(t => t.label === prop.propertyTypeName);
        mappedPropertyType = typeByName?.value || 'Text';
      }
      
      console.log('Property type mapping:', {
        original: prop.propertyType,
        propertyTypeName: prop.propertyTypeName,
        mapped: mappedPropertyType,
        isValidType: PROPERTY_TYPES.some(t => t.value === mappedPropertyType)
      });
      
      return {
        ...prop,
        id: prop.id,
        propertyType: mappedPropertyType
      };
    });
    
    console.log('Final mapped properties:', mappedProperties);
    setLocalProperties(mappedProperties);
  }, [properties]);

  const createEmptyProperty = (): PropertyFormData => ({
    id: 'new-' + Date.now(),
    categoryId: '',
    name: '',
    displayName: '',
    description: '',
    propertyType: 'Text' as PropertyType,
    propertyTypeName: 'Text',
    isRequired: false,
    isSearchable: false,
    isFilterable: false,
    displayOrder: localProperties.length,
    defaultValue: '',
    validationRules: '',
    options: [],
    minLength: undefined,
    maxLength: undefined,
    minValue: undefined,
    maxValue: undefined,
    placeholder: '',
    helpText: '',
    isActive: true,
    createdAt: new Date().toISOString(),
    updatedAt: undefined
  });

  const handleAddProperty = () => {
    const newProperty = createEmptyProperty();
    setLocalProperties([...localProperties, newProperty]);
    setEditingId(newProperty.id);
  };

  const handleEditProperty = (propertyId: string) => {
    console.log('Editing property:', propertyId);
    const property = localProperties.find(p => p.id === propertyId);
    console.log('Property to edit:', property);
    setEditingId(propertyId);
  };

  const handleDeleteProperty = (propertyId: string) => {
    if (confirm('Are you sure you want to delete this property? This action cannot be undone.')) {
      const propertyToDelete = localProperties.find(p => p.id === propertyId);
      
      if (propertyToDelete) {
        // If it's not a new property (has a real ID from backend), track it as deleted
        if (!propertyToDelete.id.startsWith('new-')) {
          const deletedProperty: CategoryProperty = {
            ...propertyToDelete,
            // Ensure all required CategoryProperty fields are present
            categoryId: propertyToDelete.categoryId || '',
            createdAt: propertyToDelete.createdAt || new Date().toISOString(),
            updatedAt: propertyToDelete.updatedAt,
            // Add change status for tracking
            changeStatus: 'Deleted' as const
          };
          setDeletedProperties(prev => [...prev, deletedProperty]);
        }
        
        // Remove from local properties
        const updatedProperties = localProperties.filter(p => p.id !== propertyId);
        setLocalProperties(updatedProperties);
        
        if (editingId === propertyId) {
          setEditingId(null);
        }
      }
    }
  };

  const handlePropertyChange = (propertyId: string, field: keyof PropertyFormData, value: any) => {
    console.log('handlePropertyChange called:', { propertyId, field, value });
    setLocalProperties(prev => {
      const newProperties = prev.map(prop => {
        if (prop.id === propertyId) {
          let updatedProp = { ...prop, [field]: value };
          
          // Update propertyTypeName when propertyType changes
          if (field === 'propertyType') {
            const typeInfo = PROPERTY_TYPES.find(t => t.value === value);
            updatedProp.propertyTypeName = typeInfo?.label || value;
            console.log('Property type updated:', { old: prop.propertyType, new: value, typeInfo });
          }
          
          console.log('Property updated:', { old: prop, new: updatedProp });
          return updatedProp;
        }
        return prop;
      });
      
      console.log('New properties array:', newProperties);
      return newProperties;
    });
  };

  const handleSaveProperty = (propertyId: string) => {
    const property = localProperties.find(p => p.id === propertyId);
    if (property && property.name.trim()) {
      setEditingId(null);
    }
  };

  const handleCancelEdit = (propertyId: string) => {
    if (propertyId.startsWith('new-')) {
      // Remove new property if canceled
      setLocalProperties(prev => prev.filter(p => p.id !== propertyId));
    }
    setEditingId(null);
  };

  const handleSaveAllChanges = async () => {
    setIsSubmitting(true);
    try {
      // Filter out properties with empty names
      const validProperties = localProperties.filter(p => p.name && p.name.trim() && p.displayName && p.displayName.trim());
      
      console.log('Saving properties:', validProperties);
      
      // Map to the format expected by the backend
      const mappedProperties: CategoryProperty[] = validProperties.map(prop => {
        const isNewProperty = typeof prop.id === 'string' && prop.id.startsWith('new-');
        
        console.log('Mapping property:', {
          id: prop.id,
          name: prop.name,
          isNew: isNewProperty
        });
        
        return {
          ...prop,
          // Keep the original ID structure for the frontend-backend mapping
          id: prop.id,
          categoryId: prop.categoryId || '',
          createdAt: prop.createdAt || new Date().toISOString(),
          updatedAt: prop.updatedAt,
          // Ensure options is always an array
          options: Array.isArray(prop.options) ? prop.options : []
        };
      });
      
      console.log('Mapped properties for update:', mappedProperties);
      
      await onUpdate({
        properties: mappedProperties,
        deletedProperties: deletedProperties
      });
      setEditingId(null);
    } catch (error) {
      console.error('Failed to save properties:', error);
    } finally {
      setIsSubmitting(false);
    }
  };

  const requiresOptions = (propertyType: PropertyType): boolean => {
    return ['Dropdown', 'MultiSelect', 'Radio', 'Checkbox'].includes(propertyType);
  };

  const requiresNumericValidation = (propertyType: PropertyType): boolean => {
    return ['Number', 'Currency', 'Range'].includes(propertyType);
  };

  const requiresLengthValidation = (propertyType: PropertyType): boolean => {
    return ['Text', 'Email', 'Phone', 'Url'].includes(propertyType);
  };

  const renderPropertyForm = (property: PropertyFormData) => {
    const isEditing = editingId === property.id;

    if (!isEditing) {
      return (
        <tr key={property.id} className="bg-white border-b border-gray-200">
          <td className="px-6 py-4">
            <div className="text-sm font-medium text-gray-900">{property.displayName || property.name}</div>
            {property.description && (
              <div className="text-sm text-gray-500">{property.description}</div>
            )}
          </td>
          <td className="px-6 py-4">
            <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
              {property.propertyTypeName}
            </span>
          </td>
          <td className="px-6 py-4">
            {property.isRequired ? (
              <span className="text-green-600 text-sm">Required</span>
            ) : (
              <span className="text-gray-500 text-sm">Optional</span>
            )}
          </td>
          <td className="px-6 py-4 text-sm text-gray-900">
            {property.displayOrder}
          </td>
          <td className="px-6 py-4">
            <div className="flex space-x-2">
              <Button
                size="sm"
                variant="outline"
                onClick={() => handleEditProperty(property.id)}
              >
                Edit
              </Button>
              <Button
                size="sm"
                variant="outline"
                onClick={() => handleDeleteProperty(property.id)}
                className="text-red-600 hover:text-red-700"
              >
                Delete
              </Button>
            </div>
          </td>
        </tr>
      );
    }

    return (
      <tr key={`${property.id}-editing-${property.propertyType}`} className="bg-gray-50">
        <td colSpan={5} className="px-6 py-4">
          <div className="space-y-4 border rounded-lg p-4 bg-white">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <FormField label="Property Name" required>
                <Input
                  value={property.name}
                  onChange={(e) => handlePropertyChange(property.id, 'name', e.target.value)}
                  placeholder="e.g., bedrooms"
                />
              </FormField>

              <FormField label="Display Name" required>
                <Input
                  value={property.displayName}
                  onChange={(e) => handlePropertyChange(property.id, 'displayName', e.target.value)}
                  placeholder="e.g., Number of Bedrooms"
                />
              </FormField>

              <FormField label="Property Type" required>
                <select
                  value={property.propertyType || 'Text'}
                  onChange={(e) => {
                    console.log('SELECT onChange - Property type changed from', property.propertyType, 'to:', e.target.value);
                    handlePropertyChange(property.id, 'propertyType', e.target.value as PropertyType);
                  }}
                  className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                >
                  {PROPERTY_TYPES.map(type => (
                    <option key={type.value} value={type.value}>
                      {type.label} - {type.description}
                    </option>
                  ))}
                </select>
                <div className="text-xs text-gray-500 mt-1">
                  Current: "{property.propertyType}" | Available options: {PROPERTY_TYPES.map(t => t.value).join(', ')}
                </div>
              </FormField>

              <FormField label="Display Order">
                <Input
                  type="number"
                  value={property.displayOrder}
                  onChange={(e) => handlePropertyChange(property.id, 'displayOrder', parseInt(e.target.value) || 0)}
                  placeholder="0"
                />
              </FormField>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <FormField label="Description">
                <Textarea
                  value={property.description || ''}
                  onChange={(e) => handlePropertyChange(property.id, 'description', e.target.value)}
                  placeholder="Optional description for this property"
                  rows={2}
                />
              </FormField>

              <div className="space-y-2">
                <div className="flex items-center space-x-4">
                  <label className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      checked={property.isRequired}
                      onChange={(e) => handlePropertyChange(property.id, 'isRequired', e.target.checked)}
                      className="w-4 h-4"
                    />
                    <span className="text-sm">Required</span>
                  </label>
                  <label className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      checked={property.isSearchable}
                      onChange={(e) => handlePropertyChange(property.id, 'isSearchable', e.target.checked)}
                      className="w-4 h-4"
                    />
                    <span className="text-sm">Searchable</span>
                  </label>
                  <label className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      checked={property.isFilterable}
                      onChange={(e) => handlePropertyChange(property.id, 'isFilterable', e.target.checked)}
                      className="w-4 h-4"
                    />
                    <span className="text-sm">Filterable</span>
                  </label>
                </div>
              </div>
            </div>

            {/* Options for dropdown/multi-select/radio/checkbox */}
            {requiresOptions(property.propertyType) && (
              <div className="space-y-2">
                <label className="block text-sm font-medium text-gray-700">
                  Options <span className="text-red-500">*</span>
                </label>
                <div className="text-sm text-gray-500">
                  Enter each option on a new line. Property Type: {property.propertyType}
                </div>
                <textarea
                  className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent resize-vertical"
                  value={Array.isArray(property.options) ? property.options.join('\n') : ''}
                  onChange={(e) => {
                    const newValue = e.target.value;
                    console.log('Textarea value changed to:', JSON.stringify(newValue));
                    
                    // Split by newlines but keep empty lines for better UX
                    const lines = newValue.split('\n');
                    console.log('Lines:', lines);
                    
                    // Update the options - let user manage empty lines
                    handlePropertyChange(property.id, 'options', lines);
                  }}
                  onKeyDown={(e) => {
                    console.log('Key pressed:', e.key);
                    // Let the event bubble up naturally - don't interfere
                  }}
                  placeholder={`Option 1
Option 2
Option 3`}
                  rows={6}
                  style={{ 
                    minHeight: '120px'
                  }}
                />
                <div className="text-xs text-gray-500 bg-gray-100 p-2 rounded">
                  <strong>Debug Info:</strong><br/>
                  Property Type: "{property.propertyType}" (type: {typeof property.propertyType})<br/>
                  Requires Options: {requiresOptions(property.propertyType).toString()}<br/>
                  Options: {JSON.stringify(property.options)} (is array: {Array.isArray(property.options)})<br/>
                  Valid types that require options: Dropdown, MultiSelect, Radio, Checkbox<br/>
                  Current match: {['Dropdown', 'MultiSelect', 'Radio', 'Checkbox'].includes(property.propertyType) ? 'YES' : 'NO'}
                </div>
              </div>
            )}

            {/* Validation fields for text/email/phone/url */}
            {requiresLengthValidation(property.propertyType) && (
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <FormField label="Min Length">
                  <Input
                    type="number"
                    value={property.minLength || ''}
                    onChange={(e) => handlePropertyChange(property.id, 'minLength', e.target.value ? parseInt(e.target.value) : undefined)}
                    placeholder="0"
                  />
                </FormField>
                <FormField label="Max Length">
                  <Input
                    type="number"
                    value={property.maxLength || ''}
                    onChange={(e) => handlePropertyChange(property.id, 'maxLength', e.target.value ? parseInt(e.target.value) : undefined)}
                    placeholder="100"
                  />
                </FormField>
                <FormField label="Placeholder">
                  <Input
                    value={property.placeholder || ''}
                    onChange={(e) => handlePropertyChange(property.id, 'placeholder', e.target.value)}
                    placeholder="Placeholder text"
                  />
                </FormField>
              </div>
            )}

            {/* Validation fields for number/currency/range */}
            {requiresNumericValidation(property.propertyType) && (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <FormField label="Min Value">
                  <Input
                    type="number"
                    step="0.01"
                    value={property.minValue || ''}
                    onChange={(e) => handlePropertyChange(property.id, 'minValue', e.target.value ? parseFloat(e.target.value) : undefined)}
                    placeholder="0"
                  />
                </FormField>
                <FormField label="Max Value">
                  <Input
                    type="number"
                    step="0.01"
                    value={property.maxValue || ''}
                    onChange={(e) => handlePropertyChange(property.id, 'maxValue', e.target.value ? parseFloat(e.target.value) : undefined)}
                    placeholder="1000"
                  />
                </FormField>
              </div>
            )}

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <FormField label="Default Value">
                <Input
                  value={property.defaultValue || ''}
                  onChange={(e) => handlePropertyChange(property.id, 'defaultValue', e.target.value)}
                  placeholder="Default value"
                />
              </FormField>
              <FormField label="Help Text">
                <Input
                  value={property.helpText || ''}
                  onChange={(e) => handlePropertyChange(property.id, 'helpText', e.target.value)}
                  placeholder="Help text for users"
                />
              </FormField>
            </div>

            <div className="flex justify-end space-x-2">
              <Button
                variant="outline"
                onClick={() => handleCancelEdit(property.id)}
              >
                Cancel
              </Button>
              <Button
                onClick={() => handleSaveProperty(property.id)}
                disabled={!property.name.trim() || !property.displayName.trim()}
              >
                Save Property
              </Button>
            </div>
          </div>
        </td>
      </tr>
    );
  };

  // Check if there are changes that need to be saved
  const hasChanges = (() => {
    const hasNewProperties = localProperties.some(p => typeof p.id === 'string' && p.id.startsWith('new-'));
    const lengthChanged = localProperties.length !== properties.length;
    const hasDeletedProperties = deletedProperties.length > 0;
    
    console.log('Change detection:', {
      hasNewProperties,
      lengthChanged,
      hasDeletedProperties,
      localCount: localProperties.length,
      originalCount: properties.length,
      deletedCount: deletedProperties.length,
      newPropertyIds: localProperties.filter(p => typeof p.id === 'string' && p.id.startsWith('new-')).map(p => p.id),
      deletedPropertyIds: deletedProperties.map(p => p.id)
    });
    
    return hasNewProperties || lengthChanged || hasDeletedProperties;
  })();

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h3 className="text-lg font-semibold text-gray-900">Category Properties</h3>
        <div className="flex space-x-2">
          <Button
            onClick={handleAddProperty}
            disabled={isLoading || isSubmitting}
          >
            Add Property
          </Button>
          {hasChanges && (
            <Button
              onClick={handleSaveAllChanges}
              disabled={isLoading || isSubmitting}
              className="bg-green-600 hover:bg-green-700"
            >
              {isSubmitting ? 'Saving...' : 'Save All Changes'}
            </Button>
          )}
          <div className="text-xs text-gray-500">
            Changes: {hasChanges.toString()} (New: {localProperties.filter(p => p.id.startsWith('new-')).length}, Deleted: {deletedProperties.length})
          </div>
        </div>
      </div>

      <div className="overflow-x-auto">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Name
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Type
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Required
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Order
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
              </th>
            </tr>
          </thead>
          <tbody>
            {localProperties.map(renderPropertyForm)}
            {localProperties.length === 0 && (
              <tr>
                <td colSpan={5} className="px-6 py-8 text-center text-gray-500">
                  No properties defined. Click "Add Property" to create the first one.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}