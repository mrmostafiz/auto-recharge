-- =============================================================================
-- AUTO RECHARGE SYSTEM 4.0 - POSTGRESQL DATABASE SCHEMA
-- Currency: BDT (Numeric precision for exact financial accounting)
-- Timestamps: UTC (TIMESTAMPTZ)
-- =============================================================================

CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- 1. ROLES & USERS
CREATE TABLE IF NOT EXISTS roles (
    id              INT PRIMARY KEY,
    name            VARCHAR(50) NOT NULL UNIQUE,
    description     VARCHAR(255) NOT NULL
);

CREATE TABLE IF NOT EXISTS users (
    id                      UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    username                VARCHAR(80) NOT NULL UNIQUE,
    full_name               VARCHAR(150) NOT NULL,
    email                   VARCHAR(150),
    phone_number            VARCHAR(30),
    password_hash           TEXT NOT NULL,
    is_active               BOOLEAN NOT NULL DEFAULT TRUE,
    failed_login_attempts   INT NOT NULL DEFAULT 0,
    lockout_end_utc         TIMESTAMPTZ,
    last_login_utc          TIMESTAMPTZ,
    created_at_utc          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at_utc          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS user_roles (
    user_id         UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    role_id         INT NOT NULL REFERENCES roles(id) ON DELETE RESTRICT,
    assigned_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (user_id, role_id)
);

CREATE TABLE IF NOT EXISTS refresh_tokens (
    id                       UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id                  UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_hash               VARCHAR(256) NOT NULL UNIQUE,
    expires_at_utc           TIMESTAMPTZ NOT NULL,
    created_at_utc           TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    revoked_at_utc           TIMESTAMPTZ,
    replaced_by_token_hash   VARCHAR(256),
    created_by_ip            VARCHAR(64)
);
CREATE INDEX IF NOT EXISTS ix_refresh_tokens_user_id ON refresh_tokens(user_id);

-- 2. OPERATORS & RECHARGE PROVIDERS
CREATE TABLE IF NOT EXISTS operators (
    id                  INT PRIMARY KEY,
    code                VARCHAR(20) NOT NULL UNIQUE,
    name                VARCHAR(80) NOT NULL,
    bangla_name         VARCHAR(120) NOT NULL,
    default_prefixes    VARCHAR(100) NOT NULL,
    min_prepaid_amount  NUMERIC(18, 2) NOT NULL DEFAULT 10.00,
    max_prepaid_amount  NUMERIC(18, 2) NOT NULL DEFAULT 10000.00,
    min_postpaid_amount NUMERIC(18, 2) NOT NULL DEFAULT 10.00,
    max_postpaid_amount NUMERIC(18, 2) NOT NULL DEFAULT 50000.00,
    is_active           BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS recharge_providers (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name            VARCHAR(120) NOT NULL,
    provider_code   VARCHAR(50) NOT NULL UNIQUE,
    is_sandbox      BOOLEAN NOT NULL DEFAULT TRUE,
    is_active       BOOLEAN NOT NULL DEFAULT TRUE,
    created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS provider_configurations (
    id                      UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    provider_id             UUID NOT NULL REFERENCES recharge_providers(id) ON DELETE CASCADE,
    base_url                VARCHAR(500) NOT NULL DEFAULT '',
    auth_type               INT NOT NULL DEFAULT 2,
    encrypted_api_key       TEXT,
    encrypted_api_secret    TEXT,
    recharge_endpoint       VARCHAR(255) NOT NULL DEFAULT '',
    balance_endpoint        VARCHAR(255) NOT NULL DEFAULT '',
    status_endpoint         VARCHAR(255) NOT NULL DEFAULT '',
    callback_url            VARCHAR(500),
    timeout_seconds         INT NOT NULL DEFAULT 30,
    is_default              BOOLEAN NOT NULL DEFAULT TRUE,
    updated_at_utc          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 3. RETAILERS & FINANCIAL ACCOUNTS
CREATE TABLE IF NOT EXISTS retailers (
    id                      UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    retailer_code           VARCHAR(40) NOT NULL UNIQUE,
    business_name           VARCHAR(160) NOT NULL,
    owner_name              VARCHAR(150) NOT NULL,
    phone_number            VARCHAR(30) NOT NULL,
    username                VARCHAR(80) UNIQUE,
    password_hash           TEXT,
    commission_rate_percent NUMERIC(8, 4) NOT NULL DEFAULT 0.0000,
    selling_rate_percent    NUMERIC(8, 4) NOT NULL DEFAULT 100.0000,
    credit_limit            NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    is_active               BOOLEAN NOT NULL DEFAULT TRUE,
    assigned_manager_id     UUID REFERENCES users(id) ON DELETE SET NULL,
    created_at_utc          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at_utc          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX IF NOT EXISTS ix_retailers_phone ON retailers(phone_number);

CREATE TABLE IF NOT EXISTS wallet_accounts (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    account_code    VARCHAR(60) NOT NULL UNIQUE,
    account_name    VARCHAR(150) NOT NULL,
    account_type    INT NOT NULL,
    retailer_id     UUID REFERENCES retailers(id) ON DELETE RESTRICT,
    current_balance NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    currency        VARCHAR(10) NOT NULL DEFAULT 'BDT',
    is_active       BOOLEAN NOT NULL DEFAULT TRUE,
    created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX IF NOT EXISTS ix_wallet_accounts_retailer_id ON wallet_accounts(retailer_id);

CREATE TABLE IF NOT EXISTS wallet_ledger (
    id                  BIGSERIAL PRIMARY KEY,
    wallet_account_id   UUID NOT NULL REFERENCES wallet_accounts(id) ON DELETE RESTRICT,
    entry_type          VARCHAR(40) NOT NULL,
    amount              NUMERIC(18, 2) NOT NULL CHECK (amount >= 0),
    balance_before      NUMERIC(18, 2) NOT NULL,
    balance_after       NUMERIC(18, 2) NOT NULL,
    reference_type      VARCHAR(60) NOT NULL,
    reference_id        VARCHAR(100) NOT NULL,
    notes               TEXT,
    created_by_user_id  UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at_utc      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX IF NOT EXISTS ix_wallet_ledger_account_date ON wallet_ledger(wallet_account_id, created_at_utc DESC);

-- 4. TRANSACTIONS, PAYMENTS, COMMISSIONS, REFUNDS, EXPENSES
CREATE TABLE IF NOT EXISTS transactions (
    id                          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    internal_transaction_number VARCHAR(60) NOT NULL UNIQUE,
    client_reference            VARCHAR(100) NOT NULL UNIQUE,
    provider_transaction_id     VARCHAR(120),
    retailer_id                 UUID REFERENCES retailers(id) ON DELETE RESTRICT,
    operator_id                 INT NOT NULL REFERENCES operators(id) ON DELETE RESTRICT,
    mobile_number               VARCHAR(20) NOT NULL,
    recharge_type               INT NOT NULL,
    amount                      NUMERIC(18, 2) NOT NULL CHECK (amount > 0),
    api_cost                    NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    selling_price               NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    commission                  NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    status                      INT NOT NULL,
    failure_reason              TEXT,
    created_by_user_id          UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at_utc              TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    completed_at_utc            TIMESTAMPTZ
);
CREATE INDEX IF NOT EXISTS ix_transactions_mobile_date ON transactions(mobile_number, created_at_utc DESC);
CREATE INDEX IF NOT EXISTS ix_transactions_retailer_date ON transactions(retailer_id, created_at_utc DESC);
CREATE INDEX IF NOT EXISTS ix_transactions_status ON transactions(status);

CREATE TABLE IF NOT EXISTS payments (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    payment_number      VARCHAR(60) NOT NULL UNIQUE,
    retailer_id         UUID NOT NULL REFERENCES retailers(id) ON DELETE RESTRICT,
    payment_method      INT NOT NULL,
    amount              NUMERIC(18, 2) NOT NULL CHECK (amount > 0),
    external_reference  VARCHAR(120) NOT NULL,
    payment_date_utc    TIMESTAMPTZ NOT NULL,
    received_by_user_id UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    verification_status INT NOT NULL DEFAULT 1,
    verified_by_user_id UUID REFERENCES users(id) ON DELETE RESTRICT,
    verified_at_utc     TIMESTAMPTZ,
    notes               TEXT,
    created_at_utc      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_payments_method_reference UNIQUE (payment_method, external_reference)
);

CREATE TABLE IF NOT EXISTS commissions (
    id                          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    retailer_id                 UUID REFERENCES retailers(id) ON DELETE CASCADE,
    operator_id                 INT NOT NULL REFERENCES operators(id) ON DELETE CASCADE,
    api_discount_percent        NUMERIC(8, 4) NOT NULL DEFAULT 0.0000,
    retailer_commission_percent NUMERIC(8, 4) NOT NULL DEFAULT 0.0000,
    is_active                   BOOLEAN NOT NULL DEFAULT TRUE,
    updated_at_utc              TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS refunds (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    transaction_id      UUID NOT NULL UNIQUE REFERENCES transactions(id) ON DELETE RESTRICT,
    refund_amount       NUMERIC(18, 2) NOT NULL CHECK (refund_amount > 0),
    reason              TEXT NOT NULL,
    approved_by_user_id UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at_utc      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS expenses (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    category            VARCHAR(100) NOT NULL,
    amount              NUMERIC(18, 2) NOT NULL CHECK (amount > 0),
    payment_method      INT NOT NULL,
    description         TEXT,
    recorded_by_user_id UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    expense_date_utc    TIMESTAMPTZ NOT NULL,
    created_at_utc      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 5. AUDIT LOGS, SETTINGS, NOTIFICATIONS
CREATE TABLE IF NOT EXISTS audit_logs (
    id              BIGSERIAL PRIMARY KEY,
    user_id         UUID REFERENCES users(id) ON DELETE SET NULL,
    username        VARCHAR(80) NOT NULL DEFAULT 'SYSTEM',
    action          VARCHAR(100) NOT NULL,
    entity_name     VARCHAR(100) NOT NULL,
    entity_id       VARCHAR(100),
    details         TEXT,
    ip_address      VARCHAR(64),
    created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX IF NOT EXISTS ix_audit_logs_created_at ON audit_logs(created_at_utc DESC);

CREATE TABLE IF NOT EXISTS application_settings (
    key             VARCHAR(100) PRIMARY KEY,
    value           TEXT NOT NULL,
    category        VARCHAR(60) NOT NULL DEFAULT 'General',
    description     VARCHAR(255),
    updated_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS notifications (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    target_user_id  UUID REFERENCES users(id) ON DELETE CASCADE,
    title           VARCHAR(160) NOT NULL,
    message         TEXT NOT NULL,
    severity        VARCHAR(30) NOT NULL DEFAULT 'Info',
    is_read         BOOLEAN NOT NULL DEFAULT FALSE,
    created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- =============================================================================
-- SEED INITIAL REFERENCE DATA
-- =============================================================================

INSERT INTO roles (id, name, description) VALUES
    (1, 'Admin', 'Master Administrator with full system control'),
    (2, 'Manager', 'Business Manager with retailer, payment, and report access'),
    (3, 'Employee', 'Operator with recharge and payment entry access')
ON CONFLICT (id) DO NOTHING;

INSERT INTO operators (id, code, name, bangla_name, default_prefixes, min_prepaid_amount, max_prepaid_amount, min_postpaid_amount, max_postpaid_amount, is_active) VALUES
    (1, 'GP', 'Grameenphone', 'গ্রামীণফোন', '017,013', 10.00, 10000.00, 10.00, 50000.00, TRUE),
    (2, 'ROBI', 'Robi', 'রবি', '018', 10.00, 10000.00, 10.00, 50000.00, TRUE),
    (3, 'BL', 'Banglalink', 'বাংলালিংক', '019,014', 10.00, 10000.00, 10.00, 50000.00, TRUE),
    (4, 'AIRTEL', 'Airtel', 'এয়ারটেল', '016', 10.00, 10000.00, 10.00, 50000.00, TRUE),
    (5, 'TT', 'Teletalk', 'টেলিটক', '015', 10.00, 10000.00, 10.00, 50000.00, TRUE)
ON CONFLICT (id) DO NOTHING;

INSERT INTO recharge_providers (id, name, provider_code, is_sandbox, is_active)
VALUES ('11111111-1111-1111-1111-111111111111', 'Sandbox Test Provider (Not Live)', 'SANDBOX_DEFAULT', TRUE, TRUE)
ON CONFLICT (provider_code) DO NOTHING;

INSERT INTO provider_configurations (id, provider_id, base_url, auth_type, recharge_endpoint, balance_endpoint, status_endpoint, timeout_seconds, is_default)
VALUES ('22222222-2222-2222-2222-222222222222', '11111111-1111-1111-1111-111111111111', '', 2, '', '', '', 30, TRUE)
ON CONFLICT (id) DO NOTHING;

INSERT INTO wallet_accounts (id, account_code, account_name, account_type, current_balance, currency, is_active) VALUES
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1', 'MAIN_BUSINESS', 'Main Business Account', 1, 0.00, 'BDT', TRUE),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2', 'RECHARGE_PROVIDER', 'Recharge Provider Balance', 2, 0.00, 'BDT', TRUE),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4', 'CASH_ACCOUNT', 'Cash Account', 4, 0.00, 'BDT', TRUE),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa5', 'BKASH_ACCOUNT', 'bKash Payment Account', 5, 0.00, 'BDT', TRUE),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa6', 'NAGAD_ACCOUNT', 'Nagad Payment Account', 6, 0.00, 'BDT', TRUE),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa7', 'BANK_ACCOUNT', 'Bank Account', 7, 0.00, 'BDT', TRUE)
ON CONFLICT (account_code) DO NOTHING;

INSERT INTO application_settings (key, value, category, description) VALUES
    ('BusinessName', 'Auto Recharge System 4.0', 'General', 'Displayed business and window title'),
    ('CurrencyCode', 'BDT', 'General', 'Primary currency code'),
    ('CurrencySymbol', '৳', 'General', 'Primary currency symbol'),
    ('DefaultLanguage', 'en', 'General', 'Default desktop UI language (en or bn)'),
    ('MinRechargeAmount', '10', 'Recharge', 'Global minimum recharge amount in BDT'),
    ('MaxRechargeAmount', '50000', 'Recharge', 'Global maximum recharge amount in BDT'),
    ('SandboxModeEnabled', 'true', 'Provider', 'True until live Recharge Provider API documentation is integrated')
ON CONFLICT (key) DO NOTHING;
