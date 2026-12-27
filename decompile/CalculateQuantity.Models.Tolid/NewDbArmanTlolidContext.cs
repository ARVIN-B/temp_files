using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalculateQuantity.Models.Tolid;

public class NewDbArmanTlolidContext : DbContext
{
	public virtual DbSet<Atpitem> Atpitems { get; set; }

	public virtual DbSet<AtpitemItem> AtpitemItems { get; set; }

	public virtual DbSet<MaterialIrcGtin> MaterialIrcGtins { get; set; }

	public virtual DbSet<Role> Roles { get; set; }

	public virtual DbSet<StopType> StopTypes { get; set; }

	public virtual DbSet<TblAtp> TblAtps { get; set; }

	public virtual DbSet<TblBarcode> TblBarcodes { get; set; }

	public virtual DbSet<TblFormula> TblFormulas { get; set; }

	public virtual DbSet<TblFormulaLine> TblFormulaLines { get; set; }

	public virtual DbSet<TblFormulaMaterial> TblFormulaMaterials { get; set; }

	public virtual DbSet<TblInvoiceBarcode> TblInvoiceBarcodes { get; set; }

	public virtual DbSet<TblLine> TblLines { get; set; }

	public virtual DbSet<TblLineMachin> TblLineMachins { get; set; }

	public virtual DbSet<TblLineRole> TblLineRoles { get; set; }

	public virtual DbSet<TblMachin> TblMachins { get; set; }

	public virtual DbSet<TblOrderBarcode> TblOrderBarcodes { get; set; }

	public virtual DbSet<TblOrderExMaterial> TblOrderExMaterials { get; set; }

	public virtual DbSet<TblOrderMaterial> TblOrderMaterials { get; set; }

	public virtual DbSet<TblOrderPersonel> TblOrderPersonels { get; set; }

	public virtual DbSet<TblOrderWaste> TblOrderWastes { get; set; }

	public virtual DbSet<TblProductionOrder> TblProductionOrders { get; set; }

	public virtual DbSet<TblShftStop> TblShftStops { get; set; }

	public virtual DbSet<TblShiptProgram> TblShiptPrograms { get; set; }

	public NewDbArmanTlolidContext()
	{
	}

