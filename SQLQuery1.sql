SELECT
    (SELECT COUNT(*) FROM Auteurs) AS NombreAuteurs,
    (SELECT COUNT(*) FROM Categories) AS NombreCategories,
    (SELECT COUNT(*) FROM Livres) AS NombreLivres;