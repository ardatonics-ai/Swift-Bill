using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Swift_Bill.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            //System.Windows.Forms.MessageBox.Show(DbConfig.DbPath);
            bool newDb =
                !File.Exists(DbConfig.DbPath);

            if (newDb)
            {
                SQLiteConnection.CreateFile(
                    DbConfig.DbPath
                );
            }

            using (var conn = DbConfig.GetConnection())
            {
                var queries = new List<string>
{
    // =====================================================
    // FINANCIAL YEARS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS financial_years (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        description TEXT NOT NULL,
        start_date DATE NOT NULL,
        end_date DATE NOT NULL,
        is_active INTEGER DEFAULT 0
    )",

    // =====================================================
    // FIRMS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS firms (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_name TEXT NOT NULL,

        address TEXT,
        phone TEXT,
        email TEXT,

        gst_no TEXT,

        is_default INTEGER DEFAULT 0,
        is_active INTEGER DEFAULT 1
    )",

    // =====================================================
    // SETTINGS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS settings (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        shopname TEXT,
        address TEXT,
        gstno TEXT,

        greeting_text TEXT,
        wishes TEXT,
        offers TEXT,
        advt_text TEXT,

        gst_mode TEXT DEFAULT 'inclusive',

        default_print_type TEXT DEFAULT 'POS',

        login_mode TEXT DEFAULT 'global',

        customer_mode TEXT DEFAULT 'simple',

        invoice_layout TEXT,

        FOREIGN KEY(firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // GST
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS gst_slabs (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        description TEXT,
        gst_percent REAL NOT NULL,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // CATEGORIES
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS categories (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        description TEXT NOT NULL,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // BRANDS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS brands (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        description TEXT NOT NULL,

        is_active INTEGER DEFAULT 1,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // UOMS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS uoms (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        description TEXT NOT NULL,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // USERS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS users (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        username TEXT UNIQUE NOT NULL,
        password TEXT NOT NULL,

        full_name TEXT,

        role TEXT DEFAULT 'staff',

        is_active INTEGER DEFAULT 1
    )",

    // =====================================================
    // USER FIRMS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS user_firms (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        user_id INTEGER NOT NULL,
        firm_id INTEGER NOT NULL,

        is_default INTEGER DEFAULT 0,

        UNIQUE(user_id, firm_id),

        FOREIGN KEY(user_id)
            REFERENCES users(id),

        FOREIGN KEY(firm_id)
            REFERENCES firms(id)
    )",

    // =====================================================
    // PRODUCTS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS products (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        description TEXT NOT NULL,

        category_id INTEGER,
        brand_id INTEGER,

        uom_id INTEGER,
        gst_id INTEGER,

        hsn_code TEXT,

        rate REAL DEFAULT 0,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id),

        FOREIGN KEY (category_id)
            REFERENCES categories(id),

        FOREIGN KEY (brand_id)
            REFERENCES brands(id),

        FOREIGN KEY (uom_id)
            REFERENCES uoms(id),

        FOREIGN KEY (gst_id)
            REFERENCES gst_slabs(id)
    )",

    // =====================================================
    // BILL SEQUENCES
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS firm_sequences (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,
        fin_year_id INTEGER NOT NULL,

        next_bill_no INTEGER DEFAULT 1,

        UNIQUE(firm_id, fin_year_id),

        FOREIGN KEY(firm_id)
            REFERENCES firms(id),

        FOREIGN KEY(fin_year_id)
            REFERENCES financial_years(id)
    )",

    // =====================================================
    // SALE BILLS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS sale_bills (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        firm_id INTEGER NOT NULL,

        bill_no INTEGER NOT NULL,

        fin_year_id INTEGER NOT NULL,

        user_id INTEGER,

        bill_date DATE DEFAULT CURRENT_DATE,

        customer_name TEXT,
        phone_no TEXT,

        total_amount REAL DEFAULT 0,
        total_tax REAL DEFAULT 0,

        discount REAL DEFAULT 0,

        print_type TEXT DEFAULT 'POS',

        pdf_path TEXT,

        is_deleted INTEGER DEFAULT 0,

        FOREIGN KEY (firm_id)
            REFERENCES firms(id),

        FOREIGN KEY (fin_year_id)
            REFERENCES financial_years(id),

        FOREIGN KEY (user_id)
            REFERENCES users(id),

        UNIQUE(firm_id, bill_no, fin_year_id)
    )",

    // =====================================================
    // SALE BILL DETAILS
    // =====================================================
    @"CREATE TABLE IF NOT EXISTS sale_bill_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,

        sale_bill_id INTEGER NOT NULL,

        product_id INTEGER NOT NULL,

        qty REAL NOT NULL,

        return_qty REAL DEFAULT 0,

        unit_rate REAL NOT NULL,

        gst_percent REAL,

        gst_amount REAL,

        total_amount REAL,

        FOREIGN KEY (sale_bill_id)
            REFERENCES sale_bills(id)
            ON DELETE CASCADE,

        FOREIGN KEY (product_id)
            REFERENCES products(id)
    )",

    // =====================================================
    // INDEXES
    // =====================================================
    @"CREATE INDEX IF NOT EXISTS idx_bill_details
        ON sale_bill_details(sale_bill_id)",

    @"CREATE INDEX IF NOT EXISTS idx_bill_firm_fy
        ON sale_bills(firm_id, fin_year_id, bill_no)",

    @"CREATE INDEX IF NOT EXISTS idx_bill_date
        ON sale_bills(bill_date)",

    @"CREATE INDEX IF NOT EXISTS idx_products_firm
        ON products(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_products_category
        ON products(category_id)",

    @"CREATE INDEX IF NOT EXISTS idx_products_brand
        ON products(brand_id)",

    @"CREATE INDEX IF NOT EXISTS idx_products_gst
        ON products(gst_id)",

    @"CREATE INDEX IF NOT EXISTS idx_categories_firm
        ON categories(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_brands_firm
        ON brands(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_uoms_firm
        ON uoms(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_gst_firm
        ON gst_slabs(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_settings_firm
        ON settings(firm_id)",

    @"CREATE INDEX IF NOT EXISTS idx_user_firms_user
        ON user_firms(user_id)",

    @"CREATE INDEX IF NOT EXISTS idx_user_firms_firm
        ON user_firms(firm_id)"
};

                //foreach (var q in queries)
                //{
                //    using (var cmd = new SQLiteCommand(q, conn))
                //    {
                //        try
                //        {
                //            cmd.ExecuteNonQuery();
                //        }
                //        catch (Exception ex)
                //        {
                //            MessageBox.Show(
                //                ex.ToString() + "\n\nQUERY:\n" + q
                //            );

                //            throw;
                //        }
                //    }
                //}

                // ===== DEFAULT USERS =====
                // ===== DEFAULT FIRM =====
                //using (var cmd = new SQLiteCommand(@"
                //        INSERT INTO firms
                //        (
                //            firm_name,
                //            is_default,
                //            is_active
                //        )
                //        SELECT
                //            'Default Business',
                //            1,
                //            1
                //        WHERE NOT EXISTS
                //        (
                //            SELECT 1 FROM firms
                //        )
                //    ", conn))
                //    {
                //        cmd.ExecuteNonQuery();
                //    }
                //using (var cmd = new SQLiteCommand(@"
                //    INSERT OR IGNORE INTO users
                //    (username, password, role, is_active)
                //    VALUES
                //    ('admin', '1234', 'admin', 1), ('staff','staff','staff',1)
                //", conn))
                //{
                //    cmd.ExecuteNonQuery();
                //}
            }
        }
    }
}