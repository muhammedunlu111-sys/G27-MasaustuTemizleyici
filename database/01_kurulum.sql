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

CREATE TABLE IF NOT EXISTS islem_oturumlari (
    id INT NOT NULL AUTO_INCREMENT,
    klasor_yolu VARCHAR(1000) NOT NULL,
    tarih DATETIME NOT NULL,
    geri_alindi TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4;

CREATE TABLE IF NOT EXISTS islem_kayitlari (
    id INT NOT NULL AUTO_INCREMENT,
    oturum_id INT NOT NULL,
    kural_id INT NULL,
    dosya_adi VARCHAR(260) NOT NULL,
    eski_yol VARCHAR(1000) NOT NULL,
    yeni_yol VARCHAR(1000) NOT NULL,
    durum VARCHAR(20) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_kayit_oturum FOREIGN KEY (oturum_id)
        REFERENCES islem_oturumlari (id) ON DELETE CASCADE,
    CONSTRAINT fk_kayit_kural FOREIGN KEY (kural_id)
        REFERENCES kurallar (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4;
