#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""محاسبه موجودی ابتدای یک تاریخ از روی موجودی فعلی و اسناد ورود/خروج.

فرمول: موجودی ابتدای دوره = موجودی فعلی + حواله خروج - رسید ورود

این برنامه فقط از کتابخانه‌های استاندارد پایتون استفاده می‌کند و فایل‌های اصلی
را تغییر نمی‌دهد. خروجی‌ها در پوشه output_opening_... کنار همین اسکریپت ساخته می‌شوند.
"""

from __future__ import annotations

import argparse
import csv
import posixpath
import re
import sys
import zipfile
from collections import defaultdict
from decimal import Decimal, InvalidOperation
from pathlib import Path
import xml.etree.ElementTree as ET

BASE_DIR = Path(__file__).resolve().parent

# کد انبارِ درج‌شده در اسناد -> فایل موجودی همان انبار
# فایل warehouse1 در ستون «انبار» گروه کالا را دارد، نه کد عددی انبار؛
# ارتباط آن با انبار 1 از تطبیق کد کالاهای اسناد به دست آمده است.
WAREHOUSES = {
    "1": "warehouse1.xlsx",
    "2": "warehouse2.xlsx",
    "4": "warehouse3.xlsx",
}
ISSUE_FILE = "حواله خروج انبار ها.xlsx"
RECEIPT_FILE = "رسید انبار همه انبارها.xlsx"
PRICE_FILE_4 = "4.xlsx"
PRICE_FILE_15 = "15.xlsx"

MAIN_NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
DOC_REL_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
PKG_REL_NS = "http://schemas.openxmlformats.org/package/2006/relationships"
NS = {"m": MAIN_NS, "r": DOC_REL_NS, "p": PKG_REL_NS}
ZERO = Decimal("0")

DIGIT_TRANSLATION = str.maketrans(
    "۰۱۲۳۴۵۶۷۸۹٠١٢٣٤٥٦٧٨٩",
    "01234567890123456789",
)


def normalize_text(value) -> str:
    """Normalize Persian/Arabic header text and remove invisible spacing."""
    if value is None:
        return ""
    text = str(value).strip().translate(DIGIT_TRANSLATION)
    text = text.replace("ي", "ی").replace("ك", "ک")
    text = text.replace("\u200c", "").replace("\u200f", "")
    return re.sub(r"\s+", "", text)


def normalize_code(value) -> str:
    if value is None:
        return ""
    text = str(value).strip().translate(DIGIT_TRANSLATION)
    text = text.replace("ي", "ی").replace("ك", "ک")
    # بعضی ابزارها عدد صحیح اکسل را به صورت 123.0 نشان می‌دهند.
    if re.fullmatch(r"\d+\.0", text):
        text = text[:-2]
    return text


def to_decimal(value) -> Decimal:
    if value is None:
        return ZERO
    text = str(value).strip().translate(DIGIT_TRANSLATION)
    text = text.replace("٬", "").replace(",", "").replace("٫", ".")
    if not text:
        return ZERO
    try:
        return Decimal(text)
    except InvalidOperation as exc:
        raise ValueError(f"مقدار عددی نامعتبر است: {value!r}") from exc


def decimal_text(value: Decimal) -> str:
    """A clean decimal string accepted as an Excel numeric cell value."""
    text = format(value, "f")
    if "." in text:
        text = text.rstrip("0").rstrip(".")
    return text or "0"


def parse_jalali_date(value):
    """Return (year, month, day), or None for an empty date."""
    if value is None or not str(value).strip():
        return None
    text = str(value).strip().translate(DIGIT_TRANSLATION)
    text = text.split()[0].replace("-", "/").replace(".", "/").replace("\\", "/")
    parts = text.split("/")
    if len(parts) != 3 or not all(p.isdigit() for p in parts):
        raise ValueError(f"تاریخ نامعتبر: {value!r}")
    year, month, day = map(int, parts)
    if not (1 <= month <= 12 and 1 <= day <= 31):
        raise ValueError(f"تاریخ نامعتبر: {value!r}")
    return year, month, day


def col_number(cell_ref: str) -> int:
    match = re.match(r"([A-Z]+)", cell_ref or "")
    if not match:
        return 0
    result = 0
    for char in match.group(1):
        result = result * 26 + ord(char) - 64
    return result


def read_cell_value(cell: ET.Element, shared_strings: list[str]):
    cell_type = cell.get("t", "")
    if cell_type == "inlineStr":
        return "".join(node.text or "" for node in cell.findall(".//m:t", NS))

    value_node = cell.find("m:v", NS)
    raw = "" if value_node is None or value_node.text is None else value_node.text
    if cell_type == "s" and raw:
        try:
            return shared_strings[int(raw)]
        except (ValueError, IndexError):
            raise ValueError(f"شماره Shared String نامعتبر در فایل: {raw}")
    return raw


def load_xlsx(path: Path):
    """Read the first worksheet using Python's standard zip/XML modules."""
    if not path.exists():
        raise FileNotFoundError(f"فایل پیدا نشد: {path}")

    with zipfile.ZipFile(path, "r") as archive:
        names = set(archive.namelist())
        if "xl/workbook.xml" not in names or "xl/_rels/workbook.xml.rels" not in names:
            raise ValueError(f"ساختار فایل Excel معتبر نیست: {path.name}")

        shared_strings = []
        if "xl/sharedStrings.xml" in names:
            shared_root = ET.fromstring(archive.read("xl/sharedStrings.xml"))
            for item in shared_root.findall("m:si", NS):
                shared_strings.append(
                    "".join(t.text or "" for t in item.findall(".//m:t", NS))
                )

        workbook_root = ET.fromstring(archive.read("xl/workbook.xml"))
        rels_root = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        relationships = {
            rel.get("Id"): rel.get("Target")
            for rel in rels_root.findall("p:Relationship", NS)
        }

        sheet_nodes = workbook_root.findall("m:sheets/m:sheet", NS)
        if not sheet_nodes:
            raise ValueError(f"هیچ شیتی در فایل وجود ندارد: {path.name}")
        sheet = sheet_nodes[0]
        rel_id = sheet.get(f"{{{DOC_REL_NS}}}id")
        target = relationships.get(rel_id)
        if not target:
            raise ValueError(f"مسیر شیت اول در فایل پیدا نشد: {path.name}")
        sheet_path = (
            target.lstrip("/")
            if target.startswith("/")
            else posixpath.normpath(posixpath.join("xl", target))
        )
        if sheet_path not in names:
            raise ValueError(f"فایل XML شیت پیدا نشد ({sheet_path}) در {path.name}")

        sheet_xml = archive.read(sheet_path)
        sheet_root = ET.fromstring(sheet_xml)
        sheet_data = sheet_root.find("m:sheetData", NS)
        if sheet_data is None:
            raise ValueError(f"sheetData در فایل پیدا نشد: {path.name}")

        rows = []
        for row_node in sheet_data.findall("m:row", NS):
            row_number = int(row_node.get("r", str(len(rows) + 1)))
            values = {}
            for cell in row_node.findall("m:c", NS):
                ref = cell.get("r", "")
                col_match = re.match(r"([A-Z]+)", ref)
                if col_match:
                    values[col_match.group(1)] = read_cell_value(cell, shared_strings)
            rows.append({"row_number": row_number, "values": values})

    if not rows:
        raise ValueError(f"فایل خالی است: {path.name}")
    return {
        "sheet_path": sheet_path,
        "sheet_xml": sheet_xml,
        "rows": rows,
        "sheet_name": sheet.get("name", "Sheet1"),
    }