	public NewDbArmanTlolidContext(DbContextOptions<NewDbArmanTlolidContext> options)
		: base((DbContextOptions)(object)options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		SqlServerDbContextOptionsExtensions.UseSqlServer(optionsBuilder, "Server=192.168.20.201;Database=NewDbArmanTlolid;Trusted_Connection=False;User ID=dev;Password=Arman2012;TrustServerCertificate=True", (Action<SqlServerDbContextOptionsBuilder>)null);
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Atpitem>((Action<EntityTypeBuilder<Atpitem>>)delegate(EntityTypeBuilder<Atpitem> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<Atpitem, object>>)((Atpitem e) => e.AtpitemId)), "PK_ATPItem_1");
			RelationalEntityTypeBuilderExtensions.ToTable<Atpitem>(entity, "ATPItem");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<Atpitem, Guid>>)((Atpitem e) => e.AtpitemId)).ValueGeneratedNever(), "ATPItemId");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<Atpitem, Guid>>)((Atpitem e) => e.Atpid)), "ATPId");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<Atpitem, DateTime>>)((Atpitem e) => e.CreatedOn)), "datetime");
			entity.Property<string>((Expression<Func<Atpitem, string>>)((Atpitem e) => e.ProductCode)).HasMaxLength(50);
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblAtp, Atpitem>(entity.HasOne<TblAtp>((Expression<Func<Atpitem, TblAtp>>)((Atpitem d) => d.Atp)).WithMany((Expression<Func<TblAtp, IEnumerable<Atpitem>>>)((TblAtp p) => p.Atpitems)).HasForeignKey((Expression<Func<Atpitem, object>>)((Atpitem d) => d.Atpid))
				.OnDelete((DeleteBehavior)0), "FK_ATPItem_TblATP");
		});
		modelBuilder.Entity<AtpitemItem>((Action<EntityTypeBuilder<AtpitemItem>>)delegate(EntityTypeBuilder<AtpitemItem> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<AtpitemItem>(entity, "ATPItemItem");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<AtpitemItem, Guid>>)((AtpitemItem e) => e.AtpitemItemId)).ValueGeneratedNever(), "ATPItemItemId");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<AtpitemItem, Guid>>)((AtpitemItem e) => e.Atpid)), "ATPId");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<AtpitemItem, Guid>>)((AtpitemItem e) => e.AtpitemId)), "ATPItemId");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<AtpitemItem, DateTime>>)((AtpitemItem e) => e.CreatedOn)), "datetime");
		});
		modelBuilder.Entity<MaterialIrcGtin>((Action<EntityTypeBuilder<MaterialIrcGtin>>)delegate(EntityTypeBuilder<MaterialIrcGtin> entity)
		{
			entity.HasKey((Expression<Func<MaterialIrcGtin, object>>)((MaterialIrcGtin e) => e.Code));
			RelationalEntityTypeBuilderExtensions.ToTable<MaterialIrcGtin>(entity, "MaterialIrcGtin");
			entity.Property<string>((Expression<Func<MaterialIrcGtin, string>>)((MaterialIrcGtin e) => e.Code)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<MaterialIrcGtin, string>>)((MaterialIrcGtin e) => e.Gtin)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<MaterialIrcGtin, string>>)((MaterialIrcGtin e) => e.Irc)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<MaterialIrcGtin, string>>)((MaterialIrcGtin e) => e.Uid)).HasMaxLength(50), "UID");
		});
		modelBuilder.Entity<Role>((Action<EntityTypeBuilder<Role>>)delegate(EntityTypeBuilder<Role> entity)
		{
			entity.Property<string>((Expression<Func<Role, string>>)((Role e) => e.Name)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Role, string>>)((Role e) => e.Role1)).HasMaxLength(50), "Role");
		});
		modelBuilder.Entity<StopType>((Action<EntityTypeBuilder<StopType>>)delegate(EntityTypeBuilder<StopType> entity)
		{
			entity.Property<int>((Expression<Func<StopType, int>>)((StopType e) => e.Id)).ValueGeneratedNever();
			entity.Property<string>((Expression<Func<StopType, string>>)((StopType e) => e.Name)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblAtp>((Action<EntityTypeBuilder<TblAtp>>)delegate(EntityTypeBuilder<TblAtp> entity)
		{
			entity.HasKey((Expression<Func<TblAtp, object>>)((TblAtp e) => e.Atpid));
			RelationalEntityTypeBuilderExtensions.ToTable<TblAtp>(entity, "TblATP");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid>(entity.Property<Guid>((Expression<Func<TblAtp, Guid>>)((TblAtp e) => e.Atpid)).ValueGeneratedNever(), "ATPId");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblAtp, DateTime>>)((TblAtp e) => e.CreatedOn)), "datetime");
			entity.Property<string>((Expression<Func<TblAtp, string>>)((TblAtp e) => e.Daheh)).HasMaxLength(2).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblAtp, DateTime>>)((TblAtp e) => e.EndDate)), "date");
			entity.Property<string>((Expression<Func<TblAtp, string>>)((TblAtp e) => e.Month)).HasMaxLength(50).IsUnicode(false);
			entity.Property<string>((Expression<Func<TblAtp, string>>)((TblAtp e) => e.MpsNumber)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblAtp, string>>)((TblAtp e) => e.Number)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblAtp, DateTime>>)((TblAtp e) => e.StartDate)), "date");
		});
		modelBuilder.Entity<TblBarcode>((Action<EntityTypeBuilder<TblBarcode>>)delegate(EntityTypeBuilder<TblBarcode> entity)
		{
			entity.HasKey((Expression<Func<TblBarcode, object>>)((TblBarcode e) => e.Barcode));
			RelationalEntityTypeBuilderExtensions.ToTable<TblBarcode>(entity, "TblBarcode");
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.Barcode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.BuyRecepiet)).HasMaxLength(50);
			entity.Property<long>((Expression<Func<TblBarcode, long>>)((TblBarcode e) => e.Counter)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(entity.Property<DateTime?>((Expression<Func<TblBarcode, DateTime?>>)((TblBarcode e) => e.CreateOn)), "datetime");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblBarcode, DateTime>>)((TblBarcode e) => e.CreationDate)), "date");
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.LotNumber)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.MateralId)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.MatrialName)).HasMaxLength(255);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblBarcode, decimal>>)((TblBarcode e) => e.Quantity)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.ResidMovaghat)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.ShiftName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.StoreReceipt)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblBarcode, string>>)((TblBarcode e) => e.Uid)).HasMaxLength(50), "UID");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblBarcode>(entity.HasOne<TblProductionOrder>((Expression<Func<TblBarcode, TblProductionOrder>>)((TblBarcode d) => d.LotNumberNavigation)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblBarcode>>>)((TblProductionOrder p) => p.TblBarcodes)).HasForeignKey((Expression<Func<TblBarcode, object>>)((TblBarcode d) => d.LotNumber))
				.OnDelete((DeleteBehavior)0), "FK_TblBarcode_TblProductionOrder");
		});
		modelBuilder.Entity<TblFormula>((Action<EntityTypeBuilder<TblFormula>>)delegate(EntityTypeBuilder<TblFormula> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblFormula>(entity, "TblFormula");
			entity.Property<string>((Expression<Func<TblFormula, string>>)((TblFormula e) => e.ProductId)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblFormulaLine>((Action<EntityTypeBuilder<TblFormulaLine>>)delegate(EntityTypeBuilder<TblFormulaLine> entity)
		{
			entity.HasKey((Expression<Func<TblFormulaLine, object>>)((TblFormulaLine e) => new { e.FormulaId, e.LineId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblFormulaLine>(entity, "TblFormulaLine");
			entity.Property<string>((Expression<Func<TblFormulaLine, string>>)((TblFormulaLine e) => e.Discription)).HasMaxLength(50);
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblFormula, TblFormulaLine>(entity.HasOne<TblFormula>((Expression<Func<TblFormulaLine, TblFormula>>)((TblFormulaLine d) => d.Formula)).WithMany((Expression<Func<TblFormula, IEnumerable<TblFormulaLine>>>)((TblFormula p) => p.TblFormulaLines)).HasForeignKey((Expression<Func<TblFormulaLine, object>>)((TblFormulaLine d) => d.FormulaId))
				.OnDelete((DeleteBehavior)0), "FK_TblFormulaLine_TblFormula");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblLine, TblFormulaLine>(entity.HasOne<TblLine>((Expression<Func<TblFormulaLine, TblLine>>)((TblFormulaLine d) => d.Line)).WithMany((Expression<Func<TblLine, IEnumerable<TblFormulaLine>>>)((TblLine p) => p.TblFormulaLines)).HasForeignKey((Expression<Func<TblFormulaLine, object>>)((TblFormulaLine d) => d.LineId))
				.OnDelete((DeleteBehavior)0), "FK_TblFormulaLine_TblLine");
		});
		modelBuilder.Entity<TblFormulaMaterial>((Action<EntityTypeBuilder<TblFormulaMaterial>>)delegate(EntityTypeBuilder<TblFormulaMaterial> entity)
		{
			entity.HasKey((Expression<Func<TblFormulaMaterial, object>>)((TblFormulaMaterial e) => new { e.FormulaId, e.MaterialId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblFormulaMaterial>(entity, "TblFormula_Material");
			entity.Property<string>((Expression<Func<TblFormulaMaterial, string>>)((TblFormulaMaterial e) => e.MaterialId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblFormulaMaterial, decimal>>)((TblFormulaMaterial e) => e.Qty)), "decimal(18, 7)"), "QTY");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblFormula, TblFormulaMaterial>(entity.HasOne<TblFormula>((Expression<Func<TblFormulaMaterial, TblFormula>>)((TblFormulaMaterial d) => d.Formula)).WithMany((Expression<Func<TblFormula, IEnumerable<TblFormulaMaterial>>>)((TblFormula p) => p.TblFormulaMaterials)).HasForeignKey((Expression<Func<TblFormulaMaterial, object>>)((TblFormulaMaterial d) => d.FormulaId))
				.OnDelete((DeleteBehavior)0), "FK_TblFormula_Material_TblFormula");
		});
		modelBuilder.Entity<TblInvoiceBarcode>((Action<EntityTypeBuilder<TblInvoiceBarcode>>)delegate(EntityTypeBuilder<TblInvoiceBarcode> entity)
		{
			entity.HasKey((Expression<Func<TblInvoiceBarcode, object>>)((TblInvoiceBarcode e) => new { e.InvoiceItemId, e.Barcode }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblInvoiceBarcode>(entity, "TblInvoiceBarcode");
			entity.Property<string>((Expression<Func<TblInvoiceBarcode, string>>)((TblInvoiceBarcode e) => e.Barcode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblInvoiceBarcode, decimal>>)((TblInvoiceBarcode e) => e.Qty)), "decimal(18, 2)");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblBarcode, TblInvoiceBarcode>(entity.HasOne<TblBarcode>((Expression<Func<TblInvoiceBarcode, TblBarcode>>)((TblInvoiceBarcode d) => d.BarcodeNavigation)).WithMany((Expression<Func<TblBarcode, IEnumerable<TblInvoiceBarcode>>>)((TblBarcode p) => p.TblInvoiceBarcodes)).HasForeignKey((Expression<Func<TblInvoiceBarcode, object>>)((TblInvoiceBarcode d) => d.Barcode))
				.OnDelete((DeleteBehavior)0), "FK_TblInvoiceBarcode_TblBarcode");
		});
		modelBuilder.Entity<TblLine>((Action<EntityTypeBuilder<TblLine>>)delegate(EntityTypeBuilder<TblLine> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblLine>(entity, "TblLine");
		});
		modelBuilder.Entity<TblLineMachin>((Action<EntityTypeBuilder<TblLineMachin>>)delegate(EntityTypeBuilder<TblLineMachin> entity)
		{
			entity.HasKey((Expression<Func<TblLineMachin, object>>)((TblLineMachin e) => new { e.LineId, e.MachineId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblLineMachin>(entity, "TblLineMachin");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblLine, TblLineMachin>(entity.HasOne<TblLine>((Expression<Func<TblLineMachin, TblLine>>)((TblLineMachin d) => d.Line)).WithMany((Expression<Func<TblLine, IEnumerable<TblLineMachin>>>)((TblLine p) => p.TblLineMachins)).HasForeignKey((Expression<Func<TblLineMachin, object>>)((TblLineMachin d) => d.LineId))
				.OnDelete((DeleteBehavior)0), "FK_TblLineMachin_TblLine");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblMachin, TblLineMachin>(entity.HasOne<TblMachin>((Expression<Func<TblLineMachin, TblMachin>>)((TblLineMachin d) => d.Machine)).WithMany((Expression<Func<TblMachin, IEnumerable<TblLineMachin>>>)((TblMachin p) => p.TblLineMachins)).HasForeignKey((Expression<Func<TblLineMachin, object>>)((TblLineMachin d) => d.MachineId))
				.OnDelete((DeleteBehavior)0), "FK_TblLineMachin_TblMachin");
		});
		modelBuilder.Entity<TblLineRole>((Action<EntityTypeBuilder<TblLineRole>>)delegate(EntityTypeBuilder<TblLineRole> entity)
		{
			entity.HasKey((Expression<Func<TblLineRole, object>>)((TblLineRole e) => new { e.LineId, e.RoleId }));
			entity.Property<string>((Expression<Func<TblLineRole, string>>)((TblLineRole e) => e.Descrioption)).HasMaxLength(50);
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblLine, TblLineRole>(entity.HasOne<TblLine>((Expression<Func<TblLineRole, TblLine>>)((TblLineRole d) => d.Line)).WithMany((Expression<Func<TblLine, IEnumerable<TblLineRole>>>)((TblLine p) => p.TblLineRoles)).HasForeignKey((Expression<Func<TblLineRole, object>>)((TblLineRole d) => d.LineId))
				.OnDelete((DeleteBehavior)0), "FK_TblLineRoles_TblLine");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<Role, TblLineRole>(entity.HasOne<Role>((Expression<Func<TblLineRole, Role>>)((TblLineRole d) => d.Role)).WithMany((Expression<Func<Role, IEnumerable<TblLineRole>>>)((Role p) => p.TblLineRoles)).HasForeignKey((Expression<Func<TblLineRole, object>>)((TblLineRole d) => d.RoleId))
				.OnDelete((DeleteBehavior)0), "FK_TblLineRoles_Roles");
		});
		modelBuilder.Entity<TblMachin>((Action<EntityTypeBuilder<TblMachin>>)delegate(EntityTypeBuilder<TblMachin> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblMachin>(entity, "TblMachin");
		});
		modelBuilder.Entity<TblOrderBarcode>((Action<EntityTypeBuilder<TblOrderBarcode>>)delegate(EntityTypeBuilder<TblOrderBarcode> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<TblOrderBarcode, object>>)((TblOrderBarcode e) => new { e.PorderId, e.Barcode })), "PK_TblOrderBarcode_1");
			RelationalEntityTypeBuilderExtensions.ToTable<TblOrderBarcode>(entity, "TblOrderBarcode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblOrderBarcode, string>>)((TblOrderBarcode e) => e.PorderId)).HasMaxLength(50), "POrderId");
			entity.Property<string>((Expression<Func<TblOrderBarcode, string>>)((TblOrderBarcode e) => e.Barcode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblOrderBarcode, DateTime>>)((TblOrderBarcode e) => e.Date)), "date");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblOrderBarcode, decimal>>)((TblOrderBarcode e) => e.MaterialQty)), "decimal(18, 0)");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblBarcode, TblOrderBarcode>(entity.HasOne<TblBarcode>((Expression<Func<TblOrderBarcode, TblBarcode>>)((TblOrderBarcode d) => d.BarcodeNavigation)).WithMany((Expression<Func<TblBarcode, IEnumerable<TblOrderBarcode>>>)((TblBarcode p) => p.TblOrderBarcodes)).HasForeignKey((Expression<Func<TblOrderBarcode, object>>)((TblOrderBarcode d) => d.Barcode))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderBarcode_TbBarcode");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblOrderBarcode>(entity.HasOne<TblProductionOrder>((Expression<Func<TblOrderBarcode, TblProductionOrder>>)((TblOrderBarcode d) => d.Porder)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblOrderBarcode>>>)((TblProductionOrder p) => p.TblOrderBarcodes)).HasForeignKey((Expression<Func<TblOrderBarcode, object>>)((TblOrderBarcode d) => d.PorderId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderBarcode_TblProductionOrder");
		});
		modelBuilder.Entity<TblOrderExMaterial>((Action<EntityTypeBuilder<TblOrderExMaterial>>)delegate(EntityTypeBuilder<TblOrderExMaterial> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<TblOrderExMaterial, object>>)((TblOrderExMaterial e) => new { e.OrderId, e.MaterialId, e.MaterialStore })), "PK_TblOrderExMaterial_1");
			RelationalEntityTypeBuilderExtensions.ToTable<TblOrderExMaterial>(entity, "TblOrderExMaterial");
			entity.Property<string>((Expression<Func<TblOrderExMaterial, string>>)((TblOrderExMaterial e) => e.OrderId)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderExMaterial, string>>)((TblOrderExMaterial e) => e.MaterialId)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderExMaterial, string>>)((TblOrderExMaterial e) => e.Barcode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderExMaterial, string>>)((TblOrderExMaterial e) => e.DocNo)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblOrderExMaterial, decimal?>>)((TblOrderExMaterial e) => e.MatrialQty)), "decimal(18, 0)"), "MatrialQTY");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblBarcode, TblOrderExMaterial>(entity.HasOne<TblBarcode>((Expression<Func<TblOrderExMaterial, TblBarcode>>)((TblOrderExMaterial d) => d.BarcodeNavigation)).WithMany((Expression<Func<TblBarcode, IEnumerable<TblOrderExMaterial>>>)((TblBarcode p) => p.TblOrderExMaterials)).HasForeignKey((Expression<Func<TblOrderExMaterial, object>>)((TblOrderExMaterial d) => d.Barcode)), "FK_TblOrderExMaterial_TblBarcode");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblOrderExMaterial>(entity.HasOne<TblProductionOrder>((Expression<Func<TblOrderExMaterial, TblProductionOrder>>)((TblOrderExMaterial d) => d.Order)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblOrderExMaterial>>>)((TblProductionOrder p) => p.TblOrderExMaterials)).HasForeignKey((Expression<Func<TblOrderExMaterial, object>>)((TblOrderExMaterial d) => d.OrderId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderExMaterial_TblProductionOrder");
		});
		modelBuilder.Entity<TblOrderMaterial>((Action<EntityTypeBuilder<TblOrderMaterial>>)delegate(EntityTypeBuilder<TblOrderMaterial> entity)
		{
			entity.HasKey((Expression<Func<TblOrderMaterial, object>>)((TblOrderMaterial e) => new { e.OrderId, e.FurmulId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblOrderMaterial>(entity, "TblOrderMaterial");
			entity.Property<string>((Expression<Func<TblOrderMaterial, string>>)((TblOrderMaterial e) => e.OrderId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblOrderMaterial, decimal?>>)((TblOrderMaterial e) => e.Qty)), "decimal(18, 0)"), "QTY");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblFormula, TblOrderMaterial>(entity.HasOne<TblFormula>((Expression<Func<TblOrderMaterial, TblFormula>>)((TblOrderMaterial d) => d.Furmul)).WithMany((Expression<Func<TblFormula, IEnumerable<TblOrderMaterial>>>)((TblFormula p) => p.TblOrderMaterials)).HasForeignKey((Expression<Func<TblOrderMaterial, object>>)((TblOrderMaterial d) => d.FurmulId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderMaterial_TblFormula");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblOrderMaterial>(entity.HasOne<TblProductionOrder>((Expression<Func<TblOrderMaterial, TblProductionOrder>>)((TblOrderMaterial d) => d.Order)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblOrderMaterial>>>)((TblProductionOrder p) => p.TblOrderMaterials)).HasForeignKey((Expression<Func<TblOrderMaterial, object>>)((TblOrderMaterial d) => d.OrderId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderMaterial_TblProductionOrder");
		});
		modelBuilder.Entity<TblOrderPersonel>((Action<EntityTypeBuilder<TblOrderPersonel>>)delegate(EntityTypeBuilder<TblOrderPersonel> entity)
		{
			entity.HasKey((Expression<Func<TblOrderPersonel, object>>)((TblOrderPersonel e) => new { e.OrderId, e.ShiftId, e.ShiftDate, e.PersonelId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblOrderPersonel>(entity, "TblOrderPersonel");
			entity.Property<string>((Expression<Func<TblOrderPersonel, string>>)((TblOrderPersonel e) => e.OrderId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblOrderPersonel, DateTime>>)((TblOrderPersonel e) => e.ShiftDate)), "date");
			entity.Property<string>((Expression<Func<TblOrderPersonel, string>>)((TblOrderPersonel e) => e.RoleName)).HasMaxLength(50);
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblOrderPersonel>(entity.HasOne<TblProductionOrder>((Expression<Func<TblOrderPersonel, TblProductionOrder>>)((TblOrderPersonel d) => d.Order)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblOrderPersonel>>>)((TblProductionOrder p) => p.TblOrderPersonels)).HasForeignKey((Expression<Func<TblOrderPersonel, object>>)((TblOrderPersonel d) => d.OrderId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderPersonel_TblOrderPersonel");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<Role, TblOrderPersonel>(entity.HasOne<Role>((Expression<Func<TblOrderPersonel, Role>>)((TblOrderPersonel d) => d.Role)).WithMany((Expression<Func<Role, IEnumerable<TblOrderPersonel>>>)((Role p) => p.TblOrderPersonels)).HasForeignKey((Expression<Func<TblOrderPersonel, object>>)((TblOrderPersonel d) => d.RoleId)), "FK_TblOrderPersonel_TblRoles");
		});
		modelBuilder.Entity<TblOrderWaste>((Action<EntityTypeBuilder<TblOrderWaste>>)delegate(EntityTypeBuilder<TblOrderWaste> entity)
		{
			entity.HasKey((Expression<Func<TblOrderWaste, object>>)((TblOrderWaste e) => new { e.OrderId, e.MatrialId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblOrderWaste>(entity, "TblOrderWaste");
			entity.Property<string>((Expression<Func<TblOrderWaste, string>>)((TblOrderWaste e) => e.OrderId)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderWaste, string>>)((TblOrderWaste e) => e.MatrialId)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderWaste, string>>)((TblOrderWaste e) => e.Barcode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblOrderWaste, string>>)((TblOrderWaste e) => e.DocNo)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblOrderWaste, decimal?>>)((TblOrderWaste e) => e.WastePercent)), "decimal(18, 5)");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblBarcode, TblOrderWaste>(entity.HasOne<TblBarcode>((Expression<Func<TblOrderWaste, TblBarcode>>)((TblOrderWaste d) => d.BarcodeNavigation)).WithMany((Expression<Func<TblBarcode, IEnumerable<TblOrderWaste>>>)((TblBarcode p) => p.TblOrderWastes)).HasForeignKey((Expression<Func<TblOrderWaste, object>>)((TblOrderWaste d) => d.Barcode)), "FK_TblOrderWaste_TblBarcode");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblOrderWaste>(entity.HasOne<TblProductionOrder>((Expression<Func<TblOrderWaste, TblProductionOrder>>)((TblOrderWaste d) => d.Order)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblOrderWaste>>>)((TblProductionOrder p) => p.TblOrderWastes)).HasForeignKey((Expression<Func<TblOrderWaste, object>>)((TblOrderWaste d) => d.OrderId))
				.OnDelete((DeleteBehavior)0), "FK_TblOrderWaste_TblProductionOrder");
		});
		modelBuilder.Entity<TblProductionOrder>((Action<EntityTypeBuilder<TblProductionOrder>>)delegate(EntityTypeBuilder<TblProductionOrder> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblProductionOrder>(entity, "TblProductionOrder");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.Id)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblProductionOrder, decimal>>)((TblProductionOrder e) => e.ActiveKavities)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<Guid?>(entity.Property<Guid?>((Expression<Func<TblProductionOrder, Guid?>>)((TblProductionOrder e) => e.AtpitemId)), "ATPItemId");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.Barcode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.CearationTime)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblProductionOrder, DateTime>>)((TblProductionOrder e) => e.CreationTime)), "datetime");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.DocNo)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblProductionOrder, DateTime>>)((TblProductionOrder e) => e.ExpireDate)), "date");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblProductionOrder, decimal>>)((TblProductionOrder e) => e.Kavities)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblProductionOrder, decimal?>>)((TblProductionOrder e) => e.OkQty)), "decimal(18, 0)"), "OkQTY");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblProductionOrder, int?>>)((TblProductionOrder e) => e.OkqtyUnitId)), "OKQtyUnitId");
			RelationalPropertyBuilderExtensions.HasColumnName<DateTime>(RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblProductionOrder, DateTime>>)((TblProductionOrder e) => e.Pdate)), "date"), "PDate");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.ProductId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblProductionOrder, decimal>>)((TblProductionOrder e) => e.ProductQty)), "decimal(18, 2)"), "ProductQTY");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.ReqNo)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblProductionOrder, decimal>>)((TblProductionOrder e) => e.StartUpTime)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblProductionOrder, decimal?>>)((TblProductionOrder e) => e.Waste)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<TblProductionOrder, string>>)((TblProductionOrder e) => e.WasteTrackingCode)).HasMaxLength(50);
			RelationalForeignKeyBuilderExtensions.HasConstraintName<Atpitem, TblProductionOrder>(entity.HasOne<Atpitem>((Expression<Func<TblProductionOrder, Atpitem>>)((TblProductionOrder d) => d.Atpitem)).WithMany((Expression<Func<Atpitem, IEnumerable<TblProductionOrder>>>)((Atpitem p) => p.TblProductionOrders)).HasForeignKey((Expression<Func<TblProductionOrder, object>>)((TblProductionOrder d) => d.AtpitemId)), "FK_TblProductionOrder_ATPItem");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblBarcode, TblProductionOrder>(entity.HasOne<TblBarcode>((Expression<Func<TblProductionOrder, TblBarcode>>)((TblProductionOrder d) => d.BarcodeNavigation)).WithMany((Expression<Func<TblBarcode, IEnumerable<TblProductionOrder>>>)((TblBarcode p) => p.TblProductionOrders)).HasForeignKey((Expression<Func<TblProductionOrder, object>>)((TblProductionOrder d) => d.Barcode)), "FK_TblProductionOrder_TblBarcode");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblFormula, TblProductionOrder>(entity.HasOne<TblFormula>((Expression<Func<TblProductionOrder, TblFormula>>)((TblProductionOrder d) => d.Formul)).WithMany((Expression<Func<TblFormula, IEnumerable<TblProductionOrder>>>)((TblFormula p) => p.TblProductionOrders)).HasForeignKey((Expression<Func<TblProductionOrder, object>>)((TblProductionOrder d) => d.FormulId)), "FK_TblProductionOrder_TblFormula");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblLine, TblProductionOrder>(entity.HasOne<TblLine>((Expression<Func<TblProductionOrder, TblLine>>)((TblProductionOrder d) => d.Line)).WithMany((Expression<Func<TblLine, IEnumerable<TblProductionOrder>>>)((TblLine p) => p.TblProductionOrders)).HasForeignKey((Expression<Func<TblProductionOrder, object>>)((TblProductionOrder d) => d.LineId)), "FK_TblProductionOrder_TblLine");
		});
		modelBuilder.Entity<TblShftStop>((Action<EntityTypeBuilder<TblShftStop>>)delegate(EntityTypeBuilder<TblShftStop> entity)
		{
			entity.HasKey((Expression<Func<TblShftStop, object>>)((TblShftStop e) => new { e.ProgramId, e.ShiftId, e.DoingDate, e.StopTypeId }));
			entity.Property<string>((Expression<Func<TblShftStop, string>>)((TblShftStop e) => e.ProgramId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblShftStop, DateTime>>)((TblShftStop e) => e.DoingDate)), "date");
			entity.Property<string>((Expression<Func<TblShftStop, string>>)((TblShftStop e) => e.Description)).HasMaxLength(255);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShftStop, decimal?>>)((TblShftStop e) => e.Hours)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<TblShftStop, string>>)((TblShftStop e) => e.StopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShftStop, decimal?>>)((TblShftStop e) => e.StopPercent)), "decimal(18, 0)");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<StopType, TblShftStop>(entity.HasOne<StopType>((Expression<Func<TblShftStop, StopType>>)((TblShftStop d) => d.StopType)).WithMany((Expression<Func<StopType, IEnumerable<TblShftStop>>>)((StopType p) => p.TblShftStops)).HasForeignKey((Expression<Func<TblShftStop, object>>)((TblShftStop d) => d.StopTypeId))
				.OnDelete((DeleteBehavior)0), "FK_TblShftStops_TblShftStops");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblShiptProgram, TblShftStop>(entity.HasOne<TblShiptProgram>((Expression<Func<TblShftStop, TblShiptProgram>>)((TblShftStop d) => d.TblShiptProgram)).WithMany((Expression<Func<TblShiptProgram, IEnumerable<TblShftStop>>>)((TblShiptProgram p) => p.TblShftStops)).HasForeignKey((Expression<Func<TblShftStop, object>>)((TblShftStop d) => new { d.ProgramId, d.ShiftId, d.DoingDate }))
				.OnDelete((DeleteBehavior)0), "FK_TblShftStops_TblShiptProgram");
		});
		modelBuilder.Entity<TblShiptProgram>((Action<EntityTypeBuilder<TblShiptProgram>>)delegate(EntityTypeBuilder<TblShiptProgram> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<TblShiptProgram, object>>)((TblShiptProgram e) => new { e.ProgramId, e.ShiftId, e.DoingDate })), "PK_TblShiptProgram_1");
			RelationalEntityTypeBuilderExtensions.ToTable<TblShiptProgram>(entity, "TblShiptProgram");
			entity.Property<string>((Expression<Func<TblShiptProgram, string>>)((TblShiptProgram e) => e.ProgramId)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(entity.Property<DateTime>((Expression<Func<TblShiptProgram, DateTime>>)((TblShiptProgram e) => e.DoingDate)), "date");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.ActiveKavities)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<TblShiptProgram, string>>)((TblShiptProgram e) => e.DocNo)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.DoingHours)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.DoingQty)), "decimal(18, 2)"), "DoingQTY");
			RelationalPropertyBuilderExtensions.HasColumnName<bool>(entity.Property<bool>((Expression<Func<TblShiptProgram, bool>>)((TblShiptProgram e) => e.IsSentTostore)), "isSentTostore");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.OkQty)), "decimal(18, 2)"), "OkQTY");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.RealDoingHour)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.RealQty)), "decimal(18, 2)"), "RealQTY");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.StartUpTime)), "decimal(18, 4)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblShiptProgram, decimal?>>)((TblShiptProgram e) => e.StopTime)), "decimal(18, 4)");
			RelationalForeignKeyBuilderExtensions.HasConstraintName<TblProductionOrder, TblShiptProgram>(entity.HasOne<TblProductionOrder>((Expression<Func<TblShiptProgram, TblProductionOrder>>)((TblShiptProgram d) => d.Program)).WithMany((Expression<Func<TblProductionOrder, IEnumerable<TblShiptProgram>>>)((TblProductionOrder p) => p.TblShiptPrograms)).HasForeignKey((Expression<Func<TblShiptProgram, object>>)((TblShiptProgram d) => d.ProgramId))
				.OnDelete((DeleteBehavior)0), "FK_TblShiptProgram_TblProductionOrder");
		});
	}
}
