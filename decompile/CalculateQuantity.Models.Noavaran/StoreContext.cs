using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CalculateQuantity.Models.Noavaran;

public class StoreContext : DbContext
{
	public virtual DbSet<Attach> Attaches { get; set; }

	public virtual DbSet<Cart> Carts { get; set; }

	public virtual DbSet<Ccode> Ccodes { get; set; }

	public virtual DbSet<Code> Codes { get; set; }

	public virtual DbSet<Code1> Code1s { get; set; }

	public virtual DbSet<Code2> Code2s { get; set; }

	public virtual DbSet<Color> Colors { get; set; }

	public virtual DbSet<Darpar> Darpars { get; set; }

	public virtual DbSet<Detail> Details { get; set; }

	public virtual DbSet<Error> Errors { get; set; }

	public virtual DbSet<Exchange> Exchanges { get; set; }

	public virtual DbSet<FcFifo> FcFifos { get; set; }

	public virtual DbSet<FieldName> FieldNames { get; set; }

	public virtual DbSet<FoxUser> FoxUsers { get; set; }

	public virtual DbSet<Importp> Importps { get; set; }

	public virtual DbSet<Input> Inputs { get; set; }

	public virtual DbSet<Inste> Instes { get; set; }

	public virtual DbSet<InsteadView> InsteadViews { get; set; }

	public virtual DbSet<KalaPart> KalaParts { get; set; }

	public virtual DbSet<Karpar> Karpars { get; set; }

	public virtual DbSet<Material> Materials { get; set; }

	public virtual DbSet<MaterialTemp> MaterialTemps { get; set; }

	public virtual DbSet<Order1> Order1s { get; set; }

	public virtual DbSet<OrderBuy> OrderBuys { get; set; }

	public virtual DbSet<Output> Outputs { get; set; }

	public virtual DbSet<Part> Parts { get; set; }

	public virtual DbSet<PishFactor> PishFactors { get; set; }

	public virtual DbSet<Project> Projects { get; set; }

	public virtual DbSet<Request> Requests { get; set; }

	public virtual DbSet<RequestKala> RequestKalas { get; set; }

	public virtual DbSet<Requestofstore> Requestofstores { get; set; }

	public virtual DbSet<Return> Returns { get; set; }

	public virtual DbSet<ReturnBuy> ReturnBuys { get; set; }

	public virtual DbSet<Returnold1> Returnold1s { get; set; }

	public virtual DbSet<Score> Scores { get; set; }

	public virtual DbSet<Serial> Serials { get; set; }

	public virtual DbSet<Sheet1> Sheet1s { get; set; }

	public virtual DbSet<Shop> Shops { get; set; }

	public virtual DbSet<ShopKharid> ShopKharids { get; set; }

	public virtual DbSet<Store> Stores { get; set; }

	public virtual DbSet<StoreSpec> StoreSpecs { get; set; }

	public virtual DbSet<Table1> Table1s { get; set; }

	public virtual DbSet<TblAction> TblActions { get; set; }

	public virtual DbSet<TblAddressZamimeh> TblAddressZamimehs { get; set; }

	public virtual DbSet<TblBahaForoosh> TblBahaForooshes { get; set; }

	public virtual DbSet<TblBarBari> TblBarBaris { get; set; }

	public virtual DbSet<TblBudjetForoosh> TblBudjetForooshes { get; set; }

	public virtual DbSet<TblChangeWithPersonel> TblChangeWithPersonels { get; set; }

	public virtual DbSet<TblChop> TblChops { get; set; }

	public virtual DbSet<TblCity> TblCities { get; set; }

	public virtual DbSet<TblCodeCompVaBazar> TblCodeCompVaBazars { get; set; }

	public virtual DbSet<TblDateValidPassword> TblDateValidPasswords { get; set; }

	public virtual DbSet<TblDesignRep> TblDesignReps { get; set; }

	public virtual DbSet<TblDesk> TblDesks { get; set; }

	public virtual DbSet<TblError> TblErrors { get; set; }

	public virtual DbSet<TblGroupAccess> TblGroupAccesses { get; set; }

	public virtual DbSet<TblGroupUser> TblGroupUsers { get; set; }

	public virtual DbSet<TblHistory> TblHistories { get; set; }

	public virtual DbSet<TblHistoryOld> TblHistoryOlds { get; set; }

	public virtual DbSet<TblKalaPart> TblKalaParts { get; set; }

	public virtual DbSet<TblKhorooji> TblKhoroojis { get; set; }

	public virtual DbSet<TblMainReport> TblMainReports { get; set; }

	public virtual DbSet<TblModirForoosh> TblModirForooshes { get; set; }

	public virtual DbSet<TblObjectReport> TblObjectReports { get; set; }

	public virtual DbSet<TblPercentReport> TblPercentReports { get; set; }

	public virtual DbSet<TblPeriod> TblPeriods { get; set; }

	public virtual DbSet<TblPersonel> TblPersonels { get; set; }

	public virtual DbSet<TblProductCode> TblProductCodes { get; set; }

	public virtual DbSet<TblProvince> TblProvinces { get; set; }

	public virtual DbSet<TblSendMessage> TblSendMessages { get; set; }

	public virtual DbSet<TblSharhSelect> TblSharhSelects { get; set; }

	public virtual DbSet<TblSharhSelectItem> TblSharhSelectItems { get; set; }

	public virtual DbSet<TblSm> TblSms { get; set; }

	public virtual DbSet<TblStoreCheck> TblStoreChecks { get; set; }

	public virtual DbSet<TblTafkikZirSerial> TblTafkikZirSerials { get; set; }

	public virtual DbSet<TblTag> TblTags { get; set; }

	public virtual DbSet<TblTanzimatAsnadAnbar> TblTanzimatAsnadAnbars { get; set; }

	public virtual DbSet<TblTask> TblTasks { get; set; }

	public virtual DbSet<TblUser> TblUsers { get; set; }

	public virtual DbSet<TblUserTask> TblUserTasks { get; set; }

	public virtual DbSet<TblVoroodi> TblVoroodis { get; set; }

	public virtual DbSet<Unit> Units { get; set; }

	public virtual DbSet<ViewaccKartExch> ViewaccKartExches { get; set; }

	public virtual DbSet<ViewaccKartIn> ViewaccKartIns { get; set; }

	public virtual DbSet<ViewaccKartMat> ViewaccKartMats { get; set; }

	public virtual DbSet<ViewaccKartOut> ViewaccKartOuts { get; set; }

	public virtual DbSet<ViewaccKartOut2> ViewaccKartOut2s { get; set; }

	public virtual DbSet<ViewaccKartRet> ViewaccKartRets { get; set; }

	public virtual DbSet<ViewaccKartRetBuy> ViewaccKartRetBuys { get; set; }

	public virtual DbSet<ViewactGhesmat1> ViewactGhesmat1s { get; set; }

	public virtual DbSet<ViewactGhesmat2> ViewactGhesmat2s { get; set; }

	public virtual DbSet<ViewactGhesmatCode1> ViewactGhesmatCode1s { get; set; }

	public virtual DbSet<ViewactGhesmatCode2> ViewactGhesmatCode2s { get; set; }

	public virtual DbSet<ViewactMarkaz1> ViewactMarkaz1s { get; set; }

	public virtual DbSet<ViewactMarkaz2> ViewactMarkaz2s { get; set; }

	public virtual DbSet<ViewbuyKala> ViewbuyKalas { get; set; }

	public virtual DbSet<ViewbuyTabaghe> ViewbuyTabaghes { get; set; }

	public virtual DbSet<ViewexchangeRiz> ViewexchangeRizs { get; set; }

	public virtual DbSet<Viewforoosh> Viewforooshes { get; set; }

	public virtual DbSet<Viewghesmat1> Viewghesmat1s { get; set; }

	public virtual DbSet<Viewghesmat2> Viewghesmat2s { get; set; }

	public virtual DbSet<ViewghesmatOutput1> ViewghesmatOutput1s { get; set; }

	public virtual DbSet<ViewghesmatOutput2> ViewghesmatOutput2s { get; set; }

	public virtual DbSet<ViewhazinehProject1> ViewhazinehProject1s { get; set; }

	public virtual DbSet<ViewhazinehProject2> ViewhazinehProject2s { get; set; }

	public virtual DbSet<Viewinput> Viewinputs { get; set; }

	public virtual DbSet<ViewinputSumCode> ViewinputSumCodes { get; set; }

	public virtual DbSet<ViewkalaInAnbar> ViewkalaInAnbars { get; set; }

	public virtual DbSet<ViewkalaInAnbarMegdari> ViewkalaInAnbarMegdaris { get; set; }

	public virtual DbSet<ViewkalaInSherkat> ViewkalaInSherkats { get; set; }

	public virtual DbSet<ViewkalaInSherkatMegdari> ViewkalaInSherkatMegdaris { get; set; }

	public virtual DbSet<Viewkart1Output> Viewkart1Outputs { get; set; }

	public virtual DbSet<ViewkartBazeh> ViewkartBazehs { get; set; }

	public virtual DbSet<ViewkartExChange> ViewkartExChanges { get; set; }

	public virtual DbSet<ViewkartInput> ViewkartInputs { get; set; }

	public virtual DbSet<ViewkartMaterial> ViewkartMaterials { get; set; }

	public virtual DbSet<ViewkartOutput> ViewkartOutputs { get; set; }

	public virtual DbSet<ViewkartReturn> ViewkartReturns { get; set; }

	public virtual DbSet<ViewkartReturnBuy> ViewkartReturnBuys { get; set; }

	public virtual DbSet<ViewlistCodeKala> ViewlistCodeKalas { get; set; }

	public virtual DbSet<ViewlistPart1> ViewlistPart1s { get; set; }

	public virtual DbSet<ViewlistPriceKala> ViewlistPriceKalas { get; set; }

	public virtual DbSet<Viewlistpart2> Viewlistpart2s { get; set; }

	public virtual DbSet<ViewmainAccKart> ViewmainAccKarts { get; set; }

	public virtual DbSet<ViewmainKartAnbar> ViewmainKartAnbars { get; set; }

	public virtual DbSet<ViewordPoint> ViewordPoints { get; set; }

	public virtual DbSet<Viewoutput> Viewoutputs { get; set; }

	public virtual DbSet<ViewoutputSumCode> ViewoutputSumCodes { get; set; }

	public virtual DbSet<Viewpart> Viewparts { get; set; }

	public virtual DbSet<ViewpartHazineh1> ViewpartHazineh1s { get; set; }

	public virtual DbSet<ViewpartHazineh2> ViewpartHazineh2s { get; set; }

	public virtual DbSet<ViewprjOutput> ViewprjOutputs { get; set; }

	public virtual DbSet<ViewprjReturn> ViewprjReturns { get; set; }

	public virtual DbSet<ViewprjSumMasraf1> ViewprjSumMasraf1s { get; set; }

	public virtual DbSet<ViewprjSumMasraf2> ViewprjSumMasraf2s { get; set; }

	public virtual DbSet<ViewrequestKala> ViewrequestKalas { get; set; }

	public virtual DbSet<Viewreturn> Viewreturns { get; set; }

	public virtual DbSet<ViewreturnMegdari> ViewreturnMegdaris { get; set; }

	public virtual DbSet<ViewsarjamHazineh1> ViewsarjamHazineh1s { get; set; }

	public virtual DbSet<ViewsarjamHazineh2> ViewsarjamHazineh2s { get; set; }

	public virtual DbSet<ViewsumInput> ViewsumInputs { get; set; }

	public virtual DbSet<ViewsumOutput> ViewsumOutputs { get; set; }

	public virtual DbSet<ViewsumReturn> ViewsumReturns { get; set; }

	public virtual DbSet<ViewtarazAnbar> ViewtarazAnbars { get; set; }

	public virtual DbSet<ViewtarazGroh> ViewtarazGrohs { get; set; }

	public virtual DbSet<ViewtarazTabaghe> ViewtarazTabaghes { get; set; }

	public virtual DbSet<ViewtarazZirGroh> ViewtarazZirGrohs { get; set; }

	public virtual DbSet<XlsTable> XlsTables { get; set; }

	public StoreContext()
	{
	}