def header_columns(rows, required_headers, filename):
    headers = rows[0]["values"]
    found = {normalize_text(value): col for col, value in headers.items()}
    result = {}
    for key, label in required_headers.items():
        normalized = normalize_text(label)
        if normalized not in found:
            raise ValueError(
                f"ستون «{label}» در ردیف اول فایل {filename} پیدا نشد. "
                f"ستون‌های دیده‌شده: {list(headers.values())}"
            )
        result[key] = found[normalized]
    return result


def load_price_map(path: Path, amount_header: str):
    """Load item prices by global item code; flag conflicting duplicate rows."""
    book = load_xlsx(path)
    cols = header_columns(
        book["rows"],
        {"code": "کدکالا", "name": "نام کالا", "amount": amount_header},
        path.name,
    )
    prices = {}
    conflicts = {}
    for row in book["rows"][1:]:
        code = normalize_code(row_value(row, cols["code"]))
        if not code:
            continue
        raw_amount = row_value(row, cols["amount"])
        if raw_amount is None or not str(raw_amount).strip():
            continue
        name = str(row_value(row, cols["name"])).strip()
        try:
            amount = to_decimal(raw_amount)
        except ValueError as exc:
            conflicts[code] = {
                "name": name,
                "row": row["row_number"],
                "amount1": str(raw_amount),
                "amount2": "",
                "status": f"مبلغ قیمت نامعتبر در {path.name}: {exc}",
            }
            prices.pop(code, None)
            continue
        if code in conflicts:
            continue
        if code in prices and prices[code]["amount"] != amount:
            conflicts[code] = {
                "name": name or prices[code]["name"],
                "row": row["row_number"],
                "amount1": decimal_text(prices[code]["amount"]),
                "amount2": decimal_text(amount),
                "status": f"برای این کد در فایل {path.name} چند مبلغ متفاوت ثبت شده؛ قیمت اعمال نشد",
            }
            prices.pop(code, None)
            continue
        prices[code] = {
            "amount": amount,
            "name": name,
            "row": row["row_number"],
        }
    return prices, conflicts


