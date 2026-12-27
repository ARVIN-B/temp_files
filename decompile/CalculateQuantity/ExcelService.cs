using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using CalculateQuantity.Data;
using CalculateQuantity.Models.Tolid;
using Syncfusion.XlsIO;

namespace CalculateQuantity;

public class ExcelService
{
	public MemoryStream CreateExcel(List<ProductionInfo> chequeInfos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ExcelEngine excelEngine = new ExcelEngine();
		try
		{
			IApplication application = excelEngine.get_Excel();
			application.set_DefaultVersion((ExcelVersion)5);
			IWorkbook workbook = application.get_Workbooks().Create(1);
			IWorksheet worksheet = workbook.get_Worksheets().get_Item(0);
			DataTable table = SampleDataTable(chequeInfos);
			worksheet.ImportDataTable(table, true, 1, 1);
			worksheet.get_UsedRange().AutofitColumns();
			using MemoryStream stream = new MemoryStream();
			workbook.SaveAs((Stream)stream);
			return stream;
		}
		finally
		{
			((IDisposable)excelEngine)?.Dispose();
		}
	}

	private DataTable SampleDataTable(List<ProductionInfo> chequeInfos)
	{
		DataTable reports = new DataTable();
		reports.Columns.Add("ردیف", typeof(int));
		reports.Columns.Add("نام محصول", typeof(string));
		reports.Columns.Add("مقدار برنامه ریزی", typeof(decimal));
		reports.Columns.Add("مقدار تولید", typeof(decimal));
		reports.Columns.Add("مقدار منطبق", typeof(decimal));
		reports.Columns.Add("درصد نامنطبق", typeof(decimal));
		reports.Columns.Add("درصد تحقق برنامه", typeof(decimal));
		foreach (ProductionInfo item in chequeInfos)
		{
			reports.Rows.Add(decimal.Round(item.Radif, 3), item.ProductName, decimal.Round(item.DiongQty, 3), decimal.Round(item.RealQty, 3), decimal.Round(item.OkQty, 3), decimal.Round(item.NotQkQtyPercent, 3), decimal.Round(item.ProgramCompletionRate, 3));
		}
		return reports;
	}

	public MemoryStream CreateExcel(List<TblShftStop> chequeInfos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ExcelEngine excelEngine = new ExcelEngine();
		try
		{
			IApplication application = excelEngine.get_Excel();
			application.set_DefaultVersion((ExcelVersion)5);
			IWorkbook workbook = application.get_Workbooks().Create(1);
			IWorksheet worksheet = workbook.get_Worksheets().get_Item(0);
			DataTable table = SampleDataTable(chequeInfos);
			worksheet.ImportDataTable(table, true, 1, 1);
			worksheet.get_UsedRange().AutofitColumns();
			using MemoryStream stream = new MemoryStream();
			workbook.SaveAs((Stream)stream);
			return stream;
		}
		finally
		{
			((IDisposable)excelEngine)?.Dispose();
		}
	}

	private DataTable SampleDataTable(List<TblShftStop> tblShftStops)
	{
		DataTable reports = new DataTable();
		reports.Columns.Add("ردیف", typeof(int));
		reports.Columns.Add("نوع توقف", typeof(string));
		reports.Columns.Add("تاریخ", typeof(string));
		reports.Columns.Add("مدت زمان", typeof(string));
		reports.Columns.Add("شماره برنامه", typeof(string));
		reports.Columns.Add("توضیحات", typeof(string));
		foreach (TblShftStop item in tblShftStops)
		{
			reports.Rows.Add(reports.Columns.Count + 1, item.StopName, item.DoingDate.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa")), decimal.Round(item.Hours.GetValueOrDefault(), 2), item.ProgramId, item.Description);
		}
		return reports;
	}

	public MemoryStream CreateExcel(List<WasteInfo> chequeInfos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ExcelEngine excelEngine = new ExcelEngine();
		try
		{
			IApplication application = excelEngine.get_Excel();
			application.set_DefaultVersion((ExcelVersion)5);
			IWorkbook workbook = application.get_Workbooks().Create(1);
			IWorksheet worksheet = workbook.get_Worksheets().get_Item(0);
			DataTable table = SampleDataTable(chequeInfos);
			worksheet.ImportDataTable(table, true, 1, 1);
			worksheet.get_UsedRange().AutofitColumns();
			using MemoryStream stream = new MemoryStream();
			workbook.SaveAs((Stream)stream);
			return stream;
		}
		finally
		{
			((IDisposable)excelEngine)?.Dispose();
		}
	}

	private DataTable SampleDataTable(List<WasteInfo> chequeInfos)
	{
		DataTable reports = new DataTable();
		reports.Columns.Add("ردیف", typeof(int));
		reports.Columns.Add("نام محصول", typeof(string));
		reports.Columns.Add("نوع ضایعات", typeof(string));
		reports.Columns.Add("مقدار ضایعات", typeof(decimal));
		reports.Columns.Add("واحد ضایعات", typeof(string));
		reports.Columns.Add("درصد ضایعات", typeof(decimal));
		reports.Columns.Add("درصد ضایعات به کل", typeof(decimal));
		foreach (WasteInfo item in chequeInfos)
		{
			reports.Rows.Add(decimal.Round(item.Radif, 3), item.ProductName, item.WasteName, decimal.Round(item.Qty, 3), item.WasteUnit, decimal.Round(item.QtyPercent, 3), decimal.Round(item.QtyPercentToTotal, 3));
		}
		return reports;
	}
}
