using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;

namespace Nop.Core.Domain.Catalog
{
    public partial class FeatureTechnology : BaseEntity
    {
		public virtual int ProductId { get; set; }
		public virtual string Description { get; set; }
		public virtual int PictureId { get; set; }
		public virtual string FeatureTech { get; set; }
		public virtual int DisplayOrder { get; set; }
		public virtual string ImportImageName { get; set; }
		public virtual Product Product { get; set; }
    }
}
