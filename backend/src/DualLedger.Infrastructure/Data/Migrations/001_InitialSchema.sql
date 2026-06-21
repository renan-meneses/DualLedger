CREATE TABLE IF NOT EXISTS "Users" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Email" VARCHAR(300) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(500) NOT NULL,
    "ThemePreference" VARCHAR(10) NOT NULL DEFAULT 'light'
);

CREATE TABLE IF NOT EXISTS "Companies" (
    "Id" UUID PRIMARY KEY,
    "UserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "RegisteredName" VARCHAR(300) NOT NULL,
    "TaxId" VARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS "Accounts" (
    "Id" UUID PRIMARY KEY,
    "UserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "CompanyId" UUID REFERENCES "Companies"("Id"),
    "Name" VARCHAR(200) NOT NULL,
    "Type" VARCHAR(20) NOT NULL,
    "Balance" DECIMAL(18,2) NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS "CreditCards" (
    "Id" UUID PRIMARY KEY,
    "AccountId" UUID NOT NULL REFERENCES "Accounts"("Id"),
    "Name" VARCHAR(200) NOT NULL,
    "LimitTotal" DECIMAL(18,2) NOT NULL,
    "LimitAvailable" DECIMAL(18,2) NOT NULL,
    "ClosingDay" INTEGER NOT NULL,
    "DueDay" INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS "Invoices" (
    "Id" UUID PRIMARY KEY,
    "CreditCardId" UUID NOT NULL REFERENCES "CreditCards"("Id"),
    "MonthReference" INTEGER NOT NULL,
    "YearReference" INTEGER NOT NULL,
    "DueDate" DATE NOT NULL,
    "Status" VARCHAR(10) NOT NULL DEFAULT 'Open',
    "TotalAmount" DECIMAL(18,2) NOT NULL DEFAULT 0,
    UNIQUE("CreditCardId", "MonthReference", "YearReference")
);

CREATE TABLE IF NOT EXISTS "Categories" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Icon" VARCHAR(50),
    "ParentCategoryId" UUID REFERENCES "Categories"("Id")
);

CREATE TABLE IF NOT EXISTS "Transactions" (
    "Id" UUID PRIMARY KEY,
    "AccountId" UUID NOT NULL REFERENCES "Accounts"("Id"),
    "InvoiceId" UUID REFERENCES "Invoices"("Id"),
    "CategoryId" UUID REFERENCES "Categories"("Id"),
    "Amount" DECIMAL(18,2) NOT NULL,
    "Type" VARCHAR(10) NOT NULL,
    "CompetenceDate" TIMESTAMP NOT NULL,
    "PaymentDate" TIMESTAMP,
    "Status" VARCHAR(15) NOT NULL DEFAULT 'Pending',
    "CurrentInstallment" INTEGER NOT NULL DEFAULT 1,
    "TotalInstallments" INTEGER NOT NULL DEFAULT 1,
    "Description" VARCHAR(500) NOT NULL,
    "RelatedTransactionId" UUID REFERENCES "Transactions"("Id")
);

CREATE INDEX IF NOT EXISTS idx_transactions_account ON "Transactions"("AccountId");
CREATE INDEX IF NOT EXISTS idx_transactions_invoice ON "Transactions"("InvoiceId");
CREATE INDEX IF NOT EXISTS idx_invoices_creditcard ON "Invoices"("CreditCardId");
CREATE INDEX IF NOT EXISTS idx_accounts_user ON "Accounts"("UserId");
CREATE INDEX IF NOT EXISTS idx_accounts_company ON "Accounts"("CompanyId");
CREATE INDEX IF NOT EXISTS idx_companies_user ON "Companies"("UserId");
