-- Northside Beans inventory and order tracker: database schema (SQLite)
-- Six tables. See the project brief for the diagram and the reasoning.

PRAGMA foreign_keys = ON;

CREATE TABLE Suppliers (
    supplier_id   INTEGER PRIMARY KEY,
    name          TEXT    NOT NULL,
    phone         TEXT,
    email         TEXT
);

CREATE TABLE Products (
    product_id    INTEGER PRIMARY KEY,
    supplier_id   INTEGER NOT NULL REFERENCES Suppliers (supplier_id),
    name          TEXT    NOT NULL,
    category      TEXT    NOT NULL,
    unit_price    REAL    NOT NULL CHECK (unit_price >= 0),
    stock_qty     INTEGER NOT NULL DEFAULT 0 CHECK (stock_qty >= 0),   -- rule 2: stock can never go negative
    reorder_level INTEGER NOT NULL DEFAULT 5 CHECK (reorder_level >= 0), -- rule 4
    is_active     INTEGER NOT NULL DEFAULT 1 CHECK (is_active IN (0, 1)) -- rule 5: retire, don't delete
);

CREATE TABLE Customers (
    customer_id   INTEGER PRIMARY KEY,
    name          TEXT    NOT NULL,
    phone         TEXT,
    email         TEXT
);

CREATE TABLE Orders (
    order_id      INTEGER PRIMARY KEY,
    customer_id   INTEGER NOT NULL REFERENCES Customers (customer_id),
    status        TEXT    NOT NULL DEFAULT 'Open' CHECK (status IN ('Open', 'Ready', 'Picked up')),
    created_at    TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),
    picked_up_at  TEXT
);

CREATE TABLE OrderItems (
    order_item_id INTEGER PRIMARY KEY,
    order_id      INTEGER NOT NULL REFERENCES Orders (order_id),
    product_id    INTEGER NOT NULL REFERENCES Products (product_id),
    quantity      INTEGER NOT NULL CHECK (quantity > 0),
    unit_price    REAL    NOT NULL CHECK (unit_price >= 0)  -- price at the time of sale
);

CREATE TABLE StockChanges (
    change_id     INTEGER PRIMARY KEY,
    product_id    INTEGER NOT NULL REFERENCES Products (product_id),
    qty_change    INTEGER NOT NULL,                          -- + for deliveries, - for sales
    reason        TEXT    NOT NULL CHECK (reason IN ('Sale', 'Delivery', 'Recount')),
    changed_by    TEXT    NOT NULL,
    changed_at    TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

-- Indexes on the foreign keys make the joins in the reports fast.
CREATE INDEX ix_products_supplier   ON Products (supplier_id);
CREATE INDEX ix_orders_customer     ON Orders (customer_id);
CREATE INDEX ix_orderitems_order    ON OrderItems (order_id);
CREATE INDEX ix_orderitems_product  ON OrderItems (product_id);
CREATE INDEX ix_stockchanges_product ON StockChanges (product_id);
