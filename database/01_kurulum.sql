-- Önce veritabanını seçin (00_veritabani.sql).
CREATE TABLE IF NOT EXISTS kurallar (
    id INT NOT NULL AUTO_INCREMENT,
    tur VARCHAR(20) NOT NULL,
    deger VARCHAR(100) NOT NULL,
    hedef_klasor VARCHAR(100) NOT NULL,
    oncelik INT NOT NULL DEFAULT 10,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT uq_kural UNIQUE (tur, deger),
    CONSTRAINT ck_kural_tur CHECK (tur IN ('Uzanti', 'Ad', 'Eski')),
    CONSTRAINT ck_kural_oncelik CHECK (oncelik BETWEEN 1 AND 100)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4;
