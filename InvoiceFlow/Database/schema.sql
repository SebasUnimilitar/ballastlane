-- Users table
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Email TEXT UNIQUE NOT NULL,
    PasswordHash TEXT NOT NULL,
    FirstName TEXT,
    LastName TEXT,
    Role TEXT DEFAULT 'User' CHECK(Role IN ('User', 'Manager', 'Director', 'VP', 'Admin')),
    CreatedAt TEXT DEFAULT (datetime('now')),
    IsActive INTEGER DEFAULT 1
);

-- Invoices table
CREATE TABLE IF NOT EXISTS Invoices (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceNumber TEXT UNIQUE NOT NULL,
    Amount REAL NOT NULL CHECK(Amount >= 0),
    VendorName TEXT NOT NULL,
    IsPreferredVendor INTEGER DEFAULT 0,
    Status TEXT DEFAULT 'Pending' CHECK(Status IN ('Pending', 'Approved', 'Rejected', 'InReview')),
    Description TEXT,
    UserId INTEGER NOT NULL,
    CreatedAt TEXT DEFAULT (datetime('now')),
    UpdatedAt TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- ApprovalHistory table
CREATE TABLE IF NOT EXISTS ApprovalHistory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceId INTEGER NOT NULL,
    ApproverRole TEXT NOT NULL CHECK(ApproverRole IN ('Manager', 'Director', 'VP')),
    ApproverUserId INTEGER,
    Status TEXT NOT NULL CHECK(Status IN ('Approved', 'Rejected', 'Pending')),
    Comment TEXT,
    ApprovedAt TEXT DEFAULT (datetime('now')),
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id) ON DELETE CASCADE,
    FOREIGN KEY (ApproverUserId) REFERENCES Users(Id)
);

-- Indexes for performance
CREATE INDEX IF NOT EXISTS idx_invoices_user ON Invoices(UserId);
CREATE INDEX IF NOT EXISTS idx_invoices_status ON Invoices(Status);
CREATE INDEX IF NOT EXISTS idx_approval_invoice ON ApprovalHistory(InvoiceId);
CREATE INDEX IF NOT EXISTS idx_users_email ON Users(Email);
