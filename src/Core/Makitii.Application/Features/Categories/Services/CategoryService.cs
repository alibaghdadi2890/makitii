using FluentValidation;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Common.Services;
using Makitii.Application.Features.Categories.DTOs;
using Makitii.Application.Features.Categories.Mapping;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Makitii.Domain.Events;

namespace Makitii.Application.Features.Categories.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICategoryPropertyRepository _categoryPropertyRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IValidationService _validationService;
        private readonly IValidator<CreateCategoryRequest> _createCategoryValidator;
        private readonly IValidator<UpdateCategoryRequest> _updateCategoryValidator;

        public CategoryService(
            ICategoryRepository categoryRepository,
            ICategoryPropertyRepository categoryPropertyRepository,
            ICurrentUserService currentUserService,
            IValidationService validationService,
            IValidator<CreateCategoryRequest> createCategoryValidator,
            IValidator<UpdateCategoryRequest> updateCategoryValidator)
        {
            _categoryRepository = categoryRepository;
            _categoryPropertyRepository = categoryPropertyRepository;
            _currentUserService = currentUserService;
            _validationService = validationService;
            _createCategoryValidator = createCategoryValidator;
            _updateCategoryValidator = updateCategoryValidator;
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync(bool includeInactive = false)
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync(includeInactive);
                return Result.Success(categories.ToDto());
            }
            catch (Exception ex)
            {
                return Result.Failure<IEnumerable<CategoryDto>>(ex.Message);
            }
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetRootCategoriesAsync(bool includeInactive = false)
        {
            try
            {
                var categories = await _categoryRepository.GetRootCategoriesAsync(includeInactive);
                var categoryDtos = new List<CategoryDto>();

                foreach (var category in categories)
                {
                    var dto = category.ToDto();
                    var subCategoriesResult = await GetSubCategoriesAsync(category.Id, includeInactive);
                    if (subCategoriesResult.IsFailure)
                        return Result.Failure<IEnumerable<CategoryDto>>(subCategoriesResult.Error!);
                    
                    dto.SubCategories = subCategoriesResult.Value.ToList();
                    categoryDtos.Add(dto);
                }

                return Result.Success(categoryDtos.AsEnumerable());
            }
            catch (Exception ex)
            {
                return Result.Failure<IEnumerable<CategoryDto>>(ex.Message);
            }
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetSubCategoriesAsync(Guid parentCategoryId, bool includeInactive = false)
        {
            try
            {
                var categories = await _categoryRepository.GetSubCategoriesAsync(parentCategoryId, includeInactive);
                return Result.Success(categories.ToDto());
            }
            catch (Exception ex)
            {
                return Result.Failure<IEnumerable<CategoryDto>>(ex.Message);
            }
        }

        public async Task<Result<CategoryDto>> GetCategoryByIdAsync(Guid id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null) 
                    return NotFoundResult<CategoryDto>.For("Category", id);

                var dto = category.ToDto();
                dto.Properties = (await GetCategoryPropertiesAsync(id)).ToList();
                return Result.Success(dto);
            }
            catch (Exception ex)
            {
                return Result.Failure<CategoryDto>(ex.Message);
            }
        }

        public async Task<Result<CategoryDto>> GetCategoryBySlugAsync(string slug)
        {
            try
            {
                var category = await _categoryRepository.GetBySlugAsync(slug);
                if (category == null) 
                    return NotFoundResult<CategoryDto>.For("Category", slug);

                var dto = category.ToDto();
                dto.Properties = (await GetCategoryPropertiesAsync(category.Id)).ToList();
                return Result.Success(dto);
            }
            catch (Exception ex)
            {
                return Result.Failure<CategoryDto>(ex.Message);
            }
        }

        public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request)
        {
            try
            {
                // Validate the request
                var validationResult = await _validationService.ValidateAsync(
                    request, 
                    _createCategoryValidator, 
                    () => Result.Success<CategoryDto>(null!));
                
                if (validationResult.IsFailure)
                    return (ValidationResult<CategoryDto>)validationResult;

                // Check for slug uniqueness
                if (await _categoryRepository.SlugExistsAsync(request.Slug))
                {
                    return ConflictResult<CategoryDto>.AlreadyExists("Category", request.Slug);
                }

                var category = request.ToEntity(_currentUserService.UserName ?? "system");

                // Add domain event
                category.AddDomainEvent(new CategoryCreatedEvent(category));

                var createdCategory = await _categoryRepository.CreateAsync(category);
                return Result.Success(createdCategory.ToDto());
            }
            catch (Exception ex)
            {
                return Result.Failure<CategoryDto>(ex.Message);
            }
        }

        public async Task<Result<CategoryDto>> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request)
        {
            try
            {
                // Validate the request
                var validationResult = await _validationService.ValidateAsync(
                    request, 
                    _updateCategoryValidator, 
                    () => Result.Success<CategoryDto>(null!));
                
                if (validationResult.IsFailure)
                    return (ValidationResult<CategoryDto>)validationResult;

                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFoundResult<CategoryDto>.For("Category", id);
                }

                if (await _categoryRepository.SlugExistsAsync(request.Slug, id))
                {
                    return ConflictResult<CategoryDto>.AlreadyExists("Category", request.Slug);
                }

                var userName = _currentUserService.UserName ?? "system";
                
                // Update category fields using ExecuteUpdate (no tracking needed)
                await _categoryRepository.ExecuteUpdateAsync(id, request, userName);
                
                // Update category properties using the new repository method
                await _categoryRepository.UpdatePropertiesAsync(id, request.Properties, userName);

                // For domain events, we need to load the category (but don't need tracking for the event)
                var updatedCategory = await _categoryRepository.GetByIdAsync(id);
                if (updatedCategory != null)
                {
                    updatedCategory.AddDomainEvent(new CategoryUpdatedEvent(updatedCategory));
                }

                var dto = updatedCategory?.ToDto();
                return Result.Success(dto!);
            }
            catch (Exception ex)
            {
                return Result.Failure<CategoryDto>(ex.Message);
            }
        }

        public async Task<Result> DeleteCategoryAsync(Guid id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFoundResult.For("Category", id);
                }

                // Add domain event
                category.AddDomainEvent(new CategoryDeletedEvent(category.Id, category.Name));

                await _categoryRepository.DeleteAsync(id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        private async Task<IEnumerable<CategoryPropertyDto>> GetCategoryPropertiesAsync(Guid categoryId)
        {
            var properties = await _categoryPropertyRepository.GetByCategoryIdAsync(categoryId);
            return properties.ToDto();
        }

    }
}