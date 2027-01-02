-- Örnek kurallar. Tekrar çalıştırılırsa var olanlar değişmez.
INSERT IGNORE INTO kurallar (tur, deger, hedef_klasor, oncelik) VALUES
    ('Ad',     'odev',  'Odevler',   1),
    ('Uzanti', '.pdf',  'Belgeler', 10),
    ('Uzanti', '.docx', 'Belgeler', 10),
    ('Uzanti', '.xlsx', 'Belgeler', 10),
    ('Uzanti', '.jpg',  'Resimler', 10),
    ('Uzanti', '.png',  'Resimler', 10),
    ('Uzanti', '.mp4',  'Videolar', 10),
    ('Uzanti', '.mp3',  'Muzik',    10),
    ('Uzanti', '.zip',  'Arsivler', 10),
    ('Eski',   '180',   'Eskiler',  90);
