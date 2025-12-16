-- Demo users - passwords are AdminPass123, ManagerPass123, DirectorPass123, UserPass123
-- Use these hashes that match the passwords
INSERT OR IGNORE INTO Users (Id, Email, PasswordHash, FirstName, LastName, Role) VALUES
(1, 'admin@example.com', '$2a$11$6gBAtKP8Wk6D7o/ApEJyseLO/fivUaSvVJmnrFyG7y2falm3h2Keq', 'Admin', 'User', 'Admin'),
(2, 'manager@example.com', '$2a$11$6gBAtKP8Wk6D7o/ApEJyseLO/fivUaSvVJmnrFyG7y2falm3h2Keq', 'John', 'Manager', 'Manager'),
(3, 'director@example.com', '$2a$11$6gBAtKP8Wk6D7o/ApEJyseLO/fivUaSvVJmnrFyG7y2falm3h2Keq', 'Jane', 'Director', 'Director'),
(4, 'user@example.com', '$2a$11$6gBAtKP8Wk6D7o/ApEJyseLO/fivUaSvVJmnrFyG7y2falm3h2Keq', 'Bob', 'Smith', 'User');

-- Demo invoices
INSERT OR IGNORE INTO Invoices (InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId) VALUES
('INV-2025-001', 500.00, 'Office Supplies Inc', 0, 'Pending', 'Monthly office supplies', 4),
('INV-2025-002', 5000.00, 'TechCorp Solutions', 1, 'Approved', 'IT Equipment', 4),
('INV-2025-003', 15000.00, 'Global Consulting', 0, 'Pending', 'Annual consulting services', 2),
('INV-2025-004', 2500.00, 'PreferredVendor LLC', 1, 'InReview', 'Software licenses', 4),
('INV-2025-005', 850.00, 'Local Services', 0, 'Approved', 'Maintenance services', 2);

-- Demo approval history
INSERT OR IGNORE INTO ApprovalHistory (InvoiceId, ApproverRole, ApproverUserId, Status, Comment) VALUES
(2, 'Director', 3, 'Approved', 'Approved for IT upgrade'),
(5, 'Manager', 2, 'Approved', 'Routine maintenance approved');
