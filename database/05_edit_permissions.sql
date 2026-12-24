-- Önceden kurulmuş bir veritabanında backend rolüne düzenleme (UPDATE) izinlerini verir:
-- salon ve ders adı, eğitmen adı, cihaz bilgileri ve gelir-gider kayıtları.
-- Yeni kurulumda gerekmez (01_schema.sql zaten içerir). Supabase SQL Editor: postgres rolü.
-- Tablo oluşturmaz, veri değiştirmez; tekrar çalıştırmak zararsızdır.
BEGIN;
GRANT UPDATE (name, hourly_fee) ON studio.trainers TO studio_backend;
GRANT UPDATE (name) ON studio.rooms, studio.lesson_types TO studio_backend;
GRANT UPDATE (name, room_id, quantity) ON studio.devices TO studio_backend;
GRANT UPDATE (entry_date, title, kind, amount) ON studio.finance_entries TO studio_backend;
COMMIT;
