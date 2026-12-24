-- Önceden kurulmuş bir veritabanında backend rolüne ders türü ekleme ve silme izni verir.
-- Yeni kurulumda gerekmez (01_schema.sql zaten içerir). Supabase SQL Editor: postgres rolü.
-- Tablo oluşturmaz; tekrar çalıştırmak zararsızdır.
BEGIN;
GRANT INSERT, DELETE ON studio.lesson_types TO studio_backend;
GRANT USAGE, SELECT ON SEQUENCE studio.lesson_types_id_seq TO studio_backend;
COMMIT;
