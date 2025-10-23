INSERT INTO public."ProductTypes" ("Name", "ProdTypeFactor") VALUES
('Тип продукции 1', 1),
('Тип продукции 2', 8),
('Тип продукции 3', 3),
('Тип продукции 4', 5);

SELECT * FROM public."ProductTypes"

INSERT INTO public."MaterialTypes" ("Name", "MaterialLossPerc") VALUES
('Пластичные материалы', 0.12),
('Добавка', 0.20),
('Электролит', 0.15),
('Глазурь', 0.30),
('Пигмент', 0.25);

INSERT INTO public."Product" ("ProductType_Id", "Name", "Description", "ImgUrl", "MinCostForPartner") VALUES
(1, 'Керамическая плитка "Базовая"', 'Стандартная керамическая плитка для внутренней отделки помещений', '/images/product1.jpg', 450.00),
(2, 'Декоративный кирпич "Рустик"', 'Декоративный кирпич с фактурной поверхностью для фасадных работ', '/images/product2.jpg', 780.00),
(3, 'Санитарный фаянс "Комфорт"', 'Набор сантехнических изделий из фаянса для ванной комнаты', '/images/product3.jpg', 1200.00),
(4, 'Огнеупорный кирпич "Термо"', 'Специальный огнеупорный кирпич для печей и каминов', '/images/product4.jpg', 950.00),
(1, 'Напольная плитка "Профи"', 'Износостойкая напольная плитка для коммерческих помещений', '/images/product5.jpg', 680.00);

Select * From public."Product"

INSERT INTO public."Materials" ("Name", "MatrialType_Id", "PriceUnitMaterial", "QuantityStock", "MinQuantity", "QuantityPackage", "Units_of_measurement", "Product_Id") VALUES
('Глина', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Пластичные материалы'), 15.29, 1570.00, 5500.00, 30, 1, 1),
('Каолин', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Пластичные материалы'), 18.20, 1030.00, 3500.00, 25, 1, 1),
('Гидрослюда', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Пластичные материалы'), 17.20, 2147.00, 3500.00, 25, 1, 1),
('Монтмориллонит', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Пластичные материалы'), 17.67, 3000.00, 3000.00, 30, 1, 1),
('Перлит', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Добавка'), 13.99, 150.00, 1000.00, 50, 2, 2),
('Стекло', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Добавка'), 2.40, 3000.00, 1500.00, 500, 1, 2),
('Дегидратированная глина', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Добавка'), 21.95, 3000.00, 2500.00, 20, 1, 2),
('Шамот', (SELECT "Id" FROM public."MaterialTypes" WHERE "Name" = 'Добавка'), 27.50, 2300.00, 1960.00, 20, 1, 2);

INSERT INTO public."UnitsOfMeasurement" ("Name") VALUES
('кг'),
('л');