	public StoreContext(DbContextOptions<StoreContext> options)
		: base((DbContextOptions)(object)options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		RelationalModelBuilderExtensions.UseCollation(modelBuilder, "Arabic_CI_AS");
		modelBuilder.Entity<Attach>((Action<EntityTypeBuilder<Attach>>)delegate(EntityTypeBuilder<Attach> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Attach>(entity.HasNoKey(), "ATTACH");
			entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.Address)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.Barnameh)).HasMaxLength(10), "BARNAMEH");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.CarComp)).HasMaxLength(20), "CAR_COMP");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.CarName)).HasMaxLength(50), "Car_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.CarNo)).HasMaxLength(15), "CAR_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Attach, byte?>>)((Attach e) => e.CarType)), "CAR_TYPE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Attach, double?>>)((Attach e) => e.CarW)), "CAR_W");
			entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.CodeKala)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.CompIno)).HasMaxLength(10), "COMP_INO");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.Cosoorat)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.DateGhabz)).HasMaxLength(10), "DATE_GHABZ");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Attach, int?>>)((Attach e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.DriverNam)).HasMaxLength(25), "DRIVER_NAM");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.Ezafat)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Attach, int?>>)((Attach e) => e.Ghabz)), "GHABZ");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Attach, double?>>)((Attach e) => e.GrossW)), "GROSS_W");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.HamlPriceVahed)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.Hamlprice)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Attach, byte?>>)((Attach e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Attach, double?>>)((Attach e) => e.NetW)), "NET_W");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.OrderNo)).HasMaxLength(10), "ORDER_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Attach, int?>>)((Attach e) => e.PermNo)), "PERM_NO");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.Sayer)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Attach, decimal?>>)((Attach e) => e.SayerVahed)), "decimal(9, 0)");
			entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.Sharh)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Attach, short?>>)((Attach e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Attach, string>>)((Attach e) => e.TechNo)).HasMaxLength(10), "TECH_NO");
		});
		modelBuilder.Entity<Cart>((Action<EntityTypeBuilder<Cart>>)delegate(EntityTypeBuilder<Cart> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Cart>(entity.HasNoKey(), "CART");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Code)), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Cart, string>>)((Cart e) => e.DocDate)).HasMaxLength(8), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Quan)), "QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Remain)), "REMAIN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Cart, double?>>)((Cart e) => e.TypeDoc)), "TYPE_DOC");
		});
		modelBuilder.Entity<Ccode>((Action<EntityTypeBuilder<Ccode>>)delegate(EntityTypeBuilder<Ccode> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Ccode>(entity.HasNoKey(), "CCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Ccode, string>>)((Ccode e) => e.Date)).HasMaxLength(8), "DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Ccode, double?>>)((Ccode e) => e.Newcode)), "NEWCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Ccode, double?>>)((Ccode e) => e.Oldcode)), "OLDCODE");
		});
		modelBuilder.Entity<Code>((Action<EntityTypeBuilder<Code>>)delegate(EntityTypeBuilder<Code> entity)
		{
			entity.HasKey((Expression<Func<Code, object>>)((Code e) => e.Code1));
			RelationalEntityTypeBuilderExtensions.ToTable<Code>(entity, "Code");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Code1)).HasMaxLength(14), "Code");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.AvePrice)), "Ave_Price");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.BarCode)).HasMaxLength(17);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.CodeBazargani)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.CodeComputer)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Country)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code, decimal?>>)((Code e) => e.DarsadForoosh)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.DateIgad)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Dis)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.DisLatin)).HasMaxLength(1000);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Expired)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Fcost)), "FCost");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Formul)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code, decimal?>>)((Code e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Hdate)).HasMaxLength(10), "HDate");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Hisdis)).HasMaxLength(500), "HISDis");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Incost)), "INCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.LastPrice)), "Last_Price");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Code, int?>>)((Code e) => e.LifeUnit)), "Life_Unit");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Mablag)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Maker)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Code, long?>>)((Code e) => e.OrdPoint)), "ORD_Point");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Code, int?>>)((Code e) => e.OrdQuan)), "ORD_Quan");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code, decimal?>>)((Code e) => e.Packet)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.ParentCode)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code, decimal?>>)((Code e) => e.Quan3)), "decimal(18, 4)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.Qunit2)), "QUnit2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Rdate)).HasMaxLength(10), "RDate");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Rdis)).HasMaxLength(200), "RDis");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Code, short?>>)((Code e) => e.SPrint)), "S_Print");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<double?>(entity.Property<double?>((Expression<Func<Code, double?>>)((Code e) => e.SelPrice)), "([dbo].[PriceCode]([Code]))", (bool?)false), "Sel_Price");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Shenaseh)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.TechNo)).HasMaxLength(25), "Tech_No");
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Tolidd)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.Unit2Name)).HasMaxLength(50), "([dbo].[UnitName]([Unit2]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.UnitName)).HasMaxLength(50), "([dbo].[UnitName]([Unit]))", (bool?)false);
			entity.Property<string>((Expression<Func<Code, string>>)((Code e) => e.ZaribMasraf)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code, decimal?>>)((Code e) => e.ZaribQuan)), "decimal(9, 4)");
		});
		modelBuilder.Entity<Code1>((Action<EntityTypeBuilder<Code1>>)delegate(EntityTypeBuilder<Code1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Code1>(entity.HasNoKey(), "Code1");
			entity.Property<string>((Expression<Func<Code1, string>>)((Code1 e) => e.Date)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Code1, int>>)((Code1 e) => e.Id)).ValueGeneratedOnAdd(), "id");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<Code1, string>>)((Code1 e) => e.KalaCode)).HasMaxLength(20).IsUnicode(false), true);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code1, string>>)((Code1 e) => e.KalaName)).HasMaxLength(50), "KalaNAme");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code1, decimal?>>)((Code1 e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code1, decimal?>>)((Code1 e) => e.ShopCode)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Code1, string>>)((Code1 e) => e.ShopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code1, decimal?>>)((Code1 e) => e.Store)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Code1, string>>)((Code1 e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<Code2>((Action<EntityTypeBuilder<Code2>>)delegate(EntityTypeBuilder<Code2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Code2>(entity.HasNoKey(), "Code2");
			entity.Property<string>((Expression<Func<Code2, string>>)((Code2 e) => e.Date)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Code2, int>>)((Code2 e) => e.Id)).ValueGeneratedOnAdd(), "id");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<Code2, string>>)((Code2 e) => e.KalaCode)).HasMaxLength(20).IsUnicode(false), true);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Code2, string>>)((Code2 e) => e.KalaName)).HasMaxLength(50), "KalaNAme");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code2, decimal?>>)((Code2 e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code2, decimal?>>)((Code2 e) => e.ShopCode)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Code2, string>>)((Code2 e) => e.ShopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Code2, decimal?>>)((Code2 e) => e.Store)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Code2, string>>)((Code2 e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<Color>((Action<EntityTypeBuilder<Color>>)delegate(EntityTypeBuilder<Color> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Color>(entity.HasNoKey(), "COLOR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col1A)).HasMaxLength(1), "COL1_A");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col1B)).HasMaxLength(1), "COL1_B");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col2A)).HasMaxLength(1), "COL2_A");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col2B)).HasMaxLength(1), "COL2_B");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col3A)).HasMaxLength(1), "COL3_A");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col3B)).HasMaxLength(1), "COL3_B");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col4A)).HasMaxLength(1), "COL4_A");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col4B)).HasMaxLength(1), "COL4_B");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col5A)).HasMaxLength(1), "COL5_A");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Color, string>>)((Color e) => e.Col5B)).HasMaxLength(1), "COL5_B");
		});
		modelBuilder.Entity<Darpar>((Action<EntityTypeBuilder<Darpar>>)delegate(EntityTypeBuilder<Darpar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Darpar>(entity.HasNoKey(), "DARPAR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.AccNo)).HasMaxLength(20), "ACC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Darpar, double?>>)((Darpar e) => e.Amount)), "AMOUNT");
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.BankName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Darpar, byte?>>)((Darpar e) => e.Code)), "CODE");
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.CodeShobeh)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.CodeVahedD)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.Date)).HasMaxLength(10), "DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.DateCh)).HasMaxLength(10), "DATE_CH");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.FactorNo)).HasMaxLength(10), "Factor_No");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.FishNo)).HasMaxLength(15), "FISH_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Darpar, short?>>)((Darpar e) => e.KarbarFk)), "Karbar_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Darpar, byte?>>)((Darpar e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Darpar, bool?>>)((Darpar e) => e.MCloseD)), "M_CloseD");
			entity.Property<int>((Expression<Func<Darpar, int>>)((Darpar e) => e.NumberDarPar)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Darpar, long?>>)((Darpar e) => e.PishNo)), "Pish_No");
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.SahebeCheck)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.Sharh)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Darpar, string>>)((Darpar e) => e.ShobehName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Darpar, double?>>)((Darpar e) => e.ShopCode)), "SHOP_CODE");
		});
		modelBuilder.Entity<Detail>((Action<EntityTypeBuilder<Detail>>)delegate(EntityTypeBuilder<Detail> entity)
		{
			entity.HasNoKey();
			entity.Property<string>((Expression<Func<Detail, string>>)((Detail e) => e.Font)).HasMaxLength(255);
			entity.Property<string>((Expression<Func<Detail, string>>)((Detail e) => e.Name)).HasMaxLength(50);
		});
		modelBuilder.Entity<Error>((Action<EntityTypeBuilder<Error>>)delegate(EntityTypeBuilder<Error> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Error>(entity.HasNoKey(), "ERROR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Error, string>>)((Error e) => e.Date)).HasMaxLength(8), "DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Error, double?>>)((Error e) => e.Errs)), "ERRS");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Error, double?>>)((Error e) => e.Lins)), "LINS");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Error, string>>)((Error e) => e.Mess)).HasMaxLength(50), "MESS");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Error, string>>)((Error e) => e.Mess1)).HasMaxLength(50), "MESS1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Error, string>>)((Error e) => e.Prgs)).HasMaxLength(20), "PRGS");
		});
		modelBuilder.Entity<Exchange>((Action<EntityTypeBuilder<Exchange>>)delegate(EntityTypeBuilder<Exchange> entity)
		{
			entity.HasKey((Expression<Func<Exchange, object>>)((Exchange e) => new { e.DocNo, e.Seq, e.DocDate, e.Store }));
			RelationalEntityTypeBuilderExtensions.ToTable<Exchange>(entity, "EXCHANGE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Exchange, int>>)((Exchange e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Exchange, int>>)((Exchange e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Exchange, int>>)((Exchange e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.BarCodeE)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Exchange, double?>>)((Exchange e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Exchange, decimal?>>)((Exchange e) => e.CostDateEngheza)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.DateEnghezaE)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Exchange, long?>>)((Exchange e) => e.DocNoVaset)), "Doc_NoVaset");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.ExCodeVahed)).HasMaxLength(15), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Gcode)).HasMaxLength(3), "([dbo].[Gcode1]([Code]))", (bool?)false), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Gzcode)).HasMaxLength(3), "([dbo].[Gcode2]([Code]))", (bool?)false), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Gzzcode)).HasMaxLength(4), "([dbo].[Gcode3]([Code]))", (bool?)false), "GZZCode");
			entity.Property<long>((Expression<Func<Exchange, long>>)((Exchange e) => e.IdNumberE)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Loc)).HasMaxLength(22), "([dbo].[KalaLocAll]([Code],[Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Exchange, short?>>)((Exchange e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Exchange, bool?>>)((Exchange e) => e.MCloseM)), "M_CloseM");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Exchange, bool?>>)((Exchange e) => e.MCloseR)), "M_CloseR");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Exchange, double?>>)((Exchange e) => e.NewCost)), "NEW_COST");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Exchange, decimal?>>)((Exchange e) => e.OldCost)), "decimal(18, 0)"), "Old_Cost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Exchange, double?>>)((Exchange e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Exchange, double?>>)((Exchange e) => e.Quan)), "QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Exchange, double?>>)((Exchange e) => e.Quan2)), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Exchange, decimal?>>)((Exchange e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Exchange, decimal?>>)((Exchange e) => e.Quankomaki)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Exchange, int?>>)((Exchange e) => e.RecStore)), "REC_STORE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.RecStoreName)).HasMaxLength(50), "([dbo].[storename]([Rec_Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Serial)).HasMaxLength(25), "SERIAL");
			entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.Sharh)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.StoreName)).HasMaxLength(50), "([dbo].[storename]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Exchange, short?>>)((Exchange e) => e.Type)), "TYPE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Exchange, string>>)((Exchange e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<FcFifo>((Action<EntityTypeBuilder<FcFifo>>)delegate(EntityTypeBuilder<FcFifo> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<FcFifo>(entity.HasNoKey(), "FC_FIFO");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.Address)).HasMaxLength(100), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.BuyDate)).HasMaxLength(8), "BUY_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.BuyNo)), "BUY_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.BuySeq)), "BUY_SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.BuyerCode)), "BUYER_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.Code)).HasMaxLength(14), "CODE");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.Code1)).HasMaxLength(14), "(null)");
			entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.Code2)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.CodeVahed)).HasMaxLength(15), "(null)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.Computer)).HasMaxLength(50), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.ConfQuan)), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<FcFifo, decimal?>>)((FcFifo e) => e.CostFiFo)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Fcode)), "FCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Gcode)), "GCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<FcFifo, bool?>>)((FcFifo e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.NewCost)), "NEW_COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.OrderDate)).HasMaxLength(8), "ORDER_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.OrderNo)), "ORDER_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.OrderQuan)), "ORDER_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<FcFifo, bool?>>)((FcFifo e) => e.PriceKind)), "PRICE_KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FcFifo, string>>)((FcFifo e) => e.RegDate)).HasMaxLength(8), "REG_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Sanad)), "SANAD");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.SendQuan)), "SEND_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Source)), "SOURCE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<FcFifo, double?>>)((FcFifo e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<FieldName>((Action<EntityTypeBuilder<FieldName>>)delegate(EntityTypeBuilder<FieldName> entity)
		{
			entity.HasNoKey();
			entity.Property<string>((Expression<Func<FieldName, string>>)((FieldName e) => e.Field)).HasMaxLength(1000);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<FieldName, int?>>)((FieldName e) => e.Pk)), "pk");
		});
		modelBuilder.Entity<FoxUser>((Action<EntityTypeBuilder<FoxUser>>)delegate(EntityTypeBuilder<FoxUser> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<FoxUser>(entity.HasNoKey(), "FoxUser");
			entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.Data)).HasMaxLength(255);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.Id)).HasMaxLength(50), "ID");
			entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.Name)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.ReadOnly)).HasMaxLength(10).IsUnicode(false), true);
			entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.Type)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<FoxUser, string>>)((FoxUser e) => e.UpDated)).HasMaxLength(11);
		});
		modelBuilder.Entity<Importp>((Action<EntityTypeBuilder<Importp>>)delegate(EntityTypeBuilder<Importp> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Importp>(entity.HasNoKey(), "IMPORTP");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Amount)), "AMOUNT");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Comm1)).HasMaxLength(10), "COMM1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Comm2)).HasMaxLength(10), "COMM2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Comm3)).HasMaxLength(10), "COMM3");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Comm4)).HasMaxLength(10), "COMM4");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Comm5)).HasMaxLength(10), "COMM5");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Number)), "NUMBER");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Remaind)), "REMAIND");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Sign)), "SIGN");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Importp, string>>)((Importp e) => e.Status)).HasMaxLength(1), "STATUS");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Importp, double?>>)((Importp e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<Input>((Action<EntityTypeBuilder<Input>>)delegate(EntityTypeBuilder<Input> entity)
		{
			entity.HasKey((Expression<Func<Input, object>>)((Input e) => e.IdNumber));
			RelationalEntityTypeBuilderExtensions.ToTable<Input>(entity, "INPUT");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Anbarak)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.ArzNoe)).HasMaxLength(15), "Arz_Noe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.ArzP)), "decimal(9, 2)"), "Arz_P");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.ArzT)), "decimal(18, 4)"), "Arz_T");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.BarCodeI)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.BarnamehNo)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.BaskoolNo)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.BuyDate)).HasMaxLength(10), "BUY_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.BuyNo)), "BUY_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.BuyerCode)), "BUYER_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.BuyerName)).HasMaxLength(50), "([dbo].[KarParName]([Buyer_Code]))", (bool?)false), "BUYER_Name");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Chang)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.CheckBarCode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Code)).HasMaxLength(20), "CODE");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.CodeEnhesariI)).HasMaxLength(70);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.CodeFarei)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.ConfQuan)), "(0)"), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.Cost)), "(0)"), "COST");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.CostAsli)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.CostDateEngheza)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.CostkharejAbad)), "decimal(9, 0)");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Darajeh)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.DarsadFlesi)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.DarsadGirFlesi)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.DarsadNakhales)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.DarsadWazn)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.DateEngheza)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.DatePardakht)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.DisCountI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.DisCountI2)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(RelationalPropertyBuilderExtensions.HasComment<int>(entity.Property<int>((Expression<Func<Input, int>>)((Input e) => e.DocNo)), "شماره رسيد"), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Input, long?>>)((Input e) => e.DocNoVaset)), "Doc_NoVaset");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.FactornoScan)), "Factorno_Scan");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Garardad)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Gcode)).HasMaxLength(3), "([dbo].[Gcode1]([Code]))", (bool?)false), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Gzcode)).HasMaxLength(3), "([dbo].[Gcode2]([Code]))", (bool?)false), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Gzzcode)).HasMaxLength(4), "([dbo].[Gcode3]([Code]))", (bool?)false), "GZZCode");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.HamlPriceI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.HamlPriceI2)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<byte?>(entity.Property<byte?>((Expression<Func<Input, byte?>>)((Input e) => e.HamzamanI)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.InCodeVahed)).HasMaxLength(15), "(null)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.KarbarInsI)), "KarbarIns_I");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.KarbarUpI)), "KarbarUp_I");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.KharejAbad)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.KhodroNo)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Loc)).HasMaxLength(22), "([dbo].[KalaLocAll]([Code],[Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Loc1Ja)).HasMaxLength(10), "Loc1JA");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Loc2Ja)).HasMaxLength(10), "Loc2JA");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Loc3Ja)).HasMaxLength(10), "Loc3JA");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Loc4Ja)).HasMaxLength(10), "Loc4JA");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Input, short?>>)((Input e) => e.MClose)), "(0)"), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Input, bool?>>)((Input e) => e.MCloseM)), "M_CloseM");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Input, bool?>>)((Input e) => e.MCloseR)), "M_CloseR");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Mabdae)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.MahalTakhleah)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.MegdarNaKhales)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.NameKharid)).HasMaxLength(35);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.NewCost)), "NEW_COST");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.NoeGorazeh)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.NoeKhodro)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.NoeNakhalesi)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.OldCost)), "decimal(18, 0)"), "Old_Cost");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.OrderDate)).HasMaxLength(10), "ORDER_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.OrderNo)), "ORDER_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Input, short?>>)((Input e) => e.OrderQuan)), "ORDER_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.PerTakh)), "decimal(18, 0)"), "Per_Takh");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.Price)), "(0)"), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.PriceAnbar)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.PriceAsli)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Input, short?>>)((Input e) => e.PriceKind)), "PRICE_KIND");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.PriceShercat)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.QrCode)).HasMaxLength(1000);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.Quality)), "QUALITY");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.Quan2)), "(0)"), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.RegDate)).HasMaxLength(10), "REG_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.Sanad)), "SANAD");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Input, double?>>)((Input e) => e.SendQuan)), "SEND_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Input, int>>)((Input e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.ShahrI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Sharh)).HasMaxLength(30), "SHARH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Input, int?>>)((Input e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Input, long?>>)((Input e) => e.ShopPardakht)), "Shop_Pardakht");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.SourceName)).HasMaxLength(30), "([dbo].[NameTamin]([Source]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Input, int>>)((Input e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.TakhleahTavasot)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.Tozin)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.TrainingI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.UnitName2)).HasMaxLength(20), "([dbo].[Uni2]([Code]))", (bool?)false), "unitName2");
			entity.Property<string>((Expression<Func<Input, string>>)((Input e) => e.Vazeat)).HasMaxLength(5);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.VaznBaBar)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.VaznKharejAbad)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Input, decimal?>>)((Input e) => e.VaznNoBar)), "decimal(18, 0)");
		});
		modelBuilder.Entity<Inste>((Action<EntityTypeBuilder<Inste>>)delegate(EntityTypeBuilder<Inste> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Inste>(entity.HasNoKey(), "Inste");
			entity.Property<string>((Expression<Func<Inste, string>>)((Inste e) => e.Date)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Inste, int>>)((Inste e) => e.Id)).ValueGeneratedOnAdd(), "id");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<Inste, string>>)((Inste e) => e.KalaCode)).HasMaxLength(20).IsUnicode(false), true);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Inste, string>>)((Inste e) => e.KalaName)).HasMaxLength(50), "KalaNAme");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Inste, decimal?>>)((Inste e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Inste, decimal?>>)((Inste e) => e.ShopCode)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Inste, string>>)((Inste e) => e.ShopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Inste, decimal?>>)((Inste e) => e.Store)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Inste, string>>)((Inste e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<InsteadView>((Action<EntityTypeBuilder<InsteadView>>)delegate(EntityTypeBuilder<InsteadView> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<InsteadView>(entity.HasNoKey(), "InsteadView");
			entity.Property<string>((Expression<Func<InsteadView, string>>)((InsteadView e) => e.Date)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<InsteadView, int>>)((InsteadView e) => e.Id)).ValueGeneratedOnAdd(), "id");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<InsteadView, string>>)((InsteadView e) => e.KalaCode)).HasMaxLength(20).IsUnicode(false), true);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<InsteadView, string>>)((InsteadView e) => e.KalaName)).HasMaxLength(50), "KalaNAme");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<InsteadView, decimal?>>)((InsteadView e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<InsteadView, decimal?>>)((InsteadView e) => e.ShopCode)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<InsteadView, string>>)((InsteadView e) => e.ShopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<InsteadView, decimal?>>)((InsteadView e) => e.Store)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<InsteadView, string>>)((InsteadView e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<KalaPart>((Action<EntityTypeBuilder<KalaPart>>)delegate(EntityTypeBuilder<KalaPart> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<KalaPart>(entity.HasNoKey(), "KalaPart");
			entity.Property<string>((Expression<Func<KalaPart, string>>)((KalaPart e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<KalaPart, long>>)((KalaPart e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<KalaPart, decimal?>>)((KalaPart e) => e.Tedad)), "decimal(9, 2)");
		});
		modelBuilder.Entity<Karpar>((Action<EntityTypeBuilder<Karpar>>)delegate(EntityTypeBuilder<Karpar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Karpar>(entity.HasNoKey(), "KARPAR");
			entity.HasIndex((Expression<Func<Karpar, object>>)((Karpar e) => e.Code), "IX_KARPAR");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Karpar, int>>)((Karpar e) => e.Code)), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.Family)).HasMaxLength(18), "FAMILY");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<Karpar, long>>)((Karpar e) => e.IdKa)).ValueGeneratedOnAdd(), "ID_Ka");
			RelationalPropertyBuilderExtensions.HasColumnType<byte[]>(entity.Property<byte[]>((Expression<Func<Karpar, byte[]>>)((Karpar e) => e.ImageF)), "image");
			RelationalPropertyBuilderExtensions.HasColumnType<byte[]>(entity.Property<byte[]>((Expression<Func<Karpar, byte[]>>)((Karpar e) => e.ImageK)), "image");
			RelationalPropertyBuilderExtensions.HasColumnType<byte[]>(entity.Property<byte[]>((Expression<Func<Karpar, byte[]>>)((Karpar e) => e.ImageS)), "image");
			entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.MashinNo)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.MashinNoe)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Karpar, decimal?>>)((Karpar e) => e.MashinVazn)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.Mobile)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.Name)).HasMaxLength(12), "NAME");
			entity.Property<string>((Expression<Func<Karpar, string>>)((Karpar e) => e.SharhK)).HasMaxLength(150);
		});
		modelBuilder.Entity<Material>((Action<EntityTypeBuilder<Material>>)delegate(EntityTypeBuilder<Material> entity)
		{
			entity.HasKey((Expression<Func<Material, object>>)((Material e) => new { e.Code, e.Store }));
			RelationalEntityTypeBuilderExtensions.ToTable<Material>(entity, "Material");
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.AvePrice)), "Ave_Price");
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.CodeVahedM)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Estegrar)).HasMaxLength(22), "([dbo].[KalaLocAll]([Code],[Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.Fcode)), "FCode");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.Fcost)), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.FieldMovaghat)), "decimal(5, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.FirstCnt)), "First_Cnt");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Gcode)).HasMaxLength(3), "([dbo].[Gcode1]([Code]))", (bool?)false), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.GcodeName)).HasMaxLength(50), "GCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Gzcode)).HasMaxLength(3), "([dbo].[Gcode2]([Code]))", (bool?)false), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.GzcodeName)).HasMaxLength(70), "GZCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Gzzcode)).HasMaxLength(4), "([dbo].[Gcode3]([Code]))", (bool?)false), "GZZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.GzzcodeName)).HasMaxLength(70), "GZZCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Hdate)).HasMaxLength(10), "HDate");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.HdocNo)), "HDoc_No");
			entity.Property<long>((Expression<Func<Material, long>>)((Material e) => e.IdMat)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.InPrice)), "In_Price");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.KalaName1)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Kind)).HasMaxLength(20), "([dbo].[KindKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<int?>(entity.Property<int?>((Expression<Func<Material, int?>>)((Material e) => e.Kind1)), "([dbo].[KindKala1]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Material, short?>>)((Material e) => e.KolH)), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.LastPrice)), "Last_Price");
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Loc)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Loc2)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Loc3)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Loc4)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.MaxQuan)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Material, short?>>)((Material e) => e.MoeenH)), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.OrdPoint)), "Ord_Point");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.OrdQuan)), "Ord_Quan");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.PriceHaraji)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.PriceOmdeh)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.Quan3)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.Quan3In)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.Quan3Out)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Material, decimal?>>)((Material e) => e.QuanPish)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.Rdate)).HasMaxLength(10), "RDate");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.RdocNo)), "RDoc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.SPrint)), "S_Print");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.SecondCnt)), "Second_Cnt");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.SelPrice)), "Sel_Price");
			entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.SelectCode)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Material, int?>>)((Material e) => e.SerialCnt)), "Serial_Cnt");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Material, int?>>)((Material e) => e.Tafsili1H)), "(null)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Material, int?>>)((Material e) => e.Tafsili2H)), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.TechNoM)).HasMaxLength(25), "Tech_NoM");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Material, double?>>)((Material e) => e.ThirdCnt)), "Third_Cnt");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Material, string>>)((Material e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<MaterialTemp>((Action<EntityTypeBuilder<MaterialTemp>>)delegate(EntityTypeBuilder<MaterialTemp> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<MaterialTemp>(entity.HasNoKey(), "MaterialTemp");
			entity.Property<string>((Expression<Func<MaterialTemp, string>>)((MaterialTemp e) => e.Code)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Cost)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Fcost)), "decimal(18, 0)"), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Fquan)), "decimal(9, 2)"), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.InCost)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<MaterialTemp, string>>)((MaterialTemp e) => e.KalaName)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.OutCost)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Qin)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Qout)), "decimal(9, 2)"), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<MaterialTemp, decimal?>>)((MaterialTemp e) => e.Quan)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<MaterialTemp, string>>)((MaterialTemp e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Order1>((Action<EntityTypeBuilder<Order1>>)delegate(EntityTypeBuilder<Order1> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<Order1, object>>)((Order1 e) => e.Id)), "PK_Order");
			RelationalEntityTypeBuilderExtensions.ToTable<Order1>(entity, "Order1");
			entity.HasIndex((Expression<Func<Order1, object>>)((Order1 e) => e.OrderId), "IX_Order");
			entity.HasIndex((Expression<Func<Order1, object>>)((Order1 e) => e.OrderId), "IX_Order_1").IsDescending(Array.Empty<bool>());
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Order1, int>>)((Order1 e) => e.Id)), "id");
			entity.Property<string>((Expression<Func<Order1, string>>)((Order1 e) => e.Date)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<Order1, string>>)((Order1 e) => e.KalaCode)).HasMaxLength(20).IsUnicode(false), true);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Order1, string>>)((Order1 e) => e.KalaName)).HasMaxLength(70), "KalaNAme");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<double?>(entity.Property<double?>((Expression<Func<Order1, double?>>)((Order1 e) => e.KolPrice)), "([Count] * [price])", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Order1, decimal?>>)((Order1 e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Order1, decimal?>>)((Order1 e) => e.ShopCode)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Order1, string>>)((Order1 e) => e.ShopName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Order1, decimal?>>)((Order1 e) => e.Store)), "numeric(18, 0)");
			entity.Property<string>((Expression<Func<Order1, string>>)((Order1 e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<OrderBuy>((Action<EntityTypeBuilder<OrderBuy>>)delegate(EntityTypeBuilder<OrderBuy> entity)
		{
			entity.HasKey((Expression<Func<OrderBuy, object>>)((OrderBuy e) => e.IdnumberO));
			RelationalEntityTypeBuilderExtensions.ToTable<OrderBuy>(entity, "OrderBuy");
			entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.CodeVahed)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<OrderBuy, int?>>)((OrderBuy e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<OrderBuy, int?>>)((OrderBuy e) => e.DocNoOld)), "Doc_NoOld");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<OrderBuy, short?>>)((OrderBuy e) => e.Fcode)), "FCode");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<OrderBuy, short?>>)((OrderBuy e) => e.Gcode)), "GCode");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<OrderBuy, bool?>>)((OrderBuy e) => e.MClose)), "M_Close");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<OrderBuy, short?>>)((OrderBuy e) => e.Modat)), "(0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.NameStore)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<OrderBuy, decimal?>>)((OrderBuy e) => e.Quan)), "decimal(18, 4)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<OrderBuy, decimal?>>)((OrderBuy e) => e.Quan2)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<OrderBuy, decimal?>>)((OrderBuy e) => e.Quan3)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.SefareshNumber)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.SharhOrder)).HasMaxLength(70);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<OrderBuy, int?>>)((OrderBuy e) => e.ShopCode)), "Shop_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<OrderBuy, string>>)((OrderBuy e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<Output>((Action<EntityTypeBuilder<Output>>)delegate(EntityTypeBuilder<Output> entity)
		{
			entity.HasKey((Expression<Func<Output, object>>)((Output e) => e.IdNumber));
			RelationalEntityTypeBuilderExtensions.ToTable<Output>(entity, "OUTPUT");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Address)).HasMaxLength(70), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ArzNoe)).HasMaxLength(15), "Arz_Noe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.ArzP)), "decimal(9, 2)"), "Arz_P");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.ArzT)), "decimal(9, 0)"), "Arz_T");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.Auxi)), "AUXI");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.BarCodeO)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.CodeBarBari)), "(null)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.CodeCity)), "(null)");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.CodeEnhesariF)).HasMaxLength(70);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.CodeEnhesariO)).HasMaxLength(70);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.CodeOstan)), "(null)");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ConfirmationReferenceId)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.CostKomaki)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.DarsadBazar)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.DarsadDis)), "(0)");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Daryaft)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.DateEngheza)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.DateSarResid)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.DateSarResidFactor)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Discount)), "DISCOUNT");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.Discount2)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Output, int>>)((Output e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Output, long?>>)((Output e) => e.DocNoVaset)), "Doc_NoVaset");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Output, bool?>>)((Output e) => e.ErsalSanadHf)), "ErsalSanadHF");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.FactorC)), "Factor_C");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.FactorDat)).HasMaxLength(10), "FACTOR_DAT");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.FactorNo)), "FACTOR_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.FactorP)), "Factor_P");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.FactorQ)), "Factor_Q");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Gcode)).HasMaxLength(50), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Gzcode)).HasMaxLength(50), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Gzzcode)).HasMaxLength(50), "GZZCode");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<byte?>(entity.Property<byte?>((Expression<Func<Output, byte?>>)((Output e) => e.HamZamanO)), "(0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.HavalehName)).HasMaxLength(30), "([dbo].[HavalehName]([Kind]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.KarbarUpO)), "KarbarUp_O");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Output, bool?>>)((Output e) => e.MCloseM)), "M_CloseM");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Output, bool?>>)((Output e) => e.MCloseR)), "M_CloseR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.MaintCode)).HasMaxLength(10), "MAINT_CODE");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Mogeat)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Moshakhaset1)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Moshakhaset2)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Moshakhaset3)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Moshakhaset4)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.NewCost)), "NEW_COST");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.OldCost)), "decimal(18, 0)"), "Old_Cost");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.OutCodeVahed)).HasMaxLength(15), "(null)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.OutQuan)), "OUT_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.PishNo)), "PISH_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.PriceKomaki)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.Project)), "PROJECT");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ProjectName)).HasMaxLength(30), "([dbo].[NameProject]([project]))", (bool?)false);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ProjectName2)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.Quality)), "QUALITY");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Quan2)), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.RegDate)).HasMaxLength(10), "REG_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ReqDate)).HasMaxLength(10), "REQ_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.ReqNo)), "REQ_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.ReqQuan)), "REQ_QUAN");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Rial)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Output, byte?>>)((Output e) => e.Sapre3)), "SAPRE3");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.Sayer)), "decimal(18, 0)"), "SAYER");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.SefareshNo)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Output, int>>)((Output e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Output, double?>>)((Output e) => e.Shahr)), "SHAHR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Sharh)).HasMaxLength(200), "SHARH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Output, int?>>)((Output e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Output, int>>)((Output e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Taxid)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.TimeForoosh)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Output, decimal?>>)((Output e) => e.Transport)), "decimal(18, 0)"), "TRANSPORT");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.Type)), "TYPE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Output, short?>>)((Output e) => e.Univ)), "UNIV");
			entity.Property<string>((Expression<Func<Output, string>>)((Output e) => e.Zaman)).HasMaxLength(15);
		});
		modelBuilder.Entity<Part>((Action<EntityTypeBuilder<Part>>)delegate(EntityTypeBuilder<Part> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Part>(entity.HasNoKey(), "PART");
			entity.Property<string>((Expression<Func<Part, string>>)((Part e) => e.CodeMarkaz)).HasMaxLength(11);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Part, string>>)((Part e) => e.CodeVahed)).HasMaxLength(50), "(null)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Part, double?>>)((Part e) => e.Darsad)), "(0)");
			entity.Property<string>((Expression<Func<Part, string>>)((Part e) => e.Dis)).HasMaxLength(100);
			entity.Property<int>((Expression<Func<Part, int>>)((Part e) => e.Id)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Part, int?>>)((Part e) => e.Part1)), "Part");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Part, int?>>)((Part e) => e.SeleP)), "Sele_P");
			entity.Property<string>((Expression<Func<Part, string>>)((Part e) => e.SharhP)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Part, short?>>)((Part e) => e.Sw)), "SW");
			entity.Property<string>((Expression<Func<Part, string>>)((Part e) => e.Users)).HasMaxLength(250);
		});
		modelBuilder.Entity<PishFactor>((Action<EntityTypeBuilder<PishFactor>>)delegate(EntityTypeBuilder<PishFactor> entity)
		{
			entity.HasKey((Expression<Func<PishFactor, object>>)((PishFactor e) => e.Idp));
			RelationalEntityTypeBuilderExtensions.ToTable<PishFactor>(entity, "Pish_Factor");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<PishFactor, long>>)((PishFactor e) => e.Idp)), "IDP");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.ArzNoe)).HasMaxLength(15), "Arz_Noe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.ArzP)), "decimal(9, 2)"), "Arz_P");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.ArzT)), "decimal(9, 0)"), "Arz_T");
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.DateErsalBar)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.DateMojavez)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.DateSakht)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.DateTaeeidHesabdari)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.DisCount)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.DocNo1)), "Doc_NO1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.DocNoOld)), "Doc_NoOld");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Fcode)).HasMaxLength(7), "FCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.HdocNo)), "HDoc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<PishFactor, double?>>)((PishFactor e) => e.Hhquan)), "(0)"), "HHQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<PishFactor, double?>>)((PishFactor e) => e.Hquan)), "(0)"), "HQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Hquan2)), "decimal(9, 2)"), "HQuan2");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.KarbarInsP)), "KarbarIns_P");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.KarbarUpP)), "KarbarUp_P");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<PishFactor, bool?>>)((PishFactor e) => e.MClose)), "M_Close");
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.PishCodeVahed)).HasMaxLength(12);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.PriceVazn)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Quan2)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.RdocNo)), "RDoc_NO");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Remain)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.RemainRiyali)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.SabteDateSakht)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.SabteDateTolid)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Sayer)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.Seq)), "seq");
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Serial)).HasMaxLength(25);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<PishFactor, int?>>)((PishFactor e) => e.ShopCode)), "shop_Code");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Specific)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.StoreName)).HasMaxLength(50), "([dbo].[storeName]([store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.Tcode)).HasMaxLength(3), "TCode");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Training)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<PishFactor, decimal?>>)((PishFactor e) => e.Transport)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
			entity.Property<string>((Expression<Func<PishFactor, string>>)((PishFactor e) => e.ZamanP)).HasMaxLength(15);
		});
		modelBuilder.Entity<Project>((Action<EntityTypeBuilder<Project>>)delegate(EntityTypeBuilder<Project> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Project>(entity.HasNoKey(), "PROJECT");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Project, double?>>)((Project e) => e.Code)), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Project, string>>)((Project e) => e.Dis)).HasMaxLength(30), "DIS");
		});
		modelBuilder.Entity<Request>((Action<EntityTypeBuilder<Request>>)delegate(EntityTypeBuilder<Request> entity)
		{
			entity.HasKey((Expression<Func<Request, object>>)((Request e) => e.IdNumber));
			RelationalEntityTypeBuilderExtensions.ToTable<Request>(entity, "REQUEST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Code)).HasMaxLength(20), "CODE");
			entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.CodeMahsool)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Codevahed)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Cost)), "(0)");
			entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.DateTas)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.Discount)), "DISCOUNT");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.DocNoOld)), "Doc_NoOld");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Fcode)), "FCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Gcode)), "GCODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.HdocNo)), "HDOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Kalaname)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false), "KALANAME");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Request, byte?>>)((Request e) => e.Kind)), "kind");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Request, short?>>)((Request e) => e.Kol)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<bool>(entity.Property<bool>((Expression<Func<Request, bool>>)((Request e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.MandehPishFactor)), "decimal(18, 3)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Request, short?>>)((Request e) => e.Moeen)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.MojodiStore)), "decimal(18, 3)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Namestore)).HasMaxLength(50), "([DBO].[STORENAME]([STORE]))", (bool?)false), "NAMESTORE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.PersonCodeFk)), "PersonCode_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.PishNoR)), "Pish_NoR");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Price)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Quan)), "QUAN");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.Quan2)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.Quan3)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.QuanBeforeTaeid)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Request, decimal?>>)((Request e) => e.QuanTaeid)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.RcodeVahed)).HasMaxLength(15), "RCodeVahed");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.RdocNo)), "RDOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.RecQuan)), "Rec_quan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Sayer)), "SAYER");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.SendQuan)), "Send_Quan");
			entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Serial)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Sharh)).HasMaxLength(20), "SHARH");
			entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.SharhReq)).HasMaxLength(150);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.ShopCodeR)), "Shop_CodeR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Specific)).HasMaxLength(50), "SPECIFIC");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.Tafsili1)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Request, int?>>)((Request e) => e.Tafsili2)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Request, double?>>)((Request e) => e.Transport)), "TRANSPORT");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Request, string>>)((Request e) => e.Unitname)).HasMaxLength(20), "([dbo].[unit1]([code]))", (bool?)false), "UNITName");
		});
		modelBuilder.Entity<RequestKala>((Action<EntityTypeBuilder<RequestKala>>)delegate(EntityTypeBuilder<RequestKala> entity)
		{
			RelationalKeyBuilderExtensions.HasName(entity.HasKey((Expression<Func<RequestKala, object>>)((RequestKala e) => e.IdR)), "PK_REQUESTKala");
			RelationalEntityTypeBuilderExtensions.ToTable<RequestKala>(entity, "requestKala");
			entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.DateTahvil)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.DateTas)).HasMaxLength(10), "dateTas");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.DocNoOld)), "Doc_NoOld");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.HdocNo)), "HDoc_No");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.KarbarInsReq)), "KarbarIns_Req");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.KarbarUpReq)), "KarbarUp_Req");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<RequestKala, bool?>>)((RequestKala e) => e.MClose)), "M_Close");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.Part)), "part");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<RequestKala, int?>>)((RequestKala e) => e.PersonCodeFk)), "PersonCode_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<RequestKala, decimal?>>)((RequestKala e) => e.Quan2Rk)), "decimal(9, 2)"), "Quan2RK");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<RequestKala, decimal?>>)((RequestKala e) => e.Quan3Rk)), "decimal(9, 2)"), "Quan3RK");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<RequestKala, decimal?>>)((RequestKala e) => e.QuanBeforeTaeid)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<RequestKala, decimal?>>)((RequestKala e) => e.QuanTaeid)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<RequestKala, double?>>)((RequestKala e) => e.RdocNo)), "RDoc_No");
			entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.Sharh)).HasMaxLength(255);
			entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.Specific)).HasMaxLength(255);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<RequestKala, string>>)((RequestKala e) => e.Unitname)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<Requestofstore>((Action<EntityTypeBuilder<Requestofstore>>)delegate(EntityTypeBuilder<Requestofstore> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Requestofstore>(entity.HasNoKey(), "REQUESTOFSTORE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Requestofstore, int?>>)((Requestofstore e) => e.Count)), "COUNT");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Requestofstore, int?>>)((Requestofstore e) => e.Counter)), "COUNTER");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Countername)).HasMaxLength(50), "COUNTERNAME");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Date)).HasMaxLength(10), "DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Etebar)).HasMaxLength(10), "ETEBAR");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Requestofstore, int?>>)((Requestofstore e) => e.Id)), "id");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Kalacode)).HasMaxLength(20), "KALACODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Kalaname)).HasMaxLength(200), "([dbo].[namekala]([kalacode]))", (bool?)false), "KALANAME");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.NameStore)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Requestofstore, decimal?>>)((Requestofstore e) => e.OrderId)), "numeric(18, 0)"), "OrderID");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Requestofstore, decimal?>>)((Requestofstore e) => e.Reqid)), "numeric(18, 0)"), "REQID");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Reqname)).HasMaxLength(30), "REQNAME");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Requestofstore, string>>)((Requestofstore e) => e.Spacification)).HasMaxLength(50), "SPACIFICATION");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Requestofstore, int?>>)((Requestofstore e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<Return>((Action<EntityTypeBuilder<Return>>)delegate(EntityTypeBuilder<Return> entity)
		{
			entity.HasKey((Expression<Func<Return, object>>)((Return e) => new { e.DocNo, e.Seq, e.Store }));
			RelationalEntityTypeBuilderExtensions.ToTable<Return>(entity, "Return");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Return, int>>)((Return e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.BarCodeR)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.CheckR)).HasMaxLength(5);
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.CodeEnhesariR)).HasMaxLength(70);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.CodeEnhesariRf)).HasMaxLength(70), "CodeEnhesariRF");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.CostDateEngheza)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.DateEngheza)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.Discount2)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Return, bool?>>)((Return e) => e.ErsalSanadRf)), "ErsalSanadRF");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.FacTorP)), "FacTor_P");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.FactorC)), "Factor_C");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.FactorDatR)).HasMaxLength(10), "Factor_DatR");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Return, int?>>)((Return e) => e.FactorNoR)), "Factor_NoR");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.FactorQ)), "Factor_Q");
			entity.Property<long>((Expression<Func<Return, long>>)((Return e) => e.IdNumber)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.KalaName)).HasMaxLength(200), "([dbo].[Namekala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Return, int?>>)((Return e) => e.KarbarupR)), "Karbarup_R");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.Loc)).HasMaxLength(22), "([dbo].[KalaLocAll]([Code],[Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Return, short?>>)((Return e) => e.MClose)), "M_Close");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Return, bool?>>)((Return e) => e.MCloseM)), "M_CloseM");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Return, bool?>>)((Return e) => e.MCloseR)), "M_CloseR");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Return, int?>>)((Return e) => e.MaintCode)), "Maint_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.NewCost)), "New_Cost");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.OldCost)), "decimal(18, 0)"), "Old_Cost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.OutQuan)), "Out_Quan");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.PartName)).HasMaxLength(30), "([dbo].[NamePart]([Part]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.PersonName)).HasMaxLength(50), "([dbo].[PersoNName]([PersonCode]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.ProjectName)).HasMaxLength(30), "([dbo].[NameProject]([Project]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.ReCodeVahed)).HasMaxLength(15), "(null)");
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.Reason)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.RegDate)).HasMaxLength(10), "Reg_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.ReqQuan)), "Req_Quan");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Return, int?>>)((Return e) => e.RetDocNo)), "Ret_DocNo");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<Return, double?>>)((Return e) => e.Rial)), "(0)");
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.Serial)).HasMaxLength(25);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.Shahr)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Return, int?>>)((Return e) => e.ShopCode)), "Shop_Code");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.SourceName)).HasMaxLength(30), "([dbo].[NameTamin]([Source]))", (bool?)false);
			entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.SpecificR)).HasMaxLength(150);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Return, decimal?>>)((Return e) => e.Training)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<Return, string>>)((Return e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<ReturnBuy>((Action<EntityTypeBuilder<ReturnBuy>>)delegate(EntityTypeBuilder<ReturnBuy> entity)
		{
			entity.HasKey((Expression<Func<ReturnBuy, object>>)((ReturnBuy e) => e.IdNumber));
			RelationalEntityTypeBuilderExtensions.ToTable<ReturnBuy>(entity, "ReturnBuy");
			entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.BarCodeI)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.BuyNo)), "BUY_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.BuyerCode)), "BUYER_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.BuyerName)).HasMaxLength(50), "([dbo].[KarParName]([Buyer_Code]))", (bool?)false), "BUYER_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.Code)).HasMaxLength(20), "CODE");
			entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.CodeEnhesariRe)).HasMaxLength(70);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.ConfQuan)), "decimal(18, 3)"), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.Cost)), "decimal(18, 0)"), "COST");
			entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.DateEngheza)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.DisCountI)), "decimal(9, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ReturnBuy, int>>)((ReturnBuy e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<ReturnBuy, long?>>)((ReturnBuy e) => e.DocNoVaset)), "Doc_NoVaset");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.Gzcode)).HasMaxLength(15), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.HamlPriceI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.InCodeVahed)).HasMaxLength(15), "(null)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.KalaName)).HasMaxLength(200), "([dbo].[NameKala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.KarbarRe)), "Karbar_Re");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.KarbarupRe)), "Karbarup_Re");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.Loc)).HasMaxLength(22), "([dbo].[KalaLocAll]([Code],[Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<ReturnBuy, short?>>)((ReturnBuy e) => e.MClose)), "(0)"), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<ReturnBuy, bool?>>)((ReturnBuy e) => e.MCloseM)), "M_CloseM");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<ReturnBuy, bool?>>)((ReturnBuy e) => e.MCloseR)), "M_CloseR");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<ReturnBuy, short?>>)((ReturnBuy e) => e.Mored)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.OrderNo)), "ORDER_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.Price)), "decimal(18, 4)"), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.Quan2)), "decimal(9, 2)"), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.QuanKomaki)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ReturnBuy, int>>)((ReturnBuy e) => e.ResidNo)), "Resid_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.Sanad)), "SANAD");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ReturnBuy, int>>)((ReturnBuy e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.ShahrI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.Sharh)).HasMaxLength(30), "SHARH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ReturnBuy, int?>>)((ReturnBuy e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.ShopName)).HasMaxLength(140), "([dbo].[ShopNameKharid]([Shop_Code]))", (bool?)false), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.SourceName)).HasMaxLength(30), "([dbo].[NameTamin]([Source]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ReturnBuy, int>>)((ReturnBuy e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.StoreName)).HasMaxLength(50), "([dbo].[StoreName]([Store]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ReturnBuy, decimal?>>)((ReturnBuy e) => e.TrainingI)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<ReturnBuy, string>>)((ReturnBuy e) => e.UnitName2)).HasMaxLength(20), "([dbo].[Uni2]([Code]))", (bool?)false), "unitName2");
		});
		modelBuilder.Entity<Returnold1>((Action<EntityTypeBuilder<Returnold1>>)delegate(EntityTypeBuilder<Returnold1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Returnold1>(entity.HasNoKey(), "RETURNOld1");
			entity.Property<string>((Expression<Func<Returnold1, string>>)((Returnold1 e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Returnold1, string>>)((Returnold1 e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Returnold1, int?>>)((Returnold1 e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Returnold1, short?>>)((Returnold1 e) => e.MClose)), "M_Close");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Returnold1, string>>)((Returnold1 e) => e.MaintCode)).HasMaxLength(10), "Maint_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Returnold1, double?>>)((Returnold1 e) => e.NewCost)), "New_Cost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Returnold1, double?>>)((Returnold1 e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<Returnold1, string>>)((Returnold1 e) => e.Reason)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Returnold1, string>>)((Returnold1 e) => e.RegDate)).HasMaxLength(10), "Reg_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Returnold1, int?>>)((Returnold1 e) => e.ReqQuan)), "Req_Quan");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Returnold1, int?>>)((Returnold1 e) => e.RetDocNo)), "Ret_DocNo");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Returnold1, int?>>)((Returnold1 e) => e.ShopCode)), "Shop_Code");
		});
		modelBuilder.Entity<Score>((Action<EntityTypeBuilder<Score>>)delegate(EntityTypeBuilder<Score> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Score>(entity.HasNoKey(), "Score");
			entity.Property<string>((Expression<Func<Score, string>>)((Score e) => e.Date)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<Score, string>>)((Score e) => e.Discryption)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<Score, long>>)((Score e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<Score, long>>)((Score e) => e.ShopCode)), "Shop_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Score, string>>)((Score e) => e.ShopName)).HasMaxLength(100), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Score, decimal?>>)((Score e) => e.Used)), "decimal(19, 0)");
		});
		modelBuilder.Entity<Serial>((Action<EntityTypeBuilder<Serial>>)delegate(EntityTypeBuilder<Serial> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Serial>(entity.HasNoKey(), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.DateExp)).HasMaxLength(10), "Date_Exp");
			entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.Dis)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Serial, int?>>)((Serial e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.KalaName)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Serial, byte?>>)((Serial e) => e.Kind)), "KIND");
			entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.Noe)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.QrCodeS)).HasMaxLength(1000);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Serial, string>>)((Serial e) => e.Serial1)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Serial, int?>>)((Serial e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<Sheet1>((Action<EntityTypeBuilder<Sheet1>>)delegate(EntityTypeBuilder<Sheet1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Sheet1>(entity.HasNoKey(), "Sheet1$");
			entity.Property<string>((Expression<Func<Sheet1, string>>)((Sheet1 e) => e.NameCity)).HasMaxLength(255);
			entity.Property<string>((Expression<Func<Sheet1, string>>)((Sheet1 e) => e.NameOstan)).HasMaxLength(255);
		});
		modelBuilder.Entity<Shop>((Action<EntityTypeBuilder<Shop>>)delegate(EntityTypeBuilder<Shop> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Shop>(entity, "SHOP");
			entity.HasIndex((Expression<Func<Shop, object>>)((Shop e) => e.ShopCode), "IX_SHOP");
			entity.HasIndex((Expression<Func<Shop, object>>)((Shop e) => e.ShopCode), "IX_SHOP_1").IsDescending(Array.Empty<bool>());
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Shop, int>>)((Shop e) => e.Id)), "id");
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Address)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Address2)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Shop, long?>>)((Shop e) => e.CityId)), "CityID");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.CommNo)).HasMaxLength(14), "Comm_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Shop, int?>>)((Shop e) => e.CredDay)), "Cred_Day");
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Email)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Family)).HasMaxLength(18);
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Fax)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Mobile)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.Name)).HasMaxLength(12);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Shop, int?>>)((Shop e) => e.PersonCode)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Shop, long?>>)((Shop e) => e.ProvinceId)), "ProvinceID");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Shop, int?>>)((Shop e) => e.ShopCode)), "Shop_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Shop, string>>)((Shop e) => e.ShopName)).HasMaxLength(30), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Shop, short?>>)((Shop e) => e.Type)), "(0)");
		});
		modelBuilder.Entity<ShopKharid>((Action<EntityTypeBuilder<ShopKharid>>)delegate(EntityTypeBuilder<ShopKharid> entity)
		{
			entity.HasKey((Expression<Func<ShopKharid, object>>)((ShopKharid e) => e.ShopCode));
			RelationalEntityTypeBuilderExtensions.ToTable<ShopKharid>(entity, "ShopKharid");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ShopKharid, int>>)((ShopKharid e) => e.ShopCode)).ValueGeneratedNever(), "Shop_Code");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Address)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Address2)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.BankName)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Baratgir)).HasMaxLength(35);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<ShopKharid, double?>>)((ShopKharid e) => e.BedDoreh)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<ShopKharid, double?>>)((ShopKharid e) => e.BesDoreh)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<ShopKharid, long?>>)((ShopKharid e) => e.CityId)), "CityID");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.CodeHesab)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.CodeShobeh)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.CommNo)).HasMaxLength(14), "Comm_No");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ShopKharid, short?>>)((ShopKharid e) => e.CredDay)), "Cred_Day");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ShopKharid, decimal?>>)((ShopKharid e) => e.DarSadDis)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Email)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Family)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Fax)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Foroosh)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.HesabName)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.HesabNo)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.HesabNoe)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Hesabdar)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Karbar)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Kharid)).HasMaxLength(35);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<ShopKharid, short?>>)((ShopKharid e) => e.KolS)), "(0)");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Massool)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Mobile)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<ShopKharid, short?>>)((ShopKharid e) => e.MoeenS)), "(0)");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Name)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<ShopKharid, int?>>)((ShopKharid e) => e.PersonCode)), "(0)");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Posti)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<ShopKharid, long?>>)((ShopKharid e) => e.ProvinceId)), "ProvinceID");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Rabet)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.SabtNo)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Shenaseh)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.ShopName)).HasMaxLength(100), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<ShopKharid, int?>>)((ShopKharid e) => e.Tafsili1S)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<ShopKharid, int?>>)((ShopKharid e) => e.Tafsili2S)), "(0)");
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TavalodDate)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TelBank)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TelMabdae)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TelMagsad)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TelMasool)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.TelRabet)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.Users)).HasMaxLength(250);
			entity.Property<string>((Expression<Func<ShopKharid, string>>)((ShopKharid e) => e.ValidDate)).HasMaxLength(10);
		});
		modelBuilder.Entity<Store>((Action<EntityTypeBuilder<Store>>)delegate(EntityTypeBuilder<Store> entity)
		{
			entity.HasKey((Expression<Func<Store, object>>)((Store e) => e.Store1));
			RelationalEntityTypeBuilderExtensions.ToTable<Store>(entity, "STORES");
			entity.HasIndex((Expression<Func<Store, object>>)((Store e) => e.Store1), "IX_STORES").IsDescending(Array.Empty<bool>());
			entity.HasIndex((Expression<Func<Store, object>>)((Store e) => e.Store1), "IX_STORES_1");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(RelationalPropertyBuilderExtensions.HasComment<int>(entity.Property<int>((Expression<Func<Store, int>>)((Store e) => e.Store1)).ValueGeneratedNever(), "شماره انبار"), "Store");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Auxi)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Cost)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.DayCount1)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.DayCount2)), "(0)");
			entity.Property<string>((Expression<Func<Store, string>>)((Store e) => e.Dis)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<bool?>(entity.Property<bool?>((Expression<Func<Store, bool?>>)((Store e) => e.EditPishTaeeid)), "(1)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Fcost)), "numeric(18, 0)"), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Store, string>>)((Store e) => e.FormNo)).HasMaxLength(50), "Form_No");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Fquan)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.InCost)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.InputHavaleh)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.InputReq1)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.InputReq2)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.InputResid)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.InputVahed2)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.KolBkh)), "KolBKh");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.KolF)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.MaintCode)), "numeric(18, 0)"), "Maint_Code");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.MaxEtebar)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.MoeenBkh)), "MoeenBKh");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.MoeenF)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.OrderNo)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.OutCost)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Part)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Part2)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<Store, bool?>>)((Store e) => e.PishFactorIsok)), "Pish_FactorISOK");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<byte?>(entity.Property<byte?>((Expression<Func<Store, byte?>>)((Store e) => e.Pishfactor)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Qin)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Qout)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Quan)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Quan2)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.SerialHavaleh)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.SerialLen)), "(0)");
			entity.Property<string>((Expression<Func<Store, string>>)((Store e) => e.StoreCodeVahed)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.StoreKind)), "numeric(18, 0)"), "Store_Kind");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Store, int?>>)((Store e) => e.Tafsili1Bkh)), "Tafsili1BKh");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Store, int?>>)((Store e) => e.Tafsili1F)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Store, int?>>)((Store e) => e.Tafsili2Bkh)), "Tafsili2BKh");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Store, int?>>)((Store e) => e.Tafsili2F)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Store, decimal?>>)((Store e) => e.Univ)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<Store, short?>>)((Store e) => e.Vahed2)), "(0)");
		});
		modelBuilder.Entity<StoreSpec>((Action<EntityTypeBuilder<StoreSpec>>)delegate(EntityTypeBuilder<StoreSpec> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<StoreSpec>(entity.HasNoKey(), "StoreSpec");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Account)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Address)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Bank)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Branch)).HasMaxLength(40);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.City)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Code)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.CodeVahedDis)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.CodeVahedSayer)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.CodeVahedTrans)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.ComPort)).HasMaxLength(8);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<StoreSpec, decimal?>>)((StoreSpec e) => e.DarsadSood)), "decimal(9, 3)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<StoreSpec, decimal?>>)((StoreSpec e) => e.DarsadTakhfif)), "decimal(9, 1)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.DataBaseAcc)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.DataBaseAmval)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.DataBaseStore)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Ebarat1)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Ebarat2)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Fax)).HasMaxLength(25);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<byte?>(entity.Property<byte?>((Expression<Func<StoreSpec, byte?>>)((StoreSpec e) => e.Havaleh)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.HesabNo)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<byte[]>(entity.Property<byte[]>((Expression<Func<StoreSpec, byte[]>>)((StoreSpec e) => e.ImageS)), "image");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.KalaCode)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.KalaDis)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol1)), "kol1");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol1Kh)), "Kol1KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol2Kh)), "Kol2KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol3Kh)), "Kol3KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol4)), "(0)"), "KOl4");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol4Kh)), "Kol4KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Kol5)), "(0)"), "KOl5");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.KolB)), "KOlB");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.KolHazinehB)), "KOlHazinehB");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Markaz)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen1Kh)), "Moeen1KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen2Kh)), "Moeen2KH");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen3Kh)), "Moeen3KH");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen4)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen4Kh)), "Moeen4KH");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Moeen5)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Mojoodi)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Multistore)), "MULTISTORE");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Ostan)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Password)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Posti)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.Project)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.SabtNo)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.SerialDate)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.SerialName1)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.SerialName2)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<StoreSpec, short?>>)((StoreSpec e) => e.SerialSanad)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Server)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Sharh)).HasMaxLength(2000);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Shenaseh)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.ShenasehMostagim)).HasMaxLength(8);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.ShenasehMotamed)).HasMaxLength(8);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil11)), "tafsil11");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil11Kh)), "Tafsil11KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil12Kh)), "Tafsil12KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil13Kh)), "Tafsil13KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil14Kh)), "Tafsil14KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil21)), "tafsil21");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil21Kh)), "Tafsil21KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil22Kh)), "Tafsil22KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil23Kh)), "Tafsil23KH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsil24Kh)), "Tafsil24KH");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsili14)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsili15)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsili24)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<StoreSpec, int?>>)((StoreSpec e) => e.Tafsili25)), "(0)");
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Tel)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.UserServer)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Value1)).HasMaxLength(1000);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.Value2)).HasMaxLength(1000);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.ZirGoroohName1)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<StoreSpec, string>>)((StoreSpec e) => e.ZirGoroohName2)).HasMaxLength(20);
		});
		modelBuilder.Entity<Table1>((Action<EntityTypeBuilder<Table1>>)delegate(EntityTypeBuilder<Table1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<Table1>(entity.HasNoKey(), "Table1");
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.Code)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.CodeMahsool)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.CodeMahsool2)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Table1, long?>>)((Table1 e) => e.DocNo)), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Table1, double?>>)((Table1 e) => e.FactorC)), "Factor_C");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Table1, double?>>)((Table1 e) => e.FactorP)), "Factor_P");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Table1, double?>>)((Table1 e) => e.FactorQ)), "Factor_Q");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.Gcode)).HasMaxLength(20), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<Table1, long?>>)((Table1 e) => e.Id)), "id");
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.KalaName)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Table1, double?>>)((Table1 e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.Specific)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<Table1, string>>)((Table1 e) => e.UnitName)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblAction>((Action<EntityTypeBuilder<TblAction>>)delegate(EntityTypeBuilder<TblAction> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblAction>(entity.HasNoKey(), "tbl_Action");
			entity.Property<string>((Expression<Func<TblAction, string>>)((TblAction e) => e.Name)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblAddressZamimeh>((Action<EntityTypeBuilder<TblAddressZamimeh>>)delegate(EntityTypeBuilder<TblAddressZamimeh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblAddressZamimeh>(entity.HasNoKey(), "tbl_AddressZamimeh");
			entity.Property<string>((Expression<Func<TblAddressZamimeh, string>>)((TblAddressZamimeh e) => e.Address)).HasMaxLength(200);
			entity.Property<long>((Expression<Func<TblAddressZamimeh, long>>)((TblAddressZamimeh e) => e.IdNumber)).ValueGeneratedOnAdd();
		});
		modelBuilder.Entity<TblBahaForoosh>((Action<EntityTypeBuilder<TblBahaForoosh>>)delegate(EntityTypeBuilder<TblBahaForoosh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblBahaForoosh>(entity.HasNoKey(), "tbl_BahaForoosh");
			entity.Property<string>((Expression<Func<TblBahaForoosh, string>>)((TblBahaForoosh e) => e.CodeKala)).HasMaxLength(14);
			entity.Property<int>((Expression<Func<TblBahaForoosh, int>>)((TblBahaForoosh e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblBahaForoosh, string>>)((TblBahaForoosh e) => e.Modate)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblBahaForoosh, int?>>)((TblBahaForoosh e) => e.ShopCode)), "Shop_Code");
		});
		modelBuilder.Entity<TblBarBari>((Action<EntityTypeBuilder<TblBarBari>>)delegate(EntityTypeBuilder<TblBarBari> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblBarBari>(entity.HasNoKey(), "tbl_BarBari");
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.Address)).HasMaxLength(70);
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.Family)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.Fax)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.Name)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.NameB)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblBarBari, string>>)((TblBarBari e) => e.Tel)).HasMaxLength(12);
		});
		modelBuilder.Entity<TblBudjetForoosh>((Action<EntityTypeBuilder<TblBudjetForoosh>>)delegate(EntityTypeBuilder<TblBudjetForoosh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblBudjetForoosh>(entity.HasNoKey(), "tbl_BudjetForoosh");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Aban)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.AbanFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Azar)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.AzarFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Bahman)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.BahmanFo)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<TblBudjetForoosh, string>>)((TblBudjetForoosh e) => e.Code)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Daye)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.DayeFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Esfand)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.EsfandFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Farvardin)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.FarvardinFo)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<TblBudjetForoosh, string>>)((TblBudjetForoosh e) => e.KalaName)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Khordad)), "decimal(9, 2)"), "khordad");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.KhordadFo)), "decimal(9, 2)"), "khordadFo");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Mehr)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.MehrFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Mordad)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.MordadFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Ordibehesht)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.OrdibeheshtFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Shahrivar)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.ShahrivarFo)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.Tir)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblBudjetForoosh, decimal?>>)((TblBudjetForoosh e) => e.TirFo)), "decimal(9, 2)");
		});
		modelBuilder.Entity<TblChangeWithPersonel>((Action<EntityTypeBuilder<TblChangeWithPersonel>>)delegate(EntityTypeBuilder<TblChangeWithPersonel> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblChangeWithPersonel>(entity.HasNoKey(), "tbl_ChangeWithPersonel");
			entity.Property<string>((Expression<Func<TblChangeWithPersonel, string>>)((TblChangeWithPersonel e) => e.DateChange)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<TblChangeWithPersonel, int>>)((TblChangeWithPersonel e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			entity.Property<string>((Expression<Func<TblChangeWithPersonel, string>>)((TblChangeWithPersonel e) => e.Personel)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblChangeWithPersonel, string>>)((TblChangeWithPersonel e) => e.ReportName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblChangeWithPersonel, string>>)((TblChangeWithPersonel e) => e.Specific)).HasMaxLength(200);
		});
		modelBuilder.Entity<TblChop>((Action<EntityTypeBuilder<TblChop>>)delegate(EntityTypeBuilder<TblChop> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblChop>(entity.HasNoKey(), "tbl_Chop");
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat1)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat2)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat3)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat4)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Ebarat5)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Emza)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblChop, string>>)((TblChop e) => e.Sanad)).HasMaxLength(25);
		});
		modelBuilder.Entity<TblCity>((Action<EntityTypeBuilder<TblCity>>)delegate(EntityTypeBuilder<TblCity> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblCity>(entity.HasNoKey(), "tbl_City");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblCity, int?>>)((TblCity e) => e.CityIdmaliati)), "CityIDMaliati");
			entity.Property<string>((Expression<Func<TblCity, string>>)((TblCity e) => e.Name)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblCity, string>>)((TblCity e) => e.PishCode)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<TblCity, long?>>)((TblCity e) => e.ProvinceId)), "ProvinceID");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblCity, int?>>)((TblCity e) => e.ProvinceIdmaliati)), "ProvinceIDMaliati");
			entity.Property<string>((Expression<Func<TblCity, string>>)((TblCity e) => e.ProvinceName)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblCodeCompVaBazar>((Action<EntityTypeBuilder<TblCodeCompVaBazar>>)delegate(EntityTypeBuilder<TblCodeCompVaBazar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblCodeCompVaBazar>(entity.HasNoKey(), "tbl_CodeCompVaBazar");
			entity.Property<string>((Expression<Func<TblCodeCompVaBazar, string>>)((TblCodeCompVaBazar e) => e.CodeCompVaBazar)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblCodeCompVaBazar, long>>)((TblCodeCompVaBazar e) => e.Id)).ValueGeneratedOnAdd(), "id");
		});
		modelBuilder.Entity<TblDateValidPassword>((Action<EntityTypeBuilder<TblDateValidPassword>>)delegate(EntityTypeBuilder<TblDateValidPassword> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblDateValidPassword>(entity.HasNoKey(), "tbl_DateValidPassword");
			entity.Property<string>((Expression<Func<TblDateValidPassword, string>>)((TblDateValidPassword e) => e.FromDate)).HasMaxLength(10);
			entity.Property<long>((Expression<Func<TblDateValidPassword, long>>)((TblDateValidPassword e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblDateValidPassword, string>>)((TblDateValidPassword e) => e.ToDate)).HasMaxLength(10);
		});
		modelBuilder.Entity<TblDesignRep>((Action<EntityTypeBuilder<TblDesignRep>>)delegate(EntityTypeBuilder<TblDesignRep> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblDesignRep>(entity.HasNoKey(), "tbl_DesignRep");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblDesignRep, string>>)((TblDesignRep e) => e.XCodeKala)).HasMaxLength(14), "xCodeKala");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XDownCost)), "([dbo].[fnPersentDownCost]([dbo].[fnPercentDesignRep]([xPercent], [xIsNool], [xCodeKala])))", (bool?)false), "decimal(15, 3)"), "xDownCost");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XGandom)), "([dbo].[fnPercentDesignRep]([xPercent], [xIsNool], [xCodeKala]))", (bool?)false), "decimal(15, 3)"), "xGandom");
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<TblDesignRep, bool?>>)((TblDesignRep e) => e.XIsNool)), "xIsNool");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XPercent)), "decimal(5, 2)"), "xPercent");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XQuanKala)), "([dbo].[fnQuanKala]([xCodeKala]))", (bool?)false), "decimal(15, 3)"), "xQuanKala");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XSarakRotobi)), "([dbo].[fnPersentSarakRotobi]([dbo].[fnPercentDesignRep]([xPercent], [xIsNool], [xCodeKala])))", (bool?)false), "decimal(15, 3)"), "xSarakRotobi");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(RelationalPropertyBuilderExtensions.HasComputedColumnSql<decimal?>(entity.Property<decimal?>((Expression<Func<TblDesignRep, decimal?>>)((TblDesignRep e) => e.XUpCost)), "([dbo].[fnPersentUpCost]([dbo].[fnPercentDesignRep]([xPercent], [xIsNool], [xCodeKala])))", (bool?)false), "decimal(15, 3)"), "xUpCost");
		});
		modelBuilder.Entity<TblDesk>((Action<EntityTypeBuilder<TblDesk>>)delegate(EntityTypeBuilder<TblDesk> entity)
		{
			entity.HasKey((Expression<Func<TblDesk, object>>)((TblDesk e) => e.DeskNumber));
			RelationalEntityTypeBuilderExtensions.ToTable<TblDesk>(entity, "tbl_Desk");
			entity.Property<short>((Expression<Func<TblDesk, short>>)((TblDesk e) => e.DeskNumber)).ValueGeneratedNever();
			RelationalPropertyBuilderExtensions.UseCollation<string>(entity.Property<string>((Expression<Func<TblDesk, string>>)((TblDesk e) => e.DeskPosition)).HasMaxLength(50), "SQL_Latin1_General_CP1_CI_AS");
		});
		modelBuilder.Entity<TblError>((Action<EntityTypeBuilder<TblError>>)delegate(EntityTypeBuilder<TblError> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblError>(entity.HasNoKey(), "tbl_Error");
			entity.Property<string>((Expression<Func<TblError, string>>)((TblError e) => e.Date)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblError, string>>)((TblError e) => e.Error)).HasMaxLength(255);
			entity.Property<string>((Expression<Func<TblError, string>>)((TblError e) => e.Sender)).HasMaxLength(100);
		});
		modelBuilder.Entity<TblGroupAccess>((Action<EntityTypeBuilder<TblGroupAccess>>)delegate(EntityTypeBuilder<TblGroupAccess> entity)
		{
			entity.HasKey((Expression<Func<TblGroupAccess, object>>)((TblGroupAccess e) => new { e.CodeGroupFk, e.AccessTaskId }));
			RelationalEntityTypeBuilderExtensions.ToTable<TblGroupAccess>(entity, "tbl_GroupAccess");
			RelationalPropertyBuilderExtensions.HasColumnName<short>(entity.Property<short>((Expression<Func<TblGroupAccess, short>>)((TblGroupAccess e) => e.CodeGroupFk)), "CodeGroup_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<TblGroupAccess, decimal>>)((TblGroupAccess e) => e.AccessTaskId)), "decimal(9, 1)"), "AccessTaskID");
		});
		modelBuilder.Entity<TblGroupUser>((Action<EntityTypeBuilder<TblGroupUser>>)delegate(EntityTypeBuilder<TblGroupUser> entity)
		{
			entity.HasKey((Expression<Func<TblGroupUser, object>>)((TblGroupUser e) => e.CodeGroup));
			RelationalEntityTypeBuilderExtensions.ToTable<TblGroupUser>(entity, "tbl_GroupUser");
			entity.Property<short>((Expression<Func<TblGroupUser, short>>)((TblGroupUser e) => e.CodeGroup)).ValueGeneratedNever();
			entity.Property<string>((Expression<Func<TblGroupUser, string>>)((TblGroupUser e) => e.NameGroup)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblHistory>((Action<EntityTypeBuilder<TblHistory>>)delegate(EntityTypeBuilder<TblHistory> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblHistory>(entity.HasNoKey(), "tbl_History");
			entity.Property<string>((Expression<Func<TblHistory, string>>)((TblHistory e) => e.Computer)).HasMaxLength(60);
			entity.Property<string>((Expression<Func<TblHistory, string>>)((TblHistory e) => e.Date)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblHistory, string>>)((TblHistory e) => e.Detail)).HasMaxLength(150);
			entity.Property<int>((Expression<Func<TblHistory, int>>)((TblHistory e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblHistory, string>>)((TblHistory e) => e.Time)).HasMaxLength(20);
		});
		modelBuilder.Entity<TblHistoryOld>((Action<EntityTypeBuilder<TblHistoryOld>>)delegate(EntityTypeBuilder<TblHistoryOld> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblHistoryOld>(entity.HasNoKey(), "tbl_HistoryOld");
			entity.Property<string>((Expression<Func<TblHistoryOld, string>>)((TblHistoryOld e) => e.Computer)).HasMaxLength(60);
			entity.Property<string>((Expression<Func<TblHistoryOld, string>>)((TblHistoryOld e) => e.Date)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblHistoryOld, string>>)((TblHistoryOld e) => e.Detail)).HasMaxLength(150);
			entity.Property<int>((Expression<Func<TblHistoryOld, int>>)((TblHistoryOld e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblHistoryOld, string>>)((TblHistoryOld e) => e.Time)).HasMaxLength(20);
		});
		modelBuilder.Entity<TblKalaPart>((Action<EntityTypeBuilder<TblKalaPart>>)delegate(EntityTypeBuilder<TblKalaPart> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblKalaPart>(entity.HasNoKey(), "tbl_KalaPart");
			entity.Property<string>((Expression<Func<TblKalaPart, string>>)((TblKalaPart e) => e.Code)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblKalaPart, decimal?>>)((TblKalaPart e) => e.Darsad)), "decimal(5, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblKalaPart, long>>)((TblKalaPart e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblKalaPart, int?>>)((TblKalaPart e) => e.PartFk)), "Part_FK");
		});
		modelBuilder.Entity<TblKhorooji>((Action<EntityTypeBuilder<TblKhorooji>>)delegate(EntityTypeBuilder<TblKhorooji> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblKhorooji>(entity.HasNoKey(), "tbl_khorooji");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.Address)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.BarNamehNo)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.BarbariName)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.BarnamehDate)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.Code)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblKhorooji, int?>>)((TblKhorooji e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.Exiter)).HasMaxLength(40);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.GarardadNo)).HasMaxLength(15);
			entity.Property<long>((Expression<Func<TblKhorooji, long>>)((TblKhorooji e) => e.IdNumber)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.KalaName)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<TblKhorooji, byte?>>)((TblKhorooji e) => e.MClose)), "M_Close");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.Naglieh)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.NoeKhorooji)).HasMaxLength(40);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblKhorooji, int?>>)((TblKhorooji e) => e.OutNo)), "Out_No");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblKhorooji, decimal?>>)((TblKhorooji e) => e.Quan)), "numeric(18, 3)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblKhorooji, decimal?>>)((TblKhorooji e) => e.Quan2)), "decimal(18, 3)");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.RadyabiNo)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblKhorooji, int?>>)((TblKhorooji e) => e.ReqNo)), "Req_No");
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.ShahrbaniNo)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.TahvilGirandeh)).HasMaxLength(40);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.UnitName)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblKhorooji, string>>)((TblKhorooji e) => e.Vazeat)).HasMaxLength(15);
		});
		modelBuilder.Entity<TblMainReport>((Action<EntityTypeBuilder<TblMainReport>>)delegate(EntityTypeBuilder<TblMainReport> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblMainReport>(entity.HasNoKey(), "tbl_MainReport");
			entity.Property<int>((Expression<Func<TblMainReport, int>>)((TblMainReport e) => e.Code)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.DataBaseName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontColorEdit)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontColorLabel)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontColorTitle1)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontColorTitle2)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontNameEdit)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontNameLabel)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontNameTitle1)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.FontNameTitle2)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.ReportName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblMainReport, string>>)((TblMainReport e) => e.TableName)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblModirForoosh>((Action<EntityTypeBuilder<TblModirForoosh>>)delegate(EntityTypeBuilder<TblModirForoosh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblModirForoosh>(entity.HasNoKey(), "tbl_ModirForoosh");
			entity.Property<string>((Expression<Func<TblModirForoosh, string>>)((TblModirForoosh e) => e.FirstName)).HasMaxLength(250);
			entity.Property<string>((Expression<Func<TblModirForoosh, string>>)((TblModirForoosh e) => e.LastName)).HasMaxLength(250);
		});
		modelBuilder.Entity<TblObjectReport>((Action<EntityTypeBuilder<TblObjectReport>>)delegate(EntityTypeBuilder<TblObjectReport> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblObjectReport>(entity.HasNoKey(), "tbl_ObjectReport");
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.Alighn)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.Caption)).HasMaxLength(500);
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.Caption2)).HasMaxLength(500);
			entity.Property<int>((Expression<Func<TblObjectReport, int>>)((TblObjectReport e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.Kind)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.NameObject)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblObjectReport, string>>)((TblObjectReport e) => e.Parent)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblPercentReport>((Action<EntityTypeBuilder<TblPercentReport>>)delegate(EntityTypeBuilder<TblPercentReport> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblPercentReport>(entity.HasNoKey(), "tbl_PercentReport");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblPercentReport, decimal?>>)((TblPercentReport e) => e.XPercentDown)), "decimal(5, 2)"), "xPercentDown");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblPercentReport, decimal?>>)((TblPercentReport e) => e.XPercentSarak)), "decimal(5, 3)"), "xPercentSarak");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblPercentReport, decimal?>>)((TblPercentReport e) => e.XPercentUp)), "decimal(5, 3)"), "xPercentUp");
		});
		modelBuilder.Entity<TblPeriod>((Action<EntityTypeBuilder<TblPeriod>>)delegate(EntityTypeBuilder<TblPeriod> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblPeriod>(entity.HasNoKey(), "tbl_Periods");
			entity.Property<string>((Expression<Func<TblPeriod, string>>)((TblPeriod e) => e.DataBaseStore)).HasMaxLength(255);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Fday)), "FDay");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Fmonth)), "FMonth");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Fyear)), "FYear");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblPeriod, string>>)((TblPeriod e) => e.Name)).HasMaxLength(255), true);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.ShercatCode)), "(0)");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Tday)), "TDay");
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblPeriod, string>>)((TblPeriod e) => e.Title)).HasMaxLength(255), true);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Tmonth)), "TMonth");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblPeriod, short?>>)((TblPeriod e) => e.Tyear)), "TYear");
		});
		modelBuilder.Entity<TblPersonel>((Action<EntityTypeBuilder<TblPersonel>>)delegate(EntityTypeBuilder<TblPersonel> entity)
		{
			entity.HasKey((Expression<Func<TblPersonel, object>>)((TblPersonel e) => e.IdP));
			RelationalEntityTypeBuilderExtensions.ToTable<TblPersonel>(entity, "tbl_Personel");
			entity.Property<string>((Expression<Func<TblPersonel, string>>)((TblPersonel e) => e.FirstName)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblPersonel, string>>)((TblPersonel e) => e.LastName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblPersonel, int?>>)((TblPersonel e) => e.UserIdFk)), "UserID_FK");
		});
		modelBuilder.Entity<TblProductCode>((Action<EntityTypeBuilder<TblProductCode>>)delegate(EntityTypeBuilder<TblProductCode> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblProductCode>(entity.HasNoKey(), "tbl_ProductCode");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<double?>(entity.Property<double?>((Expression<Func<TblProductCode, double?>>)((TblProductCode e) => e.Darsad)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<TblProductCode, short?>>)((TblProductCode e) => e.Groh)), "(0)");
			entity.Property<string>((Expression<Func<TblProductCode, string>>)((TblProductCode e) => e.Name)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<TblProductCode, string>>)((TblProductCode e) => e.ProductCode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<TblProductCode, int?>>)((TblProductCode e) => e.Serial)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<short?>(entity.Property<short?>((Expression<Func<TblProductCode, short?>>)((TblProductCode e) => e.Tabaghe)), "(0)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<TblProductCode, int?>>)((TblProductCode e) => e.ZirGroh)), "(0)");
		});
		modelBuilder.Entity<TblProvince>((Action<EntityTypeBuilder<TblProvince>>)delegate(EntityTypeBuilder<TblProvince> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblProvince>(entity.HasNoKey(), "tbl_Province");
			entity.Property<string>((Expression<Func<TblProvince, string>>)((TblProvince e) => e.Name)).HasMaxLength(50);
		});
		modelBuilder.Entity<TblSendMessage>((Action<EntityTypeBuilder<TblSendMessage>>)delegate(EntityTypeBuilder<TblSendMessage> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblSendMessage>(entity.HasNoKey(), "tbl_SendMessage");
			entity.Property<string>((Expression<Func<TblSendMessage, string>>)((TblSendMessage e) => e.Comment)).HasMaxLength(1500);
			entity.Property<string>((Expression<Func<TblSendMessage, string>>)((TblSendMessage e) => e.Date)).HasMaxLength(20);
			entity.Property<int>((Expression<Func<TblSendMessage, int>>)((TblSendMessage e) => e.Id)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<TblSendMessage, string>>)((TblSendMessage e) => e.Time)).HasMaxLength(20);
		});
		modelBuilder.Entity<TblSharhSelect>((Action<EntityTypeBuilder<TblSharhSelect>>)delegate(EntityTypeBuilder<TblSharhSelect> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblSharhSelect>(entity.HasNoKey(), "tbl_SharhSelect");
			entity.Property<string>((Expression<Func<TblSharhSelect, string>>)((TblSharhSelect e) => e.EndSharh)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<TblSharhSelect, string>>)((TblSharhSelect e) => e.FirstSharh)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblSharhSelect, long>>)((TblSharhSelect e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			entity.Property<string>((Expression<Func<TblSharhSelect, string>>)((TblSharhSelect e) => e.PartNoe)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblSharhSelect, string>>)((TblSharhSelect e) => e.Sanad)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblSharhSelect, string>>)((TblSharhSelect e) => e.Taraf)).HasMaxLength(2), true);
		});
		modelBuilder.Entity<TblSharhSelectItem>((Action<EntityTypeBuilder<TblSharhSelectItem>>)delegate(EntityTypeBuilder<TblSharhSelectItem> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblSharhSelectItem>(entity.HasNoKey(), "tbl_SharhSelectItem");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<TblSharhSelectItem, long?>>)((TblSharhSelectItem e) => e.IdFk)), "ID_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblSharhSelectItem, long>>)((TblSharhSelectItem e) => e.Iditem)).ValueGeneratedOnAdd(), "IDItem");
			entity.Property<string>((Expression<Func<TblSharhSelectItem, string>>)((TblSharhSelectItem e) => e.Item)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<TblSharhSelectItem, string>>)((TblSharhSelectItem e) => e.Sharh)).HasMaxLength(20);
		});
		modelBuilder.Entity<TblSm>((Action<EntityTypeBuilder<TblSm>>)delegate(EntityTypeBuilder<TblSm> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblSm>(entity.HasNoKey(), "tbl_SMS");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblSm, string>>)((TblSm e) => e.DateSms)).HasMaxLength(10), "DateSMS");
			entity.Property<string>((Expression<Func<TblSm, string>>)((TblSm e) => e.Descryption)).HasMaxLength(150);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblSm, long>>)((TblSm e) => e.Id)).ValueGeneratedOnAdd(), "id");
			entity.Property<string>((Expression<Func<TblSm, string>>)((TblSm e) => e.Massage)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<TblSm, string>>)((TblSm e) => e.Mobile)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblSm, string>>)((TblSm e) => e.NameFamily)).HasMaxLength(70);
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<TblSm, bool?>>)((TblSm e) => e.ReadSms)), "ReadSMS");
		});
		modelBuilder.Entity<TblStoreCheck>((Action<EntityTypeBuilder<TblStoreCheck>>)delegate(EntityTypeBuilder<TblStoreCheck> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblStoreCheck>(entity.HasNoKey(), "tbl_StoreCheck");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblStoreCheck, int?>>)((TblStoreCheck e) => e.StoreId)), "StoreID");
			entity.Property<string>((Expression<Func<TblStoreCheck, string>>)((TblStoreCheck e) => e.StoreName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblStoreCheck, int?>>)((TblStoreCheck e) => e.UserId)), "UserID");
		});
		modelBuilder.Entity<TblTafkikZirSerial>((Action<EntityTypeBuilder<TblTafkikZirSerial>>)delegate(EntityTypeBuilder<TblTafkikZirSerial> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblTafkikZirSerial>(entity.HasNoKey(), "tbl_TafkikZirSerial");
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblTafkikZirSerial, long>>)((TblTafkikZirSerial e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			entity.Property<string>((Expression<Func<TblTafkikZirSerial, string>>)((TblTafkikZirSerial e) => e.Name)).HasMaxLength(20);
		});
		modelBuilder.Entity<TblTag>((Action<EntityTypeBuilder<TblTag>>)delegate(EntityTypeBuilder<TblTag> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblTag>(entity.HasNoKey(), "tbl_Tags");
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Code1)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Code2)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Code3)).HasMaxLength(150);
			RelationalPropertyBuilderExtensions.HasColumnName<long>(entity.Property<long>((Expression<Func<TblTag, long>>)((TblTag e) => e.Id)).ValueGeneratedOnAdd(), "ID");
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Loc)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Loc2)).HasMaxLength(12);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Loc3)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Loc4)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Mablag1)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Mablag2)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Mablag3)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Name1)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Name2)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Name3)).HasMaxLength(150);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Serial1)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.Serial2)).HasMaxLength(25);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.TechNo1)).HasMaxLength(15), "Tech_No1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.TechNo2)).HasMaxLength(15), "Tech_No2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblTag, string>>)((TblTag e) => e.TechNo3)).HasMaxLength(15), "Tech_No3");
		});
		modelBuilder.Entity<TblTanzimatAsnadAnbar>((Action<EntityTypeBuilder<TblTanzimatAsnadAnbar>>)delegate(EntityTypeBuilder<TblTanzimatAsnadAnbar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblTanzimatAsnadAnbar>(entity.HasNoKey(), "tbl_TanzimatAsnadAnbar");
			entity.Property<long>((Expression<Func<TblTanzimatAsnadAnbar, long>>)((TblTanzimatAsnadAnbar e) => e.IdNumber)).ValueGeneratedOnAdd();
		});
		modelBuilder.Entity<TblTask>((Action<EntityTypeBuilder<TblTask>>)delegate(EntityTypeBuilder<TblTask> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblTask>(entity.HasNoKey(), "tbl_Task");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblTask, decimal?>>)((TblTask e) => e.Id)), "decimal(9, 1)"), "ID");
			entity.Property<string>((Expression<Func<TblTask, string>>)((TblTask e) => e.Name)).HasMaxLength(100);
		});
		modelBuilder.Entity<TblUser>((Action<EntityTypeBuilder<TblUser>>)delegate(EntityTypeBuilder<TblUser> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblUser>(entity.HasNoKey(), "tbl_User");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Access)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Add1)).HasMaxLength(80);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Add2)).HasMaxLength(80);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<TblUser, double?>>)((TblUser e) => e.Amtyazj)), "AMTYAZJ");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<TblUser, double?>>)((TblUser e) => e.Amtyazp)), "AMTYAZP");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<TblUser, double?>>)((TblUser e) => e.Amtyazv)), "AMTYAZV");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.BackUpPath)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.BackupDate)).HasMaxLength(10), true);
			entity.Property<byte[]>((Expression<Func<TblUser, byte[]>>)((TblUser e) => e.BackupPassword)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.BackupTime)).HasMaxLength(10), true);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUser, int?>>)((TblUser e) => e.Bc)), "BC");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Cdate)).HasMaxLength(10), "CDate");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUser, int?>>)((TblUser e) => e.CityId1)), "CityID1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUser, int?>>)((TblUser e) => e.CityId2)), "CityID2");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.ClGrid)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Cltitle)).HasMaxLength(50), "CLTitle");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Clzamineh)).HasMaxLength(50), "CLZamineh");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Comment)).HasMaxLength(4000);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Ctime)).HasMaxLength(10), "CTime");
			RelationalPropertyBuilderExtensions.HasColumnName<long?>(entity.Property<long?>((Expression<Func<TblUser, long?>>)((TblUser e) => e.CuserCode)), "CUserCode");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblUser, decimal?>>)((TblUser e) => e.DarsadDiscount)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblUser, decimal?>>)((TblUser e) => e.DiscountPrice)), "decimal(18, 0)");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.FatherName)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Fax1)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Fax2)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<TblUser, bool?>>)((TblUser e) => e.Formkholaseh)), "formkholaseh");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.LoginName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.NationalCode)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<TblUser, bool?>>)((TblUser e) => e.NoChangeSelPrice)), "NoChangeSel_Price");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.OnLine)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Password)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.PostCode1)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.PostCode2)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.PostPlack1)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.PostPlack2)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.RestoreDate)).HasMaxLength(10).IsUnicode(false), true);
			entity.Property<byte[]>((Expression<Func<TblUser, byte[]>>)((TblUser e) => e.RestorePassword)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.RestorePath)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.IsFixedLength<string>(entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.RestoreTime)).HasMaxLength(10), true);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Roll)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUser, int?>>)((TblUser e) => e.ShenCityId)), "ShenCityID");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.ShenNumber)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Tel1)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.Tel2)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<TblUser, int>>)((TblUser e) => e.UserId)).ValueGeneratedOnAdd(), "userId");
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.UserName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblUser, string>>)((TblUser e) => e.UserNameNew)).HasMaxLength(150);
		});
		modelBuilder.Entity<TblUserTask>((Action<EntityTypeBuilder<TblUserTask>>)delegate(EntityTypeBuilder<TblUserTask> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblUserTask>(entity.HasNoKey(), "tbl_UserTask");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<TblUserTask, short?>>)((TblUserTask e) => e.CodeGroupFk)), "CodeGroup_FK");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUserTask, int?>>)((TblUserTask e) => e.StoreId)), "StoreID");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblUserTask, decimal?>>)((TblUserTask e) => e.TaskId)), "decimal(9, 1)"), "TaskID");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblUserTask, int?>>)((TblUserTask e) => e.UserId)), "UserID");
		});
		modelBuilder.Entity<TblVoroodi>((Action<EntityTypeBuilder<TblVoroodi>>)delegate(EntityTypeBuilder<TblVoroodi> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<TblVoroodi>(entity.HasNoKey(), "tbl_Voroodi");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.BarCodeV)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.BarnamehNo)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Baskool)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.BuyName)).HasMaxLength(35);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblVoroodi, int?>>)((TblVoroodi e) => e.BuyNo)), "Buy_No");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblVoroodi, int?>>)((TblVoroodi e) => e.BuyerCode)), "Buyer_Code");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.BuyerName)).HasMaxLength(35);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Code)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Control)).HasMaxLength(5);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblVoroodi, decimal?>>)((TblVoroodi e) => e.Cost)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblVoroodi, int?>>)((TblVoroodi e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Factor)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblVoroodi, int?>>)((TblVoroodi e) => e.FactorNo)), "Factor_No");
			entity.Property<long>((Expression<Func<TblVoroodi, long>>)((TblVoroodi e) => e.IdNumber)).ValueGeneratedOnAdd();
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.KalaName)).HasMaxLength(200), "([dbo].[Namekala]([Code]))", (bool?)false);
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<TblVoroodi, byte?>>)((TblVoroodi e) => e.MClose)), "M_Close");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Naglieh)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.NoeVorood)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.PartyCode)).HasMaxLength(10);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.ProjectName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.QualityCode)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblVoroodi, decimal?>>)((TblVoroodi e) => e.Quan)), "numeric(18, 3)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblVoroodi, decimal?>>)((TblVoroodi e) => e.Quan2)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<TblVoroodi, decimal?>>)((TblVoroodi e) => e.Quan3)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Serial)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.SerialV)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.ShahrBani)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<TblVoroodi, int?>>)((TblVoroodi e) => e.ShopCode)), "Shop_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.ShopName)).HasMaxLength(35), "Shop_Name");
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.StoreName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.Tahvilgirandeh)).HasMaxLength(35);
			RelationalPropertyBuilderExtensions.HasComputedColumnSql<string>(entity.Property<string>((Expression<Func<TblVoroodi, string>>)((TblVoroodi e) => e.UnitName)).HasMaxLength(20), "([dbo].[Unit1]([Code]))", (bool?)false);
		});
		modelBuilder.Entity<Unit>((Action<EntityTypeBuilder<Unit>>)delegate(EntityTypeBuilder<Unit> entity)
		{
			entity.HasKey((Expression<Func<Unit, object>>)((Unit e) => e.Unit1));
			RelationalEntityTypeBuilderExtensions.ToTable<Unit>(entity, "UNIT");
			entity.HasIndex((Expression<Func<Unit, object>>)((Unit e) => e.Unit1), "IX_UNIT");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Unit, int>>)((Unit e) => e.Unit1)).ValueGeneratedNever(), "Unit");
			entity.Property<string>((Expression<Func<Unit, string>>)((Unit e) => e.Dis)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Unit, string>>)((Unit e) => e.LatinDis)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<int?>(entity.Property<int?>((Expression<Func<Unit, int?>>)((Unit e) => e.Tabdil)), "(1)");
		});
		modelBuilder.Entity<ViewaccKartExch>((Action<EntityTypeBuilder<ViewaccKartExch>>)delegate(EntityTypeBuilder<ViewaccKartExch> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartExch>(entity.HasNoKey(), "VIEWAccKartExch");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartExch, string>>)((ViewaccKartExch e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartExch, double?>>)((ViewaccKartExch e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartExch, string>>)((ViewaccKartExch e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartExch, int>>)((ViewaccKartExch e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewaccKartExch, string>>)((ViewaccKartExch e) => e.Kind)).HasMaxLength(7).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartExch, double?>>)((ViewaccKartExch e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartExch, int>>)((ViewaccKartExch e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartExch, string>>)((ViewaccKartExch e) => e.Serial)).HasMaxLength(13), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartExch, int>>)((ViewaccKartExch e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewaccKartIn>((Action<EntityTypeBuilder<ViewaccKartIn>>)delegate(EntityTypeBuilder<ViewaccKartIn> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartIn>(entity.HasNoKey(), "VIEWAccKartIn");
			entity.Property<string>((Expression<Func<ViewaccKartIn, string>>)((ViewaccKartIn e) => e.BarCode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartIn, string>>)((ViewaccKartIn e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartIn, double?>>)((ViewaccKartIn e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartIn, string>>)((ViewaccKartIn e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartIn, int>>)((ViewaccKartIn e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewaccKartIn, string>>)((ViewaccKartIn e) => e.Kind)).HasMaxLength(4).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartIn, double?>>)((ViewaccKartIn e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartIn, decimal?>>)((ViewaccKartIn e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartIn, int>>)((ViewaccKartIn e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartIn, string>>)((ViewaccKartIn e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartIn, int>>)((ViewaccKartIn e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewaccKartMat>((Action<EntityTypeBuilder<ViewaccKartMat>>)delegate(EntityTypeBuilder<ViewaccKartMat> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartMat>(entity.HasNoKey(), "VIEWAccKartMat");
			entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.DocDate)).HasMaxLength(1).IsUnicode(false), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.DocNo)).HasMaxLength(1).IsUnicode(false), "Doc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartMat, double?>>)((ViewaccKartMat e) => e.Fcost)), "FCost");
			entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.Kind)).HasMaxLength(8).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.Price)).HasMaxLength(1).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartMat, decimal?>>)((ViewaccKartMat e) => e.Quan3)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.Seq)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewaccKartMat, string>>)((ViewaccKartMat e) => e.Serial)).HasMaxLength(1).IsUnicode(false);
		});
		modelBuilder.Entity<ViewaccKartOut>((Action<EntityTypeBuilder<ViewaccKartOut>>)delegate(EntityTypeBuilder<ViewaccKartOut> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartOut>(entity.HasNoKey(), "VIEWAccKartOut");
			entity.Property<string>((Expression<Func<ViewaccKartOut, string>>)((ViewaccKartOut e) => e.BarCode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut, string>>)((ViewaccKartOut e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartOut, double?>>)((ViewaccKartOut e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut, string>>)((ViewaccKartOut e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut, int>>)((ViewaccKartOut e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewaccKartOut, string>>)((ViewaccKartOut e) => e.Kind)).HasMaxLength(5).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartOut, double?>>)((ViewaccKartOut e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartOut, decimal?>>)((ViewaccKartOut e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut, int>>)((ViewaccKartOut e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut, string>>)((ViewaccKartOut e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut, int>>)((ViewaccKartOut e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewaccKartOut2>((Action<EntityTypeBuilder<ViewaccKartOut2>>)delegate(EntityTypeBuilder<ViewaccKartOut2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartOut2>(entity.HasNoKey(), "VIEWAccKartOut2");
			entity.Property<string>((Expression<Func<ViewaccKartOut2, string>>)((ViewaccKartOut2 e) => e.BarCode)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut2, string>>)((ViewaccKartOut2 e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartOut2, double?>>)((ViewaccKartOut2 e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut2, string>>)((ViewaccKartOut2 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut2, int>>)((ViewaccKartOut2 e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewaccKartOut2, string>>)((ViewaccKartOut2 e) => e.Kind)).HasMaxLength(6).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartOut2, double?>>)((ViewaccKartOut2 e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartOut2, decimal?>>)((ViewaccKartOut2 e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut2, int>>)((ViewaccKartOut2 e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartOut2, string>>)((ViewaccKartOut2 e) => e.Serial)).HasMaxLength(25), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartOut2, int>>)((ViewaccKartOut2 e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewaccKartRet>((Action<EntityTypeBuilder<ViewaccKartRet>>)delegate(EntityTypeBuilder<ViewaccKartRet> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartRet>(entity.HasNoKey(), "VIEWAccKartRet");
			entity.Property<string>((Expression<Func<ViewaccKartRet, string>>)((ViewaccKartRet e) => e.BarCode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewaccKartRet, string>>)((ViewaccKartRet e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartRet, string>>)((ViewaccKartRet e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartRet, int>>)((ViewaccKartRet e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewaccKartRet, string>>)((ViewaccKartRet e) => e.Kind)).HasMaxLength(10).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewaccKartRet, double?>>)((ViewaccKartRet e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRet, decimal?>>)((ViewaccKartRet e) => e.Quan3)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<ViewaccKartRet, string>>)((ViewaccKartRet e) => e.Serial)).HasMaxLength(25);
		});
		modelBuilder.Entity<ViewaccKartRetBuy>((Action<EntityTypeBuilder<ViewaccKartRetBuy>>)delegate(EntityTypeBuilder<ViewaccKartRetBuy> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewaccKartRetBuy>(entity.HasNoKey(), "VIEWAccKartRetBuy");
			entity.Property<string>((Expression<Func<ViewaccKartRetBuy, string>>)((ViewaccKartRetBuy e) => e.BarCode)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewaccKartRetBuy, string>>)((ViewaccKartRetBuy e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRetBuy, decimal?>>)((ViewaccKartRetBuy e) => e.Cost)), "decimal(20, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewaccKartRetBuy, string>>)((ViewaccKartRetBuy e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewaccKartRetBuy, int>>)((ViewaccKartRetBuy e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewaccKartRetBuy, string>>)((ViewaccKartRetBuy e) => e.Kind)).HasMaxLength(12).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRetBuy, decimal?>>)((ViewaccKartRetBuy e) => e.Price)), "decimal(38, 15)"), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRetBuy, decimal?>>)((ViewaccKartRetBuy e) => e.Quan2)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRetBuy, decimal?>>)((ViewaccKartRetBuy e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewaccKartRetBuy, decimal?>>)((ViewaccKartRetBuy e) => e.QuanKoly)), "decimal(18, 3)");
			entity.Property<string>((Expression<Func<ViewaccKartRetBuy, string>>)((ViewaccKartRetBuy e) => e.Serial)).HasMaxLength(25);
		});
		modelBuilder.Entity<ViewactGhesmat1>((Action<EntityTypeBuilder<ViewactGhesmat1>>)delegate(EntityTypeBuilder<ViewactGhesmat1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactGhesmat1>(entity.HasNoKey(), "VIEWActGhesmat1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactGhesmat1, double?>>)((ViewactGhesmat1 e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactGhesmat1, int>>)((ViewactGhesmat1 e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewactGhesmat1, int?>>)((ViewactGhesmat1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactGhesmat1, double?>>)((ViewactGhesmat1 e) => e.OutQuan)), "OUT_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewactGhesmat1, int?>>)((ViewactGhesmat1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactGhesmat1, int>>)((ViewactGhesmat1 e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactGhesmat1, int>>)((ViewactGhesmat1 e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.Type)).HasMaxLength(5).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactGhesmat1, string>>)((ViewactGhesmat1 e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewactGhesmat2>((Action<EntityTypeBuilder<ViewactGhesmat2>>)delegate(EntityTypeBuilder<ViewactGhesmat2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactGhesmat2>(entity.HasNoKey(), "VIEWActGhesmat2");
			entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactGhesmat2, int>>)((ViewactGhesmat2 e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactGhesmat2, double?>>)((ViewactGhesmat2 e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.Type)).HasMaxLength(10).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactGhesmat2, string>>)((ViewactGhesmat2 e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewactGhesmatCode1>((Action<EntityTypeBuilder<ViewactGhesmatCode1>>)delegate(EntityTypeBuilder<ViewactGhesmatCode1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactGhesmatCode1>(entity.HasNoKey(), "VIEWActGhesmatCode1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewactGhesmatCode1, int?>>)((ViewactGhesmatCode1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewactGhesmatCode1, int?>>)((ViewactGhesmatCode1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactGhesmatCode1, int>>)((ViewactGhesmatCode1 e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.Type)).HasMaxLength(5).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactGhesmatCode1, string>>)((ViewactGhesmatCode1 e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewactGhesmatCode2>((Action<EntityTypeBuilder<ViewactGhesmatCode2>>)delegate(EntityTypeBuilder<ViewactGhesmatCode2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactGhesmatCode2>(entity.HasNoKey(), "VIEWActGhesmatCode2");
			entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.Type)).HasMaxLength(6).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactGhesmatCode2, string>>)((ViewactGhesmatCode2 e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewactMarkaz1>((Action<EntityTypeBuilder<ViewactMarkaz1>>)delegate(EntityTypeBuilder<ViewactMarkaz1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactMarkaz1>(entity.HasNoKey(), "VIEWActMarkaz1");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewactMarkaz1, short?>>)((ViewactMarkaz1 e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewactMarkaz1, int?>>)((ViewactMarkaz1 e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactMarkaz1, double?>>)((ViewactMarkaz1 e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactMarkaz1, int>>)((ViewactMarkaz1 e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactMarkaz1, double?>>)((ViewactMarkaz1 e) => e.OutQuan)), "OUT_QUAN");
			entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactMarkaz1, int>>)((ViewactMarkaz1 e) => e.Seq)), "SEQ");
			entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.Type)).HasMaxLength(5).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactMarkaz1, string>>)((ViewactMarkaz1 e) => e.UnitName)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewactMarkaz1, short?>>)((ViewactMarkaz1 e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<ViewactMarkaz2>((Action<EntityTypeBuilder<ViewactMarkaz2>>)delegate(EntityTypeBuilder<ViewactMarkaz2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewactMarkaz2>(entity.HasNoKey(), "VIEWActMarkaz2");
			entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewactMarkaz2, int>>)((ViewactMarkaz2 e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewactMarkaz2, double?>>)((ViewactMarkaz2 e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.Type)).HasMaxLength(6).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewactMarkaz2, string>>)((ViewactMarkaz2 e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewbuyKala>((Action<EntityTypeBuilder<ViewbuyKala>>)delegate(EntityTypeBuilder<ViewbuyKala> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewbuyKala>(entity.HasNoKey(), "VIEWBuyKala");
			entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.Address)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyKala, int?>>)((ViewbuyKala e) => e.BuyerCode)), "BUYER_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.CommNo)).HasMaxLength(14), "Comm_No");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewbuyKala, double?>>)((ViewbuyKala e) => e.ConfQuan)), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewbuyKala, double?>>)((ViewbuyKala e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyKala, int?>>)((ViewbuyKala e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyKala, int?>>)((ViewbuyKala e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.ShopName)).HasMaxLength(30), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyKala, int?>>)((ViewbuyKala e) => e.Source)), "SOURCE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyKala, int?>>)((ViewbuyKala e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewbuyKala, string>>)((ViewbuyKala e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewbuyTabaghe>((Action<EntityTypeBuilder<ViewbuyTabaghe>>)delegate(EntityTypeBuilder<ViewbuyTabaghe> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewbuyTabaghe>(entity.HasNoKey(), "VIEWBuyTabaghe");
			entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.Address)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.CommNo)).HasMaxLength(14), "Comm_No");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.GcodeName)).HasMaxLength(1).IsUnicode(false), "GCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewbuyTabaghe, int?>>)((ViewbuyTabaghe e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.ShopName)).HasMaxLength(30), "Shop_Name");
			entity.Property<string>((Expression<Func<ViewbuyTabaghe, string>>)((ViewbuyTabaghe e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewexchangeRiz>((Action<EntityTypeBuilder<ViewexchangeRiz>>)delegate(EntityTypeBuilder<ViewexchangeRiz> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewexchangeRiz>(entity.HasNoKey(), "VIEWExchangeRiz");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewexchangeRiz, double?>>)((ViewexchangeRiz e) => e.Cost)), "COST");
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.DateEnghezaE)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewexchangeRiz, int>>)((ViewexchangeRiz e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.Loc)).HasMaxLength(22);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewexchangeRiz, double?>>)((ViewexchangeRiz e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewexchangeRiz, double?>>)((ViewexchangeRiz e) => e.Quan)), "QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewexchangeRiz, int?>>)((ViewexchangeRiz e) => e.RecStore)), "REC_STORE");
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.RecStoreName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.Serial)).HasMaxLength(25);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewexchangeRiz, int>>)((ViewexchangeRiz e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewexchangeRiz, string>>)((ViewexchangeRiz e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewforoosh>((Action<EntityTypeBuilder<Viewforoosh>>)delegate(EntityTypeBuilder<Viewforoosh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewforoosh>(entity.HasNoKey(), "VIEWForoosh");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewforoosh, string>>)((Viewforoosh e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.Discount)), "DISCOUNT");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewforoosh, string>>)((Viewforoosh e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.FactorC)), "Factor_C");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewforoosh, string>>)((Viewforoosh e) => e.FactorDat)).HasMaxLength(10), "FACTOR_DAT");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.FactorP)), "Factor_P");
			entity.Property<string>((Expression<Func<Viewforoosh, string>>)((Viewforoosh e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.OutQuan)), "OUT_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewforoosh, double?>>)((Viewforoosh e) => e.Price)), "PRICE");
			entity.Property<string>((Expression<Func<Viewforoosh, string>>)((Viewforoosh e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewghesmat1>((Action<EntityTypeBuilder<Viewghesmat1>>)delegate(EntityTypeBuilder<Viewghesmat1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewghesmat1>(entity.HasNoKey(), "VIEWGhesmat1");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewghesmat1, string>>)((Viewghesmat1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewghesmat1, int?>>)((Viewghesmat1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewghesmat1, int?>>)((Viewghesmat1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<Viewghesmat1, string>>)((Viewghesmat1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewghesmat1, int>>)((Viewghesmat1 e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<Viewghesmat1, string>>)((Viewghesmat1 e) => e.Type)).HasMaxLength(5).IsUnicode(false);
		});
		modelBuilder.Entity<Viewghesmat2>((Action<EntityTypeBuilder<Viewghesmat2>>)delegate(EntityTypeBuilder<Viewghesmat2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewghesmat2>(entity.HasNoKey(), "VIEWGhesmat2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewghesmat2, string>>)((Viewghesmat2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			entity.Property<string>((Expression<Func<Viewghesmat2, string>>)((Viewghesmat2 e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<Viewghesmat2, string>>)((Viewghesmat2 e) => e.Type)).HasMaxLength(6).IsUnicode(false);
		});
		modelBuilder.Entity<ViewghesmatOutput1>((Action<EntityTypeBuilder<ViewghesmatOutput1>>)delegate(EntityTypeBuilder<ViewghesmatOutput1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewghesmatOutput1>(entity.HasNoKey(), "VIEWGhesmatOutput1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewghesmatOutput1, int?>>)((ViewghesmatOutput1 e) => e.CountDocNo)), "CountDoc_No");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewghesmatOutput1, string>>)((ViewghesmatOutput1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewghesmatOutput1, int?>>)((ViewghesmatOutput1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewghesmatOutput1, int?>>)((ViewghesmatOutput1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewghesmatOutput1, string>>)((ViewghesmatOutput1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewghesmatOutput1, int>>)((ViewghesmatOutput1 e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewghesmatOutput1, string>>)((ViewghesmatOutput1 e) => e.Type)).HasMaxLength(5).IsUnicode(false);
		});
		modelBuilder.Entity<ViewghesmatOutput2>((Action<EntityTypeBuilder<ViewghesmatOutput2>>)delegate(EntityTypeBuilder<ViewghesmatOutput2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewghesmatOutput2>(entity.HasNoKey(), "VIEWGhesmatOutput2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewghesmatOutput2, string>>)((ViewghesmatOutput2 e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			entity.Property<string>((Expression<Func<ViewghesmatOutput2, string>>)((ViewghesmatOutput2 e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewghesmatOutput2, string>>)((ViewghesmatOutput2 e) => e.Type)).HasMaxLength(10).IsUnicode(false);
		});
		modelBuilder.Entity<ViewhazinehProject1>((Action<EntityTypeBuilder<ViewhazinehProject1>>)delegate(EntityTypeBuilder<ViewhazinehProject1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewhazinehProject1>(entity.HasNoKey(), "VIEWHazinehProject1");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewhazinehProject1, short?>>)((ViewhazinehProject1 e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewhazinehProject1, int?>>)((ViewhazinehProject1 e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewhazinehProject1, string>>)((ViewhazinehProject1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewhazinehProject1, int?>>)((ViewhazinehProject1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewhazinehProject1, int?>>)((ViewhazinehProject1 e) => e.Project)), "PROJECT");
			entity.Property<string>((Expression<Func<ViewhazinehProject1, string>>)((ViewhazinehProject1 e) => e.ProjectName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewhazinehProject1, int>>)((ViewhazinehProject1 e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewhazinehProject1, short?>>)((ViewhazinehProject1 e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<ViewhazinehProject2>((Action<EntityTypeBuilder<ViewhazinehProject2>>)delegate(EntityTypeBuilder<ViewhazinehProject2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewhazinehProject2>(entity.HasNoKey(), "VIEWHazinehProject2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewhazinehProject2, string>>)((ViewhazinehProject2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			entity.Property<string>((Expression<Func<ViewhazinehProject2, string>>)((ViewhazinehProject2 e) => e.ProjectName)).HasMaxLength(30);
		});
		modelBuilder.Entity<Viewinput>((Action<EntityTypeBuilder<Viewinput>>)delegate(EntityTypeBuilder<Viewinput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewinput>(entity.HasNoKey(), "VIEWInput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.BuyDate)).HasMaxLength(10), "BUY_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.BuyNo)), "BUY_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.BuyerCode)), "BUYER_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.BuyerName)).HasMaxLength(50), "BUYER_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.ConfQuan)), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewinput, int>>)((Viewinput e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Gzcode)).HasMaxLength(3), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Gzzcode)).HasMaxLength(7), "GZZCode");
			entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Loc)).HasMaxLength(22);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewinput, short?>>)((Viewinput e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.NewCost)), "NEW_COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.OrderDate)).HasMaxLength(10), "ORDER_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.OrderNo)), "ORDER_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewinput, short?>>)((Viewinput e) => e.OrderQuan)), "ORDER_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewinput, short?>>)((Viewinput e) => e.PriceKind)), "PRICE_KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.Quality)), "QUALITY");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.Quan2)), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.RegDate)).HasMaxLength(10), "REG_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.Sanad)), "SANAD");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewinput, double?>>)((Viewinput e) => e.SendQuan)), "SEND_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewinput, int>>)((Viewinput e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Serial)).HasMaxLength(13), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.Sharh)).HasMaxLength(30), "SHARH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewinput, int?>>)((Viewinput e) => e.ShopCode)), "SHOP_CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.ShopName)).HasMaxLength(30), "Shop_Name");
			entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.SourceName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewinput, int>>)((Viewinput e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.StoreName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.UnitName)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewinput, string>>)((Viewinput e) => e.UnitName2)).HasMaxLength(20), "unitName2");
		});
		modelBuilder.Entity<ViewinputSumCode>((Action<EntityTypeBuilder<ViewinputSumCode>>)delegate(EntityTypeBuilder<ViewinputSumCode> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewinputSumCode>(entity.HasNoKey(), "VIEWInputSumCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewinputSumCode, string>>)((ViewinputSumCode e) => e.Code)).HasMaxLength(20), "CODE");
			entity.Property<string>((Expression<Func<ViewinputSumCode, string>>)((ViewinputSumCode e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewinputSumCode, string>>)((ViewinputSumCode e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewkalaInAnbar>((Action<EntityTypeBuilder<ViewkalaInAnbar>>)delegate(EntityTypeBuilder<ViewkalaInAnbar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkalaInAnbar>(entity.HasNoKey(), "VIEWKalaInAnbar");
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.ConfQuanReturnBuy)), "decimal(38, 2)"), "Conf_QuanReturnBuy");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.CostReturnBuy)), "decimal(38, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbar, double>>)((ViewkalaInAnbar e) => e.Fcost)), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbar, double>>)((ViewkalaInAnbar e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbar, double>>)((ViewkalaInAnbar e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.InCostRe)), "numeric(1, 1)");
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.Loc)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.Loc2)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.Loc3)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.Loc4)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbar, double>>)((ViewkalaInAnbar e) => e.OutQuan)), "Out_Quan");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.OutQuan2ExOut)), "numeric(1, 1)"), "Out_Quan2ExOut");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.OutQuan3ExOut)), "numeric(1, 1)"), "Out_Quan3ExOut");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.OutQuanExOut)), "numeric(1, 1)"), "Out_QuanExOut");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Q2inEx)), "numeric(1, 1)"), "Q2InEx");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Q2inRe)), "numeric(1, 1)"), "Q2InRe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Q3inEx)), "numeric(1, 1)"), "Q3InEx");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Q3inRe)), "numeric(1, 1)"), "Q3InRe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.QinRe)), "numeric(1, 1)"), "QInRe");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbar, double>>)((ViewkalaInAnbar e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Quan3)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Quan3In)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbar, decimal>>)((ViewkalaInAnbar e) => e.Quan3out)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInAnbar, double?>>)((ViewkalaInAnbar e) => e.SelPrice)), "Sel_Price");
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.SelectCode)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewkalaInAnbar, int?>>)((ViewkalaInAnbar e) => e.SerialCnt)), "Serial_Cnt");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.TechNoM)).HasMaxLength(25), "Tech_NoM");
			entity.Property<string>((Expression<Func<ViewkalaInAnbar, string>>)((ViewkalaInAnbar e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewkalaInAnbarMegdari>((Action<EntityTypeBuilder<ViewkalaInAnbarMegdari>>)delegate(EntityTypeBuilder<ViewkalaInAnbarMegdari> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkalaInAnbarMegdari>(entity.HasNoKey(), "VIEWKalaInAnbarMegdari");
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.ConfQuanReturnBuy)), "decimal(38, 2)"), "Conf_QuanReturnBuy");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Cost)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.CostReturn)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.CostReturnBuy)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Fcost)), "numeric(1, 1)"), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbarMegdari, double>>)((ViewkalaInAnbarMegdari e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbarMegdari, double>>)((ViewkalaInAnbarMegdari e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.InCost)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.InCostRe)), "numeric(1, 1)");
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.Loc)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.Loc2)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.Loc3)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.Loc4)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.OutCost)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbarMegdari, double>>)((ViewkalaInAnbarMegdari e) => e.OutQuan)), "Out_Quan");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.OutQuan2ExOut)), "numeric(1, 1)"), "Out_Quan2ExOut");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.OutQuan3ExOut)), "numeric(1, 1)"), "Out_Quan3ExOut");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.OutQuanExOut)), "numeric(1, 1)"), "Out_QuanExOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Price)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Q2inEx)), "numeric(1, 1)"), "Q2InEx");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Q2inRe)), "numeric(1, 1)"), "Q2InRe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Q3inEx)), "numeric(1, 1)"), "Q3InEx");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Q3inRe)), "numeric(1, 1)"), "Q3InRe");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.QinRe)), "numeric(1, 1)"), "QInRe");
			RelationalPropertyBuilderExtensions.HasColumnName<double>(entity.Property<double>((Expression<Func<ViewkalaInAnbarMegdari, double>>)((ViewkalaInAnbarMegdari e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Quan3)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Quan3In)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.Quan3Out)), "decimal(18, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInAnbarMegdari, decimal>>)((ViewkalaInAnbarMegdari e) => e.SelPrice)), "numeric(1, 1)"), "Sel_Price");
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.SelectCode)).HasMaxLength(10);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewkalaInAnbarMegdari, int?>>)((ViewkalaInAnbarMegdari e) => e.SerialCnt)), "Serial_Cnt");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.TechNoM)).HasMaxLength(25), "Tech_NoM");
			entity.Property<string>((Expression<Func<ViewkalaInAnbarMegdari, string>>)((ViewkalaInAnbarMegdari e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewkalaInSherkat>((Action<EntityTypeBuilder<ViewkalaInSherkat>>)delegate(EntityTypeBuilder<ViewkalaInSherkat> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkalaInSherkat>(entity.HasNoKey(), "VIEWKalaInSherkat");
			entity.Property<string>((Expression<Func<ViewkalaInSherkat, string>>)((ViewkalaInSherkat e) => e.Code)).HasMaxLength(14);
			entity.Property<string>((Expression<Func<ViewkalaInSherkat, string>>)((ViewkalaInSherkat e) => e.Dis)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkat, double?>>)((ViewkalaInSherkat e) => e.Fcost)), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkat, double?>>)((ViewkalaInSherkat e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkat, double?>>)((ViewkalaInSherkat e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkalaInSherkat, decimal?>>)((ViewkalaInSherkat e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkat, double?>>)((ViewkalaInSherkat e) => e.Incost)), "INCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkat, double?>>)((ViewkalaInSherkat e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkalaInSherkat, decimal?>>)((ViewkalaInSherkat e) => e.Quan3)), "decimal(18, 4)");
			entity.Property<string>((Expression<Func<ViewkalaInSherkat, string>>)((ViewkalaInSherkat e) => e.UnitName)).HasMaxLength(50);
		});
		modelBuilder.Entity<ViewkalaInSherkatMegdari>((Action<EntityTypeBuilder<ViewkalaInSherkatMegdari>>)delegate(EntityTypeBuilder<ViewkalaInSherkatMegdari> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkalaInSherkatMegdari>(entity.HasNoKey(), "VIEWKalaInSherkatMegdari");
			entity.Property<string>((Expression<Func<ViewkalaInSherkatMegdari, string>>)((ViewkalaInSherkatMegdari e) => e.Code)).HasMaxLength(14);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInSherkatMegdari, decimal>>)((ViewkalaInSherkatMegdari e) => e.Cost)), "numeric(1, 1)");
			entity.Property<string>((Expression<Func<ViewkalaInSherkatMegdari, string>>)((ViewkalaInSherkatMegdari e) => e.Dis)).HasMaxLength(200);
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInSherkatMegdari, decimal>>)((ViewkalaInSherkatMegdari e) => e.Fcost)), "numeric(1, 1)"), "FCost");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkatMegdari, double?>>)((ViewkalaInSherkatMegdari e) => e.Fquan)), "FQuan");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkatMegdari, double?>>)((ViewkalaInSherkatMegdari e) => e.Fquan2)), "FQuan2");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal?>(RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkalaInSherkatMegdari, decimal?>>)((ViewkalaInSherkatMegdari e) => e.Fquan3)), "decimal(18, 2)"), "FQuan3");
			RelationalPropertyBuilderExtensions.HasColumnName<decimal>(RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInSherkatMegdari, decimal>>)((ViewkalaInSherkatMegdari e) => e.Incost)), "numeric(1, 1)"), "INCost");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInSherkatMegdari, decimal>>)((ViewkalaInSherkatMegdari e) => e.OutCost)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewkalaInSherkatMegdari, decimal>>)((ViewkalaInSherkatMegdari e) => e.Price)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewkalaInSherkatMegdari, double?>>)((ViewkalaInSherkatMegdari e) => e.Qout)), "QOut");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkalaInSherkatMegdari, decimal?>>)((ViewkalaInSherkatMegdari e) => e.Quan3)), "decimal(18, 4)");
			entity.Property<string>((Expression<Func<ViewkalaInSherkatMegdari, string>>)((ViewkalaInSherkatMegdari e) => e.UnitName)).HasMaxLength(50);
		});
		modelBuilder.Entity<Viewkart1Output>((Action<EntityTypeBuilder<Viewkart1Output>>)delegate(EntityTypeBuilder<Viewkart1Output> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewkart1Output>(entity.HasNoKey(), "VIEWKart1Output");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewkart1Output, string>>)((Viewkart1Output e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewkart1Output, string>>)((Viewkart1Output e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewkart1Output, int>>)((Viewkart1Output e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<Viewkart1Output, string>>)((Viewkart1Output e) => e.Kind)).HasMaxLength(5).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewkart1Output, short?>>)((Viewkart1Output e) => e.MClose1)), "M_Close1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewkart1Output, int?>>)((Viewkart1Output e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<Viewkart1Output, string>>)((Viewkart1Output e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewkart1Output, int>>)((Viewkart1Output e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewkart1Output, string>>)((Viewkart1Output e) => e.Serial)).HasMaxLength(13), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewkart1Output, int>>)((Viewkart1Output e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewkartBazeh>((Action<EntityTypeBuilder<ViewkartBazeh>>)delegate(EntityTypeBuilder<ViewkartBazeh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartBazeh>(entity.HasNoKey(), "VIEWkartBazeh");
			entity.Property<string>((Expression<Func<ViewkartBazeh, string>>)((ViewkartBazeh e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartBazeh, string>>)((ViewkartBazeh e) => e.DocDate)).HasMaxLength(10), "Doc_date");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartBazeh, decimal?>>)((ViewkartBazeh e) => e.Quan3)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<ViewkartBazeh, string>>)((ViewkartBazeh e) => e.Serial)).HasMaxLength(25);
		});
		modelBuilder.Entity<ViewkartExChange>((Action<EntityTypeBuilder<ViewkartExChange>>)delegate(EntityTypeBuilder<ViewkartExChange> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartExChange>(entity.HasNoKey(), "VIEWKartExChange");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartExChange, string>>)((ViewkartExChange e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartExChange, string>>)((ViewkartExChange e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartExChange, int>>)((ViewkartExChange e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewkartExChange, string>>)((ViewkartExChange e) => e.Kind)).HasMaxLength(7).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartExChange, int>>)((ViewkartExChange e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartExChange, string>>)((ViewkartExChange e) => e.Serial)).HasMaxLength(13), "SERIAL");
		});
		modelBuilder.Entity<ViewkartInput>((Action<EntityTypeBuilder<ViewkartInput>>)delegate(EntityTypeBuilder<ViewkartInput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartInput>(entity.HasNoKey(), "VIEWKartInput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartInput, int>>)((ViewkartInput e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.HavalehName)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.Kind)).HasMaxLength(4).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewkartInput, short?>>)((ViewkartInput e) => e.MClose1)), "M_Close1");
			entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.PartName)).HasMaxLength(140);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartInput, decimal?>>)((ViewkartInput e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartInput, int>>)((ViewkartInput e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.Serial)).HasMaxLength(25), "SERIAL");
			entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.Sharh)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewkartInput, string>>)((ViewkartInput e) => e.SourceName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartInput, int>>)((ViewkartInput e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewkartMaterial>((Action<EntityTypeBuilder<ViewkartMaterial>>)delegate(EntityTypeBuilder<ViewkartMaterial> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartMaterial>(entity.HasNoKey(), "VIEWKartMaterial");
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.DocDate)).HasMaxLength(1).IsUnicode(false), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.DocNo)).HasMaxLength(1).IsUnicode(false), "Doc_No");
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.HavalehName)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Kind)).HasMaxLength(8).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.MClose1)).HasMaxLength(1).IsUnicode(false), "M_Close1");
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Partname)).HasMaxLength(1).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartMaterial, decimal?>>)((ViewkartMaterial e) => e.Quan3)), "decimal(18, 2)");
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Seq)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Serial)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.Sharh)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartMaterial, string>>)((ViewkartMaterial e) => e.SourceName)).HasMaxLength(1).IsUnicode(false);
		});
		modelBuilder.Entity<ViewkartOutput>((Action<EntityTypeBuilder<ViewkartOutput>>)delegate(EntityTypeBuilder<ViewkartOutput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartOutput>(entity.HasNoKey(), "VIEWKartOutput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartOutput, int>>)((ViewkartOutput e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.HavalehName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.Kind)).HasMaxLength(5).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewkartOutput, short?>>)((ViewkartOutput e) => e.MClose1)), "M_Close1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewkartOutput, int?>>)((ViewkartOutput e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.PartName)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartOutput, decimal?>>)((ViewkartOutput e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartOutput, int>>)((ViewkartOutput e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.Serial)).HasMaxLength(25), "SERIAL");
			entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.Sharh)).HasMaxLength(100);
			entity.Property<string>((Expression<Func<ViewkartOutput, string>>)((ViewkartOutput e) => e.SourceName)).HasMaxLength(1).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartOutput, int>>)((ViewkartOutput e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewkartReturn>((Action<EntityTypeBuilder<ViewkartReturn>>)delegate(EntityTypeBuilder<ViewkartReturn> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartReturn>(entity.HasNoKey(), "VIEWKartReturn");
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartReturn, int>>)((ViewkartReturn e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.HavalehName)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.Kind)).HasMaxLength(10).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewkartReturn, short?>>)((ViewkartReturn e) => e.MClose1)), "M_Close1");
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.PartName)).HasMaxLength(100);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartReturn, decimal?>>)((ViewkartReturn e) => e.Quan3)), "decimal(9, 2)");
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.Serial)).HasMaxLength(25);
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.Sharh)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartReturn, string>>)((ViewkartReturn e) => e.SourceName)).HasMaxLength(1).IsUnicode(false);
		});
		modelBuilder.Entity<ViewkartReturnBuy>((Action<EntityTypeBuilder<ViewkartReturnBuy>>)delegate(EntityTypeBuilder<ViewkartReturnBuy> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewkartReturnBuy>(entity.HasNoKey(), "VIEWKartReturnBuy");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartReturnBuy, decimal?>>)((ViewkartReturnBuy e) => e.Cost1)), "decimal(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartReturnBuy, int>>)((ViewkartReturnBuy e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.HavalehName)).HasMaxLength(1).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.Kind)).HasMaxLength(12).IsUnicode(false);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewkartReturnBuy, short?>>)((ViewkartReturnBuy e) => e.MClose1)), "M_Close1");
			entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.PartName)).HasMaxLength(140);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartReturnBuy, decimal?>>)((ViewkartReturnBuy e) => e.Quan2)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartReturnBuy, decimal?>>)((ViewkartReturnBuy e) => e.Quan3)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<ViewkartReturnBuy, decimal?>>)((ViewkartReturnBuy e) => e.QuanKoly)), "decimal(9, 2)");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartReturnBuy, int>>)((ViewkartReturnBuy e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.Serial)).HasMaxLength(25), "SERIAL");
			entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.Sharh)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewkartReturnBuy, string>>)((ViewkartReturnBuy e) => e.SourceName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewkartReturnBuy, int>>)((ViewkartReturnBuy e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewlistCodeKala>((Action<EntityTypeBuilder<ViewlistCodeKala>>)delegate(EntityTypeBuilder<ViewlistCodeKala> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewlistCodeKala>(entity.HasNoKey(), "VIEWListCodeKala");
			entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.Dis)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.KindName)).HasMaxLength(6).IsUnicode(false);
			entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.Loc)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewlistCodeKala, double?>>)((ViewlistCodeKala e) => e.SelPrice)), "Sel_Price");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.TechNo)).HasMaxLength(10), "Tech_No");
			entity.Property<string>((Expression<Func<ViewlistCodeKala, string>>)((ViewlistCodeKala e) => e.UnitName)).HasMaxLength(50);
		});
		modelBuilder.Entity<ViewlistPart1>((Action<EntityTypeBuilder<ViewlistPart1>>)delegate(EntityTypeBuilder<ViewlistPart1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewlistPart1>(entity.HasNoKey(), "VIEWListPart1");
			entity.Property<string>((Expression<Func<ViewlistPart1, string>>)((ViewlistPart1 e) => e.Dis)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewlistPriceKala>((Action<EntityTypeBuilder<ViewlistPriceKala>>)delegate(EntityTypeBuilder<ViewlistPriceKala> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewlistPriceKala>(entity.HasNoKey(), "VIEWListPriceKala");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewlistPriceKala, double?>>)((ViewlistPriceKala e) => e.ConfQuan)), "CONF_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewlistPriceKala, double?>>)((ViewlistPriceKala e) => e.Cost)), "COST");
			entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.Country)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewlistPriceKala, int>>)((ViewlistPriceKala e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.Loc)).HasMaxLength(22);
			entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.Maker)).HasMaxLength(15);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewlistPriceKala, double?>>)((ViewlistPriceKala e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewlistPriceKala, int>>)((ViewlistPriceKala e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.ShopName)).HasMaxLength(140), "Shop_Name");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewlistPriceKala, int>>)((ViewlistPriceKala e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.TechNo)).HasMaxLength(15), "Tech_No");
			entity.Property<string>((Expression<Func<ViewlistPriceKala, string>>)((ViewlistPriceKala e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewlistpart2>((Action<EntityTypeBuilder<Viewlistpart2>>)delegate(EntityTypeBuilder<Viewlistpart2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewlistpart2>(entity.HasNoKey(), "VIEWListpart2");
			entity.Property<string>((Expression<Func<Viewlistpart2, string>>)((Viewlistpart2 e) => e.Dis)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewmainAccKart>((Action<EntityTypeBuilder<ViewmainAccKart>>)delegate(EntityTypeBuilder<ViewmainAccKart> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewmainAccKart>(entity.HasNoKey(), "VIEWMainAccKart");
			entity.Property<string>((Expression<Func<ViewmainAccKart, string>>)((ViewmainAccKart e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewmainAccKart, string>>)((ViewmainAccKart e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewmainAccKart, string>>)((ViewmainAccKart e) => e.Kind)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewmainAccKart, string>>)((ViewmainAccKart e) => e.Loc)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewmainAccKart, string>>)((ViewmainAccKart e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewmainKartAnbar>((Action<EntityTypeBuilder<ViewmainKartAnbar>>)delegate(EntityTypeBuilder<ViewmainKartAnbar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewmainKartAnbar>(entity.HasNoKey(), "VIEWMainKartAnbar");
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.Kind)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.Loc)).HasMaxLength(6);
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.StoreName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewmainKartAnbar, string>>)((ViewmainKartAnbar e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewordPoint>((Action<EntityTypeBuilder<ViewordPoint>>)delegate(EntityTypeBuilder<ViewordPoint> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewordPoint>(entity.HasNoKey(), "VIEWOrdPoint");
			entity.Property<string>((Expression<Func<ViewordPoint, string>>)((ViewordPoint e) => e.Code)).HasMaxLength(20);
			entity.Property<string>((Expression<Func<ViewordPoint, string>>)((ViewordPoint e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewordPoint, double?>>)((ViewordPoint e) => e.OrdPoint)), "Ord_Point");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewordPoint, double?>>)((ViewordPoint e) => e.OrdQuan)), "Ord_Quan");
			entity.Property<string>((Expression<Func<ViewordPoint, string>>)((ViewordPoint e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewoutput>((Action<EntityTypeBuilder<Viewoutput>>)delegate(EntityTypeBuilder<Viewoutput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewoutput>(entity.HasNoKey(), "VIEWOutput");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewoutput, short?>>)((Viewoutput e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.Discount)), "DISCOUNT");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewoutput, int>>)((Viewoutput e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.FactorC)), "Factor_C");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.FactorDat)).HasMaxLength(10), "FACTOR_DAT");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.FactorNo)), "FACTOR_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.FactorP)), "Factor_P");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.FactorQ)), "Factor_Q");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Gcode)).HasMaxLength(50), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Gzcode)).HasMaxLength(50), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Gzzcode)).HasMaxLength(50), "GZZCode");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.HavalehName)).HasMaxLength(30);
			entity.Property<long>((Expression<Func<Viewoutput, long>>)((Viewoutput e) => e.IdNumber)).ValueGeneratedOnAdd();
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewoutput, short?>>)((Viewoutput e) => e.MClose)), "M_CLOSE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.MaintCode)).HasMaxLength(10), "MAINT_CODE");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Mogeat)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.NewCost)), "NEW_COST");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.OutQuan)), "OUT_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.PishNo)), "PISH_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Project)), "PROJECT");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.ProjectName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewoutput, short?>>)((Viewoutput e) => e.Quality)), "QUALITY");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.Quan2)), "QUAN2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.RegDate)).HasMaxLength(10), "REG_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.ReqDate)).HasMaxLength(10), "REQ_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.ReqNo)), "REQ_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewoutput, double?>>)((Viewoutput e) => e.ReqQuan)), "REQ_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<byte?>(entity.Property<byte?>((Expression<Func<Viewoutput, byte?>>)((Viewoutput e) => e.Sapre3)), "SAPRE3");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Sayer)), "SAYER");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewoutput, int>>)((Viewoutput e) => e.Seq)), "SEQ");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Serial)).HasMaxLength(13), "SERIAL");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Shahr)), "SHAHR");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.Sharh)).HasMaxLength(50), "SHARH");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.ShopCode)), "SHOP_CODE");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.ShopName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewoutput, int>>)((Viewoutput e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.StoreName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewoutput, int?>>)((Viewoutput e) => e.Transport)), "TRANSPORT");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewoutput, short?>>)((Viewoutput e) => e.Type)), "TYPE");
			entity.Property<string>((Expression<Func<Viewoutput, string>>)((Viewoutput e) => e.UnitName)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<Viewoutput, short?>>)((Viewoutput e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<ViewoutputSumCode>((Action<EntityTypeBuilder<ViewoutputSumCode>>)delegate(EntityTypeBuilder<ViewoutputSumCode> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewoutputSumCode>(entity.HasNoKey(), "VIEWOutputSumCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewoutputSumCode, string>>)((ViewoutputSumCode e) => e.Code)).HasMaxLength(20), "CODE");
			entity.Property<string>((Expression<Func<ViewoutputSumCode, string>>)((ViewoutputSumCode e) => e.KalaName)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<ViewoutputSumCode, string>>)((ViewoutputSumCode e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewpart>((Action<EntityTypeBuilder<Viewpart>>)delegate(EntityTypeBuilder<Viewpart> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewpart>(entity.HasNoKey(), "VIEWParts");
			entity.Property<string>((Expression<Func<Viewpart, string>>)((Viewpart e) => e.Dis)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Viewpart, decimal?>>)((Viewpart e) => e.Kol)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Viewpart, decimal?>>)((Viewpart e) => e.Moeen)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Viewpart, decimal?>>)((Viewpart e) => e.Part)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewpart, int?>>)((Viewpart e) => e.Sw)), "SW");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Viewpart, decimal?>>)((Viewpart e) => e.Taf1)), "numeric(18, 0)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(entity.Property<decimal?>((Expression<Func<Viewpart, decimal?>>)((Viewpart e) => e.Taf2)), "numeric(18, 0)");
		});
		modelBuilder.Entity<ViewpartHazineh1>((Action<EntityTypeBuilder<ViewpartHazineh1>>)delegate(EntityTypeBuilder<ViewpartHazineh1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewpartHazineh1>(entity.HasNoKey(), "VIEWPartHazineh1");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewpartHazineh1, short?>>)((ViewpartHazineh1 e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewpartHazineh1, int?>>)((ViewpartHazineh1 e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewpartHazineh1, string>>)((ViewpartHazineh1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewpartHazineh1, int?>>)((ViewpartHazineh1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewpartHazineh1, int?>>)((ViewpartHazineh1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewpartHazineh1, string>>)((ViewpartHazineh1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewpartHazineh1, int>>)((ViewpartHazineh1 e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewpartHazineh1, short?>>)((ViewpartHazineh1 e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<ViewpartHazineh2>((Action<EntityTypeBuilder<ViewpartHazineh2>>)delegate(EntityTypeBuilder<ViewpartHazineh2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewpartHazineh2>(entity.HasNoKey(), "VIEWpartHazineh2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewpartHazineh2, string>>)((ViewpartHazineh2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			entity.Property<string>((Expression<Func<ViewpartHazineh2, string>>)((ViewpartHazineh2 e) => e.PartName)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewprjOutput>((Action<EntityTypeBuilder<ViewprjOutput>>)delegate(EntityTypeBuilder<ViewprjOutput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewprjOutput>(entity.HasNoKey(), "VIEWPrjOutput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.Code)).HasMaxLength(20), "CODE");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewprjOutput, double?>>)((ViewprjOutput e) => e.Cost)), "COST");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewprjOutput, int>>)((ViewprjOutput e) => e.DocNo)), "DOC_NO");
			entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.Loc)).HasMaxLength(6);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.MaintCode)).HasMaxLength(10), "Maint_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewprjOutput, double?>>)((ViewprjOutput e) => e.OutQuan)), "OUT_QUAN");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewprjOutput, int?>>)((ViewprjOutput e) => e.Part)), "PART");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewprjOutput, double?>>)((ViewprjOutput e) => e.Price)), "PRICE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewprjOutput, int?>>)((ViewprjOutput e) => e.Project)), "PROJECT");
			entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.ProjectName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewprjOutput, int>>)((ViewprjOutput e) => e.Store)), "STORE");
			entity.Property<string>((Expression<Func<ViewprjOutput, string>>)((ViewprjOutput e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewprjReturn>((Action<EntityTypeBuilder<ViewprjReturn>>)delegate(EntityTypeBuilder<ViewprjReturn> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewprjReturn>(entity.HasNoKey(), "VIEWPrjReturn");
			entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewprjReturn, int>>)((ViewprjReturn e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.Loc)).HasMaxLength(22);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.MaintCode)).HasMaxLength(30), "Maint_Code");
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewprjReturn, double?>>)((ViewprjReturn e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.ProjectName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewprjReturn, string>>)((ViewprjReturn e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewprjSumMasraf1>((Action<EntityTypeBuilder<ViewprjSumMasraf1>>)delegate(EntityTypeBuilder<ViewprjSumMasraf1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewprjSumMasraf1>(entity.HasNoKey(), "VIEWPrjSumMasraf1");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewprjSumMasraf1, int?>>)((ViewprjSumMasraf1 e) => e.Project)), "PROJECT");
			entity.Property<string>((Expression<Func<ViewprjSumMasraf1, string>>)((ViewprjSumMasraf1 e) => e.ProjectName)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewprjSumMasraf2>((Action<EntityTypeBuilder<ViewprjSumMasraf2>>)delegate(EntityTypeBuilder<ViewprjSumMasraf2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewprjSumMasraf2>(entity.HasNoKey(), "VIEWPrjSumMasraf2");
			entity.Property<string>((Expression<Func<ViewprjSumMasraf2, string>>)((ViewprjSumMasraf2 e) => e.ProjectName)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewrequestKala>((Action<EntityTypeBuilder<ViewrequestKala>>)delegate(EntityTypeBuilder<ViewrequestKala> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewrequestKala>(entity.HasNoKey(), "VIEWRequestKala");
			entity.Property<string>((Expression<Func<ViewrequestKala, string>>)((ViewrequestKala e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewrequestKala, double?>>)((ViewrequestKala e) => e.ConfQuan)), "Conf_Quan");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewrequestKala, string>>)((ViewrequestKala e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewrequestKala, int?>>)((ViewrequestKala e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewrequestKala, string>>)((ViewrequestKala e) => e.KalaName)).HasMaxLength(50);
			RelationalPropertyBuilderExtensions.HasColumnName<bool?>(entity.Property<bool?>((Expression<Func<ViewrequestKala, bool?>>)((ViewrequestKala e) => e.MClose)), "M_Close");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewrequestKala, int?>>)((ViewrequestKala e) => e.Part)), "part");
			entity.Property<string>((Expression<Func<ViewrequestKala, string>>)((ViewrequestKala e) => e.PartName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewrequestKala, string>>)((ViewrequestKala e) => e.Unitname)).HasMaxLength(20);
		});
		modelBuilder.Entity<Viewreturn>((Action<EntityTypeBuilder<Viewreturn>>)delegate(EntityTypeBuilder<Viewreturn> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<Viewreturn>(entity.HasNoKey(), "VIEWReturn");
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<Viewreturn, int>>)((Viewreturn e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.Loc)).HasMaxLength(22);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<Viewreturn, double?>>)((Viewreturn e) => e.OutQuan)), "Out_Quan");
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.Serial)).HasMaxLength(13);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<Viewreturn, int?>>)((Viewreturn e) => e.ShopCode)), "Shop_Code");
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.SourceName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<Viewreturn, string>>)((Viewreturn e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewreturnMegdari>((Action<EntityTypeBuilder<ViewreturnMegdari>>)delegate(EntityTypeBuilder<ViewreturnMegdari> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewreturnMegdari>(entity.HasNoKey(), "VIEWReturnMegdari");
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.Code)).HasMaxLength(20);
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewreturnMegdari, decimal>>)((ViewreturnMegdari e) => e.Cost)), "numeric(1, 1)");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.DocDate)).HasMaxLength(10), "Doc_Date");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewreturnMegdari, int>>)((ViewreturnMegdari e) => e.DocNo)), "Doc_No");
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.KalaName)).HasMaxLength(200);
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.Loc)).HasMaxLength(22);
			RelationalPropertyBuilderExtensions.HasColumnName<double?>(entity.Property<double?>((Expression<Func<ViewreturnMegdari, double?>>)((ViewreturnMegdari e) => e.OutQuan)), "Out_Quan");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(entity.Property<decimal>((Expression<Func<ViewreturnMegdari, decimal>>)((ViewreturnMegdari e) => e.Price)), "numeric(1, 1)");
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.Serial)).HasMaxLength(13);
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewreturnMegdari, int?>>)((ViewreturnMegdari e) => e.ShopCode)), "Shop_Code");
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.SourceName)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<ViewreturnMegdari, string>>)((ViewreturnMegdari e) => e.UnitName)).HasMaxLength(20);
		});
		modelBuilder.Entity<ViewsarjamHazineh1>((Action<EntityTypeBuilder<ViewsarjamHazineh1>>)delegate(EntityTypeBuilder<ViewsarjamHazineh1> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewsarjamHazineh1>(entity.HasNoKey(), "VIEWSarjamHazineh1");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewsarjamHazineh1, short?>>)((ViewsarjamHazineh1 e) => e.Auxi)), "AUXI");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsarjamHazineh1, int?>>)((ViewsarjamHazineh1 e) => e.Bujet)), "BUJET");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewsarjamHazineh1, string>>)((ViewsarjamHazineh1 e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsarjamHazineh1, int?>>)((ViewsarjamHazineh1 e) => e.Kind)), "KIND");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsarjamHazineh1, int?>>)((ViewsarjamHazineh1 e) => e.Part)), "PART");
			entity.Property<string>((Expression<Func<ViewsarjamHazineh1, string>>)((ViewsarjamHazineh1 e) => e.PartName)).HasMaxLength(30);
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewsarjamHazineh1, int>>)((ViewsarjamHazineh1 e) => e.Store)), "STORE");
			RelationalPropertyBuilderExtensions.HasColumnName<short?>(entity.Property<short?>((Expression<Func<ViewsarjamHazineh1, short?>>)((ViewsarjamHazineh1 e) => e.Univ)), "UNIV");
		});
		modelBuilder.Entity<ViewsarjamHazineh2>((Action<EntityTypeBuilder<ViewsarjamHazineh2>>)delegate(EntityTypeBuilder<ViewsarjamHazineh2> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewsarjamHazineh2>(entity.HasNoKey(), "VIEWSarjamHazineh2");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewsarjamHazineh2, string>>)((ViewsarjamHazineh2 e) => e.DocDate)).HasMaxLength(50), "Doc_Date");
			entity.Property<string>((Expression<Func<ViewsarjamHazineh2, string>>)((ViewsarjamHazineh2 e) => e.PartName)).HasMaxLength(30);
		});
		modelBuilder.Entity<ViewsumInput>((Action<EntityTypeBuilder<ViewsumInput>>)delegate(EntityTypeBuilder<ViewsumInput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewsumInput>(entity.HasNoKey(), "VIEWSumInput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewsumInput, string>>)((ViewsumInput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsumInput, int?>>)((ViewsumInput e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsumInput, int?>>)((ViewsumInput e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewsumOutput>((Action<EntityTypeBuilder<ViewsumOutput>>)delegate(EntityTypeBuilder<ViewsumOutput> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewsumOutput>(entity.HasNoKey(), "VIEWSumOutput");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewsumOutput, string>>)((ViewsumOutput e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewsumOutput, int>>)((ViewsumOutput e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int>(entity.Property<int>((Expression<Func<ViewsumOutput, int>>)((ViewsumOutput e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewsumReturn>((Action<EntityTypeBuilder<ViewsumReturn>>)delegate(EntityTypeBuilder<ViewsumReturn> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewsumReturn>(entity.HasNoKey(), "VIEWSumReturn");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewsumReturn, string>>)((ViewsumReturn e) => e.DocDate)).HasMaxLength(10), "DOC_DATE");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsumReturn, int?>>)((ViewsumReturn e) => e.DocNo)), "DOC_NO");
			RelationalPropertyBuilderExtensions.HasColumnName<int?>(entity.Property<int?>((Expression<Func<ViewsumReturn, int?>>)((ViewsumReturn e) => e.Store)), "STORE");
		});
		modelBuilder.Entity<ViewtarazAnbar>((Action<EntityTypeBuilder<ViewtarazAnbar>>)delegate(EntityTypeBuilder<ViewtarazAnbar> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewtarazAnbar>(entity.HasNoKey(), "VIEWTarazAnbar");
			entity.Property<string>((Expression<Func<ViewtarazAnbar, string>>)((ViewtarazAnbar e) => e.Dis)).HasMaxLength(50);
		});
		modelBuilder.Entity<ViewtarazGroh>((Action<EntityTypeBuilder<ViewtarazGroh>>)delegate(EntityTypeBuilder<ViewtarazGroh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewtarazGroh>(entity.HasNoKey(), "VIEWTarazGroh");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazGroh, string>>)((ViewtarazGroh e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazGroh, string>>)((ViewtarazGroh e) => e.GcodeName)).HasMaxLength(50), "GCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazGroh, string>>)((ViewtarazGroh e) => e.Gzcode)).HasMaxLength(3), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazGroh, string>>)((ViewtarazGroh e) => e.GzcodeName)).HasMaxLength(70), "GZCodeName");
			entity.Property<string>((Expression<Func<ViewtarazGroh, string>>)((ViewtarazGroh e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<ViewtarazTabaghe>((Action<EntityTypeBuilder<ViewtarazTabaghe>>)delegate(EntityTypeBuilder<ViewtarazTabaghe> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewtarazTabaghe>(entity.HasNoKey(), "VIEWTarazTabaghe");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazTabaghe, string>>)((ViewtarazTabaghe e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazTabaghe, string>>)((ViewtarazTabaghe e) => e.GcodeName)).HasMaxLength(50), "GCodeName");
			entity.Property<string>((Expression<Func<ViewtarazTabaghe, string>>)((ViewtarazTabaghe e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<ViewtarazZirGroh>((Action<EntityTypeBuilder<ViewtarazZirGroh>>)delegate(EntityTypeBuilder<ViewtarazZirGroh> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToView<ViewtarazZirGroh>(entity.HasNoKey(), "VIEWTarazZirGroh");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.Gcode)).HasMaxLength(3), "GCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.GcodeName)).HasMaxLength(50), "GCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.Gzcode)).HasMaxLength(3), "GZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.GzcodeName)).HasMaxLength(70), "GZCodeName");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.Gzzcode)).HasMaxLength(7), "GZZCode");
			RelationalPropertyBuilderExtensions.HasColumnName<string>(entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.GzzcodeName)).HasMaxLength(70), "GZZCodeName");
			entity.Property<string>((Expression<Func<ViewtarazZirGroh, string>>)((ViewtarazZirGroh e) => e.StoreName)).HasMaxLength(50);
		});
		modelBuilder.Entity<XlsTable>((Action<EntityTypeBuilder<XlsTable>>)delegate(EntityTypeBuilder<XlsTable> entity)
		{
			RelationalEntityTypeBuilderExtensions.ToTable<XlsTable>(entity.HasNoKey(), "XlsTable");
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field1)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field10)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field11)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field12)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field13)).HasMaxLength(30);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field14)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field15)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field16)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field17)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field18)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field19)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field2)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field20)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field21)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field22)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field23)).HasMaxLength(50);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field3)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field4)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field5)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field6)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field7)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field8)).HasMaxLength(15);
			entity.Property<string>((Expression<Func<XlsTable, string>>)((XlsTable e) => e.Field9)).HasMaxLength(15);
			entity.Property<long>((Expression<Func<XlsTable, long>>)((XlsTable e) => e.IdNumber)).ValueGeneratedOnAdd();
		});
	}
}