def replace_numeric_cell(xml_bytes: bytes, cell_ref: str, value: Decimal) -> bytes:
    """Change one numeric <v> without reserializing the whole worksheet XML."""
    ref = re.escape(cell_ref.encode("ascii"))
    cell_pattern = re.compile(
        rb'(<c\b(?=[^>]*\br="' + ref + rb'")[^>]*>)(.*?)(</c>)',
        re.DOTALL,
    )
    match = cell_pattern.search(xml_bytes)
    number = decimal_text(value).encode("ascii")

    if match:
        opening, body, closing = match.groups()
        if re.search(rb"<f(?:\s|>)", body):
            raise ValueError(
                f"سلول {cell_ref} فرمول دارد؛ برای جلوگیری از تخریب فرمول متوقف شد."
            )
        value_pattern = re.compile(rb"(<v(?:\s[^>]*)?>)(.*?)(</v>)", re.DOTALL)
        value_match = value_pattern.search(body)
        if value_match:
            body = value_pattern.sub(
                lambda m: m.group(1) + number + m.group(3), body, count=1
            )
        else:
            body += b"<v>" + number + b"</v>"
        return (
            xml_bytes[: match.start()]
            + opening
            + body
            + closing
            + xml_bytes[match.end() :]
        )

    # Handle a self-closing but existing cell, if Excel omitted its empty value node.
    self_closing = re.compile(
        rb'<c\b(?=[^>]*\br="' + ref + rb'")[^>]*/>',
        re.DOTALL,
    )
    match = self_closing.search(xml_bytes)
    if match:
        tag = match.group(0)
        tag = tag[:-2] + b"><v>" + number + b"</v></c>"
        return xml_bytes[: match.start()] + tag + xml_bytes[match.end() :]

    raise ValueError(f"سلول {cell_ref} در XML فایل موجود نیست؛ فایل تغییری نکرد.")


def _cell_style(xml_bytes: bytes, cell_ref: str) -> bytes:
    ref = re.escape(cell_ref.encode("ascii"))
    match = re.search(
        rb'<c\b(?=[^>]*\br="' + ref + rb'")[^>]*>',
        xml_bytes,
    )
    if not match:
        return b""

    style = re.search(rb'\bs="([^"]+)"', match.group(0))
    return b' s="' + style.group(1) + b'"' if style else b""


