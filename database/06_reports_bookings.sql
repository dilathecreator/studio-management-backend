-- Önceden kurulmuş bir veritabanına raporlar ve üye–oturum kayıtları için gerekenleri ekler:
--   1) membership_dues.paid_at: ödeme günü (haftalık tahsilat raporu için)
--   2) session_bookings: üye–oturum kayıtları
-- Yeni kurulumda gerekmez (01_schema.sql zaten içerir). Supabase SQL Editor: postgres rolü.
-- Hata olursa transaction tamamen geri alınır.
BEGIN;
ALTER TABLE studio.membership_dues
    ADD COLUMN paid_at date,
    ADD CONSTRAINT membership_dues_paid_at_check CHECK (paid_at IS NULL OR is_paid);
-- Daha önce "ödendi" işaretlenmiş aidatların gerçek ödeme günü bilinmiyor; yaklaşık olarak dönemin ilk günü yazılır.
UPDATE studio.membership_dues SET paid_at = to_date(period || '-01', 'YYYY-MM-DD') WHERE is_paid AND paid_at IS NULL;
CREATE INDEX membership_dues_paid_at_idx ON studio.membership_dues(paid_at) WHERE is_paid;

CREATE TABLE studio.session_bookings (
    session_id integer NOT NULL REFERENCES studio.sessions(id),
    member_id integer NOT NULL REFERENCES studio.members(id),
    PRIMARY KEY (session_id, member_id)
);
REVOKE ALL ON studio.session_bookings FROM PUBLIC;
GRANT SELECT, INSERT, DELETE ON studio.session_bookings TO studio_backend;

DO $$
DECLARE api_role text;
BEGIN
    ALTER TABLE studio.session_bookings ENABLE ROW LEVEL SECURITY;
    ALTER TABLE studio.session_bookings FORCE ROW LEVEL SECURITY;
    CREATE POLICY backend_access ON studio.session_bookings FOR ALL TO studio_backend USING (true) WITH CHECK (true);
    FOREACH api_role IN ARRAY ARRAY['anon','authenticated','service_role'] LOOP
        IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = api_role) THEN
            EXECUTE format('REVOKE ALL ON studio.session_bookings FROM %I', api_role);
        END IF;
    END LOOP;
END $$;
COMMIT;
