using Nop.Core;
using Nop.Data;
using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace Nop.Plugin.Misc.PosInterface.Data
{
	public class PosInterfaceObjectContext : DbContext, IDbContext
	{
		public PosInterfaceObjectContext(string nameOrConnectionString) : base(nameOrConnectionString)
		{ }

		public new IDbSet<TEntity> Set<TEntity>() where TEntity : BaseEntity
		{
			return base.Set<TEntity>();
		}

		protected override void OnModelCreating(DbModelBuilder modelBuilder)
		{
			modelBuilder.Configurations.Add(new TrackedChangeMap());
			modelBuilder.Configurations.Add(new PosMappingMap());
			modelBuilder.Configurations.Add(new PosSizeRangeMap());

			base.OnModelCreating(modelBuilder);
		}

		public void Install()
		{
			try
			{
				var dbScript = CreateDatabaseScript();
				Database.ExecuteSqlCommand(dbScript);
				SaveChanges();
			}
			catch
			{ }
		}

		public void Uninstall()
		{
			//This interface should not be uninstalled
			//this.DropPluginTable("PosTrackedChanges");
			//this.DropPluginTable("PosMappings");
			//this.DropPluginTable("PosSizeRange");
		}

		public string CreateDatabaseScript()
		{
			return ((IObjectContextAdapter)this).ObjectContext.CreateDatabaseScript();
		}

		public System.Collections.Generic.IList<TEntity> ExecuteStoredProcedureList<TEntity>(string commandText, params object[] parameters) where TEntity : BaseEntity, new()
		{
			throw new System.NotImplementedException();
		}

		public System.Collections.Generic.IEnumerable<TElement> SqlQuery<TElement>(string sql, params object[] parameters)
		{
			throw new System.NotImplementedException();
		}

		public int ExecuteSqlCommand(string sql, bool doNotEnsureTransaction = false, int? timeout = null, params object[] parameters)
		{
			throw new System.NotImplementedException();
		}

		public void Detach(object entity)
		{
			if (entity == null)
				throw new ArgumentNullException("entity");

			((IObjectContextAdapter)this).ObjectContext.Detach(entity);
		}

		#region Properties

		/// <summary>
		/// Gets or sets a value indicating whether proxy creation setting is enabled (used in EF)
		/// </summary>
		public virtual bool ProxyCreationEnabled
		{
			get { return this.Configuration.ProxyCreationEnabled; }
			set { this.Configuration.ProxyCreationEnabled = value; }
		}

		/// <summary>
		/// Gets or sets a value indicating whether auto detect changes setting is enabled (used in EF)
		/// </summary>
		public virtual bool AutoDetectChangesEnabled
		{
			get { return this.Configuration.AutoDetectChangesEnabled; }
			set { this.Configuration.AutoDetectChangesEnabled = value; }
		}

		#endregion
	}
}