def _append_cell_to_row(xml_bytes: bytes, row_number: int, cell_xml: bytes) -> bytes:
    row_ref = str(row_number).encode("ascii")
    pattern = re.compile(
        rb'(<row\b(?=[^>]*\br="' + row_ref + rb'")[^>]*>)(.*?)(</row>)',
        re.DOTALL,
    )
    match = pattern.search(xml_bytes)

    if not match:
        raise ValueError(f"ردیف {row_number} در فایل Excel پیدا نشد.")

    return (
        xml_bytes[:match.start()]
        + match.group(1)
        + match.group(2)
        + cell_xml
        + match.group(3)
        + xml_bytes[match.end():]
    )


def append_initial_quantity_column(xml_bytes: bytes, data_rows) -> bytes:
    header_style = _cell_style(xml_bytes, "A1")
    header = (
        b'<c r="F1"'
        + header_style
        + ' t="inlineStr"><is><t>تعداد اولیه</t></is></c>'.encode("utf-8")
    )

    updated = _append_cell_to_row(xml_bytes, 1, header)

    for row_number in sorted(data_rows):
        old_ref = f"D{row_number}".encode("ascii")
        new_ref = f"F{row_number}".encode("ascii")

        pattern = re.compile(
            rb'<c\b(?=[^>]*\br="' + old_ref + rb'")[^>]*(?:/>|>.*?</c>)',
            re.DOTALL,
        )
        match = pattern.search(xml_bytes)

        if not match:
            raise ValueError(f"سلول D{row_number} پیدا نشد.")

        copied_cell = re.sub(
            rb'\br="' + old_ref + rb'"',
            b'r="' + new_ref + b'"',
            match.group(0),
            count=1,
        )

        updated = _append_cell_to_row(updated, row_number, copied_cell)

    updated = re.sub(
        rb'ref="A1:E(\d+)"',
        rb'ref="A1:F\1"',
        updated,
    )

    new_col = b'<col min="6" max="6" width="18" customWidth="1"/>'

    if re.search(rb'<cols\b', updated):
        updated = re.sub(rb'</cols>', new_col + b'</cols>', updated, count=1)
    else:
        updated = re.sub(
            rb'(<sheetData\b)',
            lambda m: b'<cols>' + new_col + b'</cols>' + m.group(1),
            updated,
            count=1,
        )

    return updated














def append_price_column(xml_bytes: bytes, price_updates: dict[int, Decimal]) -> bytes:
    header_style = _cell_style(xml_bytes, "F1")
    header = (
        b'<c r="G1"'
        + header_style
        + ' t="inlineStr"><is><t>قیمت</t></is></c>'.encode("utf-8")
    )
    updated = _append_cell_to_row(xml_bytes, 1, header)

    for row_number, amount in sorted(price_updates.items()):
        style = _cell_style(xml_bytes, f"F{row_number}")
        cell = (
            f'<c r="G{row_number}"'.encode("ascii")
            + style
            + b"><v>"
            + decimal_text(amount).encode("ascii")
            + b"</v></c>"
        )
        updated = _append_cell_to_row(updated, row_number, cell)

    updated = re.sub(rb'ref="A1:F(\\d+)"', rb'ref="A1:G\\1"', updated)
    new_col = b'<col min="7" max="7" width="18" customWidth="1"/>'
    if re.search(rb'<cols\\b', updated):
        updated = re.sub(rb'</cols>', new_col + b'</cols>', updated, count=1)
    else:
        updated = re.sub(
            rb'(<sheetData\\b)',
            lambda m: b'<cols>' + new_col + b'</cols>' + m.group(1),
            updated,
            count=1,
        )
    return updated


def save_xlsx_with_updated_cells(
    source: Path,
    target: Path,
    sheet_path: str,
    original_xml: bytes,
    updates: dict[int, Decimal],
    price_updates: dict[int, Decimal],
):
    updated_xml = append_initial_quantity_column(original_xml, updates.keys())
    for row_number, quantity in updates.items():
        updated_xml = replace_numeric_cell(
            updated_xml, f"D{row_number}", quantity
        )
    updated_xml = append_price_column(updated_xml, price_updates)

    target.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(source, "r") as src, zipfile.ZipFile(target, "w") as dst:
        for info in src.infolist():
            data = (
                updated_xml if info.filename == sheet_path else src.read(info.filename)
            )
            dst.writestr(info, data)


