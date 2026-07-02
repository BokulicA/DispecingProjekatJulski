-- Kreira tabelu TackaRute (detalj) uz FK na TransportniNalog (celina).
-- Master-detail (celina-deo): brisanje naloga kaskadno brise njegove tacke rute.
-- Pokrenuti jednom, rucno, nad bazom TransportNalozi (nema EF Core migracija u projektu).

USE TransportNalozi;
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'TackaRute')
BEGIN
    CREATE TABLE TackaRute
    (
        TackaID   INT IDENTITY(1,1) PRIMARY KEY,
        NalogID   INT NOT NULL,
        RedniBroj INT NOT NULL,
        Lokacija  NVARCHAR(100) NOT NULL,
        Napomena  NVARCHAR(200) NULL,
        CONSTRAINT FK_TackaRute_TransportniNalog
            FOREIGN KEY (NalogID) REFERENCES TransportniNalog(NalogID)
            ON DELETE CASCADE
    );
END
GO
