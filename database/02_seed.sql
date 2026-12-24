-- İlk ekranda görülebilecek ders, salon, eğitmen ve üye örneklerini ekler.
-- Yalnızca sentetik örnek veri. SQL Editor'da yönetici olarak, 01_schema.sql sonrası çalıştırın.
-- Tekrar çalıştırmak mevcut kayıtları güncellemez/silmez ve tarihlerini kaydırmaz.
BEGIN;
INSERT INTO studio.rooms (id, name) VALUES (1, 'Salon 1'), (2, 'Salon 2'), (3, 'Salon 3') ON CONFLICT DO NOTHING;
INSERT INTO studio.trainers (id, name, hourly_fee) VALUES
    (1, 'Ece', 600), (2, 'Deniz', 550), (3, 'Ada', 650), (4, 'Can', 500) ON CONFLICT DO NOTHING;
INSERT INTO studio.lesson_types (id, name) VALUES (1, 'Reformer'), (2, 'Mat Pilates'), (3, 'Yoga') ON CONFLICT DO NOTHING;
INSERT INTO studio.members (id, name, monthly_fee) VALUES
    (1, 'Zeynep Arslan', 1800), (2, 'Elif Kaya', 1800), (3, 'Selin Yıldız', 1800), (4, 'Merve Demir', 1800),
    (5, 'Ayşe Çelik', 1800), (6, 'Burak Şahin', 1800), (7, 'Ceren Öztürk', 1800), (8, 'Emre Koç', 1800),
    (9, 'Gizem Kurt', 1800), (10, 'Mert Özdemir', 1800), (11, 'İrem Aksoy', 1800), (12, 'Pınar Doğan', 1800)
    ON CONFLICT DO NOTHING;
INSERT INTO studio.enrollments (member_id, lesson_type_id)
    SELECT id, (id - 1) % 3 + 1 FROM generate_series(1, 12) AS id ON CONFLICT DO NOTHING;
INSERT INTO studio.sessions (id, session_date, start_time, lesson_type_id, room_id, trainer_id) VALUES
    (1, (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date, '17:00', 1, 1, 1),
    (2, (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date, '18:00', 2, 2, 2),
    (3, (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date + 1, '10:00', 3, 3, 3),
    (4, (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date - 1, '16:00', 1, 1, 4) ON CONFLICT DO NOTHING;
INSERT INTO studio.membership_dues (member_id, period, amount, is_paid, paid_at) VALUES
    (1, to_char(CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul', 'YYYY-MM'), 1800, true, (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date),
    (2, to_char(CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul', 'YYYY-MM'), 1800, false, NULL) ON CONFLICT DO NOTHING;
INSERT INTO studio.session_bookings (session_id, member_id) VALUES
    (1, 1), (1, 2), (1, 4), (2, 3), (2, 5), (3, 6) ON CONFLICT DO NOTHING;
INSERT INTO studio.devices (id, name, room_id, quantity) VALUES
    (1, 'Reformer aleti', 1, 6), (2, 'Pilates matı', 2, 20), (3, 'Pilates topu', 2, 10),
    (4, 'Yoga matı', 3, 15), (5, 'Yoga bloğu', 3, 15) ON CONFLICT DO NOTHING;
INSERT INTO studio.finance_entries (id, entry_date, title, kind, amount) VALUES
    (1, date_trunc('month', CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date, 'Salon kirası', 'expense', 25000),
    (2, date_trunc('month', CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date + 4, 'Elektrik faturası', 'expense', 1800),
    (3, date_trunc('month', CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date + 9, 'Yoga matı satışı', 'income', 3200) ON CONFLICT DO NOTHING;

-- Açık kimliklerle seed sonrası yeni kayıtların kimlikleri çakışmaz; tekrar çalıştırma sequence'i geriye almaz.
SELECT setval('studio.rooms_id_seq', greatest((SELECT max(id) FROM studio.rooms), (SELECT last_value FROM studio.rooms_id_seq)));
SELECT setval('studio.trainers_id_seq', greatest((SELECT max(id) FROM studio.trainers), (SELECT last_value FROM studio.trainers_id_seq)));
SELECT setval('studio.lesson_types_id_seq', greatest((SELECT max(id) FROM studio.lesson_types), (SELECT last_value FROM studio.lesson_types_id_seq)));
SELECT setval('studio.sessions_id_seq', greatest((SELECT max(id) FROM studio.sessions), (SELECT last_value FROM studio.sessions_id_seq)));
SELECT setval('studio.members_id_seq', greatest((SELECT max(id) FROM studio.members), (SELECT last_value FROM studio.members_id_seq)));
SELECT setval('studio.devices_id_seq', greatest((SELECT max(id) FROM studio.devices), (SELECT last_value FROM studio.devices_id_seq)));
SELECT setval('studio.finance_entries_id_seq', greatest((SELECT max(id) FROM studio.finance_entries), (SELECT last_value FROM studio.finance_entries_id_seq)));
COMMIT;