def row_value(row, column):
    return row["values"].get(column, "")


def get_date_status(raw_date, cutoff, inclusive):
    date_key = parse_jalali_date(raw_date)
    if date_key is None:
        return "undated"
    if date_key < cutoff or (not inclusive and date_key == cutoff):
        return "before_cutoff"
    return "eligible"


def write_csv(path: Path, fieldnames: list[str], rows: list[dict]):
    with path.open("w", newline="", encoding="utf-8-sig") as handle:
        writer = csv.DictWriter(handle, fieldnames=fieldnames, extrasaction="ignore")
        writer.writeheader()
        writer.writerows(rows)


def main():
    parser = argparse.ArgumentParser(
        description="محاسبه موجودی ابتدای دوره از روی موجودی فعلی، حواله خروج و رسید ورود"
    )
    parser.add_argument(
        "--date", default="1405/07/01", help="تاریخ شمسی هدف؛ پیش‌فرض 1405/07/01"
    )
    parser.add_argument(
        "--exclude-cutoff-day",
        action="store_true",
        help="اسناد خود روز تاریخ هدف را لحاظ نکن؛ پیش‌فرض، روز هدف هم لحاظ می‌شود.",
    )
    parser.add_argument(
        "--exclude-undated",
        action="store_true",
        help="ردیف‌های سندی که تاریخ خالی دارند از محاسبه کنار گذاشته شوند.",
    )
    parser.add_argument(
        "--output-dir",
        default=None,
        help="مسیر پوشه خروجی؛ پیش‌فرض پوشه‌ای کنار اسکریپت است.",
    )
    args = parser.parse_args()

    cutoff = parse_jalali_date(args.date)
    if cutoff is None:
        raise ValueError("تاریخ هدف وارد نشده است.")
    inclusive = not args.exclude_cutoff_day
    include_undated = not args.exclude_undated

    issue_path = BASE_DIR / ISSUE_FILE
    receipt_path = BASE_DIR / RECEIPT_FILE
    issue_book = load_xlsx(issue_path)
    receipt_book = load_xlsx(receipt_path)

    issue_cols = header_columns(
        issue_book["rows"],
        {
            "warehouse": "انبار",
            "code": "کدکالا",
            "name": "نام کالا",
            "number": "شماره حواله",
            "date": "تاریخ حواله",
            "qty": "مقدار",
        },
        ISSUE_FILE,
    )
    receipt_cols = header_columns(
        receipt_book["rows"],
        {
            "warehouse": "نام انبار",
            "code": "کدکالا",
            "name": "نام کالا",
            "number": "شماره رسید",
            "date": "تاریخ رسید",
            "qty": "مقدار",
        },
        RECEIPT_FILE,
    )

    # Read each inventory and index its item codes.
    stocks = {}
    for warehouse_id, filename in WAREHOUSES.items():
        path = BASE_DIR / filename
        book = load_xlsx(path)
        cols = header_columns(
            book["rows"],
            {"code": "کدکالا", "name": "نام کالا", "unit": "واحدکالا", "qty": "مقدار"},
            filename,
        )
        item_rows = {}
        stock_total_rows = 0
        for row in book["rows"][1:]:
            code = normalize_code(row_value(row, cols["code"]))
            if not code:
                continue
            if code in item_rows:
                raise ValueError(
                    f"کد کالای تکراری {code} در فایل {filename}؛ محاسبه متوقف شد."
                )
            current_qty = to_decimal(row_value(row, cols["qty"]))
            item_rows[code] = {
                "row_number": row["row_number"],
                "name": str(row_value(row, cols["name"])).strip(),
                "unit": str(row_value(row, cols["unit"])).strip(),
                "current_qty": current_qty,
                "issue_qty": ZERO,
                "receipt_qty": ZERO,
                "issue_rows": 0,
                "receipt_rows": 0,
            }
            stock_total_rows += 1
        stocks[warehouse_id] = {
            "filename": filename,
            "book": book,
            "cols": cols,
            "items": item_rows,
            "item_count": stock_total_rows,
        }

    exceptions = []
    prices_4, price_conflicts_4 = load_price_map(
        BASE_DIR / "prices" / PRICE_FILE_4, "ریال"
    )
    prices_15, price_conflicts_15 = load_price_map(
        BASE_DIR / "prices" / PRICE_FILE_15, "ریال کل"
    )
    conflicted_codes = set(price_conflicts_4) | set(price_conflicts_15)
    price_map = {}
    for code in set(prices_4) | set(prices_15):
        if code in conflicted_codes:
            continue
        amount_4 = prices_4.get(code, {}).get("amount")
        amount_15 = prices_15.get(code, {}).get("amount")
        if amount_4 is not None and amount_15 is not None and amount_4 != amount_15:
            conflicted_codes.add(code)
            exceptions.append({
                "نوع سند": "مغایرت قیمت",
                "شماره سند": "prices/4.xlsx و prices/15.xlsx",
                "ردیف فایل": "",
                "کد انبار": "",
                "تاریخ": "",
                "کد کالا": code,
                "نام کالا": prices_4[code]["name"] or prices_15[code]["name"],
                "مقدار": "",
                "وضعیت": "مبلغ ستون «ریال» در فایل 4.xlsx با مبلغ ستون «ریال کل» در فایل 15.xlsx متفاوت است؛ قیمت درج نشد",
                "منبع قیمت ۱": "prices/4.xlsx - ریال",
                "مبلغ منبع ۱": decimal_text(amount_4),
                "منبع قیمت ۲": "prices/15.xlsx - ریال کل",
                "مبلغ منبع ۲": decimal_text(amount_15),
            })
        elif amount_4 is not None or amount_15 is not None:
            price_map[code] = amount_4 if amount_4 is not None else amount_15

    for source_name, source_conflicts in (
        (f"prices/{PRICE_FILE_4}", price_conflicts_4),
        (f"prices/{PRICE_FILE_15}", price_conflicts_15),
    ):
        for code, conflict in source_conflicts.items():
            exceptions.append({
                "نوع سند": "مغایرت قیمت",
                "شماره سند": source_name,
                "ردیف فایل": conflict["row"],
                "کد انبار": "",
                "تاریخ": "",
                "کد کالا": code,
                "نام کالا": conflict["name"],
                "مقدار": "",
                "وضعیت": conflict["status"],
                "منبع قیمت ۱": source_name,
                "مبلغ منبع ۱": conflict["amount1"],
                "منبع قیمت ۲": source_name,
                "مبلغ منبع ۲": conflict["amount2"],
            })

    movement_stats = {
        wid: {
            "issue_rows_included": 0,
            "receipt_rows_included": 0,
            "issue_rows_before_cutoff": 0,
            "receipt_rows_before_cutoff": 0,
            "issue_rows_undated": 0,
            "receipt_rows_undated": 0,
            "unmatched_issue_rows": 0,
            "unmatched_receipt_rows": 0,
        }
        for wid in WAREHOUSES
    }

    def process_movements(book, cols, movement_type):
        is_issue = movement_type == "issue"
        for row in book["rows"][1:]:
            if not any(str(value or "").strip() for value in row["values"].values()):
                continue
            warehouse_id = normalize_code(row_value(row, cols["warehouse"]))
            code = normalize_code(row_value(row, cols["code"]))
            name = str(row_value(row, cols["name"])).strip()
            raw_date = str(row_value(row, cols["date"])).strip()
            doc_number = str(row_value(row, cols["number"])).strip()
            raw_qty = row_value(row, cols["qty"])
            excel_row = row["row_number"]

            base_exception = {
                "نوع سند": "حواله خروج" if is_issue else "رسید ورود",
                "شماره سند": doc_number,
                "ردیف فایل": excel_row,
                "کد انبار": warehouse_id,
                "تاریخ": raw_date,
                "کد کالا": code,
                "نام کالا": name,
                "مقدار": str(raw_qty),
                "وضعیت": "",
            }

            if warehouse_id not in WAREHOUSES:
                exceptions.append(
                    {
                        **base_exception,
                        "وضعیت": "کد انبار در نگاشت سه فایل موجودی تعریف نشده؛ اعمال نشد",
                    }
                )
                continue
            if not code:
                exceptions.append(
                    {**base_exception, "وضعیت": "کد کالا خالی است؛ اعمال نشد"}
                )
                continue
            try:
                quantity = to_decimal(raw_qty)
            except ValueError as exc:
                exceptions.append(
                    {**base_exception, "وضعیت": f"مقدار نامعتبر؛ اعمال نشد: {exc}"}
                )
                continue

            stats = movement_stats[warehouse_id]

            # if not raw_date:
            #     stats[f"{movement_type}_rows_undated"] += 1
            #     undated_is_included = include_undated
            #     exceptions.append({
            #         **base_exception,
            #         "وضعیت": (
            #             "تاریخ خالی؛ با فرض اینکه فایل اسناد از تاریخ شروع به بعد استخراج شده، لحاظ شد"
            #             if undated_is_included else "تاریخ خالی؛ به درخواست کاربر از محاسبه کنار گذاشته شد"
            #         ),
            #     })
            #     if not undated_is_included:
            #         continue
            # else:
            #     try:
            #         status = get_date_status(raw_date, cutoff, inclusive)
            #     except ValueError as exc:
            #         exceptions.append({**base_exception, "وضعیت": f"تاریخ نامعتبر؛ اعمال نشد: {exc}"})
            #         continue
            #     if status == "before_cutoff":
            #         stats[f"{movement_type}_rows_before_cutoff"] += 1
            #         continue

            if not raw_date:
                stats[f"{movement_type}_rows_undated"] += 1
                exceptions.append(
                    {**base_exception, "وضعیت": "تاریخ خالی؛ سند در محاسبه لحاظ شد"}
                )

            item = stocks[warehouse_id]["items"].get(code)
            if item is None:
                stats[f"unmatched_{movement_type}_rows"] += 1
                exceptions.append(
                    {
                        **base_exception,
                        "وضعیت": "کد کالا در فایل موجودی این انبار پیدا نشد؛ خودکار اعمال نشد",
                    }
                )
                continue

            if is_issue:
                item["issue_qty"] += quantity
                item["issue_rows"] += 1
                stats["issue_rows_included"] += 1
            else:
                item["receipt_qty"] += quantity
                item["receipt_rows"] += 1
                stats["receipt_rows_included"] += 1

    process_movements(issue_book, issue_cols, "issue")
    process_movements(receipt_book, receipt_cols, "receipt")

    date_tag = f"{cutoff[0]:04d}-{cutoff[1]:02d}-{cutoff[2]:02d}"
    output_dir = (
        Path(args.output_dir).expanduser()
        if args.output_dir
        else BASE_DIR / f"output_opening_{date_tag}"
    )
    output_dir = output_dir.resolve()
    output_dir.mkdir(parents=True, exist_ok=True)

    summary_rows = []
    detail_rows = []
    for warehouse_id, stock in stocks.items():
        updates = {}
        price_updates = {}
        negative_items = 0
        for code, item in stock["items"].items():
            opening_qty = item["current_qty"] + item["issue_qty"] - item["receipt_qty"]
            updates[item["row_number"]] = opening_qty
            if code in price_map:
                price_updates[item["row_number"]] = price_map[code]
            if opening_qty < 0:
                negative_items += 1
            detail_rows.append(
                {
                    "کد انبار": warehouse_id,
                    "فایل موجودی": stock["filename"],
                    "کد کالا": code,
                    "نام کالا": item["name"],
                    "واحد": item["unit"],
                    "موجودی فعلی": decimal_text(item["current_qty"]),
                    "مقدار حواله خروج افزوده‌شده": decimal_text(item["issue_qty"]),
                    "مقدار رسید ورود کسرشده": decimal_text(item["receipt_qty"]),
                    "موجودی ابتدای دوره": decimal_text(opening_qty),
                    "تعداد ردیف حواله": item["issue_rows"],
                    "تعداد ردیف رسید": item["receipt_rows"],
                }
            )

        output_file = (
            output_dir / f"{Path(stock['filename']).stem}_opening_{date_tag}.xlsx"
        )
        save_xlsx_with_updated_cells(
            BASE_DIR / stock["filename"],
            output_file,
            stock["book"]["sheet_path"],
            stock["book"]["sheet_xml"],
            updates,
            price_updates,
        )

        stats = movement_stats[warehouse_id]
        summary_rows.append(
            {
                "کد انبار": warehouse_id,
                "فایل ورودی": stock["filename"],
                "تعداد اقلام موجودی": stock["item_count"],
                "تعداد ردیف حواله اعمال‌شده": stats["issue_rows_included"],
                "تعداد ردیف رسید اعمال‌شده": stats["receipt_rows_included"],
                "تعداد حواله با تاریخ خالی": stats["issue_rows_undated"],
                "تعداد رسید با تاریخ خالی": stats["receipt_rows_undated"],
                "تعداد حواله قبل از تاریخ هدف": stats["issue_rows_before_cutoff"],
                "تعداد رسید قبل از تاریخ هدف": stats["receipt_rows_before_cutoff"],
                "حواله با کد کالای ناموجود": stats["unmatched_issue_rows"],
                "رسید با کد کالای ناموجود": stats["unmatched_receipt_rows"],
                "تعداد اقلام با موجودی منفی محاسبه‌شده": negative_items,
                "فایل خروجی": output_file.name,
            }
        )

    write_csv(
        output_dir / "خلاصه_محاسبه.csv",
        list(summary_rows[0].keys()),
        summary_rows,
    )
    write_csv(
        output_dir / "جزئیات_محاسبه_هر_کالا.csv",
        list(detail_rows[0].keys()),
        detail_rows,
    )
    exception_fields = [
        "نوع سند",
        "شماره سند",
        "ردیف فایل",
        "کد انبار",
        "تاریخ",
        "کد کالا",
        "نام کالا",
        "مقدار",
        "وضعیت",
        "منبع قیمت ۱",
        "مبلغ منبع ۱",
        "منبع قیمت ۲",
        "مبلغ منبع ۲",
    ]
    write_csv(
        output_dir / "مغایرت_و_موارد_نیازمند_بررسی.csv", exception_fields, exceptions
    )

    print("\nمحاسبه تمام شد.")
    print(f"تاریخ هدف: {args.date}")
    print(
        "مبنای تاریخ: "
        + (
            "شامل روز هدف (موجودی قبل از گردش‌های همان روز)"
            if inclusive
            else "بعد از روز هدف"
        )
    )
    print(
        "ردیف‌های بدون تاریخ: "
        + (
            "لحاظ شده‌اند؛ لطفاً گزارش مغایرت را بررسی کنید."
            if include_undated
            else "لحاظ نشده‌اند."
        )
    )
    print(f"\nپوشه خروجی: {output_dir}")
    for row in summary_rows:
        print(
            f"انبار {row['کد انبار']}: {row['تعداد اقلام موجودی']} قلم | "
            f"حواله اعمال‌شده: {row['تعداد ردیف حواله اعمال‌شده']} | "
            f"رسید اعمال‌شده: {row['تعداد ردیف رسید اعمال‌شده']} | "
            f"کد کالای ناموجود: {row['حواله با کد کالای ناموجود']} حواله و "
            f"{row['رسید با کد کالای ناموجود']} رسید | "
            f"موجودی منفی: {row['تعداد اقلام با موجودی منفی محاسبه‌شده']}"
        )
    print(
        "\nگزارش‌ها: خلاصه_محاسبه.csv، جزئیات_محاسبه_هر_کالا.csv، مغایرت_و_موارد_نیازمند_بررسی.csv"
    )
    print("فایل‌های اصلی تغییر نکرده‌اند.")


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"\nخطا: {error}", file=sys.stderr)
        sys.exit(1)
