using Nop.Core.Data;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Services.Catalog;
using Nop.Services.Logging;
using System.Linq;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public class CategoryMappingService
	{
		IRepository<CategoryMapping> repository;
		ICategoryService categoryService;
		ILogger logger;

		public CategoryMappingService(IRepository<CategoryMapping> repository, ICategoryService categoryService, ILogger logger)
		{
			this.repository = repository;
			this.categoryService = categoryService;
			this.logger = logger;
		}

		public Category GetCategory(string posId)
		{
			var mapping = repository.Table
				.Where(m => m.PosId == posId)
				.Where(m => !m.IsSubCategory)
				.FirstOrDefault();

			return mapping != null ?
				categoryService.GetCategoryById(mapping.CategoryId) : null;

		}

		public Category GetSubCategory(string posId)
		{
			var mapping = repository.Table
				.Where(m => m.PosId == posId)
				.Where(m => m.IsSubCategory)
				.FirstOrDefault();

			return mapping != null ? categoryService.GetCategoryById(mapping.CategoryId) : null;
		}

		public void InsertCategory(string posId, Category category)
		{
			repository.Insert(new CategoryMapping
			{
				CategoryId = category.Id,
				PosId = posId,
			});
		}

		public void InsertSubCategory(string posId, Category category)
		{
			repository.Insert(new CategoryMapping
			{
				CategoryId = category.Id,
				IsSubCategory = true,
				PosId = posId,
			});
		}
	}
}