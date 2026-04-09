go
use DBVENTAS_WEB
go
--REGISTROS EN TABLA ROL
INSERT INTO ROL(Descripcion) VALUES ('ADMINISTRADOR'),('EMPLEADO')

GO
--REGISTROS EN TABLA MENU
INSERT INTO MENU(Nombre,Icono) VALUES
('Mantenedor','fas fa-tools'),
('Clientes','fas fa-user-friends'),
('Compras','fas fa-cart-arrow-down'),
('Ventas','fas fa-cash-register'),
('Reportes','far fa-clipboard')

GO
--REGISTROS EN TABLA SUBMENU
INSERT INTO SUBMENU(IdMenu,Nombre,Controlador,Vista,Icono) VALUES
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Mantenedor'),'Rol','Rol','Crear','fas fa-user-tag'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Mantenedor'),'Asignar Permisos','Permisos','Crear','fas fa-user-lock'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Mantenedor'),'Usuarios','Usuario','Crear','fas fa-users-cog'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Mantenedor'),'Categorias','Categoria','Crear','fab fa-wpforms'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Mantenedor'),'Productos','Producto','Crear','fas fa-box-open'),

((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Clientes'),'Clientes','Cliente','Crear','fas fa-user-shield'),

((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Compras'),'Proveedores','Proveedor','Crear','fas fa-shipping-fast'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Compras'),'Asignar producto a Tienda','Producto','Asignar','fas fa-dolly'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Compras'),'Registrar Compra','Compra','Crear','fas fa-cart-arrow-down'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Compras'),'Consultar Compra','Compra','Consultar','far fa-list-alt'),

((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Ventas'),'Tiendas','Tienda','Crear','fas fa-store-alt'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Ventas'),'Registrar Venta','Venta','Crear','fas fa-cash-register'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Ventas'),'Consultar Venta','Venta','Consultar','far fa-clipboard'),

((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Reportes'),'Productos por tienda','Reporte','Producto','fas fa-boxes'),
((SELECT TOP 1 IdMenu FROM MENU WHERE Nombre = 'Reportes'),'Ventas','Reporte','Ventas','fas fa-shopping-basket')

GO
--REGISTROS EN TABLA TIENDA
INSERT INTO TIENDA(Nombre,RUC,Direccion,Telefono) VALUES ('MotoRepuestos Nicaragua','J0310000001234','Carretera Masaya Km 5, Managua','22781234')

GO
--REGISTROS USUARIO
insert into usuario(Nombres,Apellidos,Correo,Clave,IdTienda,IdRol)
values('Justin','Pavon','justin@motorepuestos.com','a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3',(select TOP 1 IdTienda from TIENDA where Nombre = 'MotoRepuestos Nicaragua'),(select TOP 1 IdRol from ROL where Descripcion = 'ADMINISTRADOR'))
go
insert into usuario(Nombres,Apellidos,Correo,Clave,IdTienda,IdRol)
values('Empleado','MotoRep','empleado@motorepuestos.com','29cfa0f8e37e40a1a7a723aa88eca2cc050f270417969bfbe753f6bc0919aefe',(select TOP 1 IdTienda from TIENDA where Nombre = 'MotoRepuestos Nicaragua'),(select TOP 1 IdRol from ROL where Descripcion = 'EMPLEADO'))

GO
--REGISTROS EN TABLA PERMISOS
INSERT INTO PERMISOS(IdRol,IdSubMenu)
SELECT (select TOP 1 IdRol from ROL where Descripcion = 'ADMINISTRADOR'), IdSubMenu FROM SUBMENU
go
INSERT INTO PERMISOS(IdRol,IdSubMenu,Activo)
SELECT (select TOP 1 IdRol from ROL where Descripcion = 'EMPLEADO'), IdSubMenu, 0 FROM SUBMENU 

go

update p set p.Activo = 1 from PERMISOS p
inner join SUBMENU sm on sm.IdSubMenu = p.IdSubMenu
where sm.Controlador in ('Venta') and p.IdRol = (select TOP 1 IdRol from ROL where Descripcion = 'EMPLEADO')

GO
--REGISTRO EN TABLA CATEGORIA
INSERT INTO CATEGORIA(Descripcion) VALUES
('Partes de Motor'),
('Sistema Eléctrico'),
('Frenos'),
('Suspensión'),
('Accesorios')

GO
--REGISTRO EN TABLA PRODUCTO
INSERT INTO PRODUCTO(Codigo,ValorCodigo,Nombre,Descripcion,IdCategoria)
values
(
RIGHT('000000' + convert(varchar(max),(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO)),6),
(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO),
'Kit de Pistón Yamaha YBR 125',
'Kit completo pistón y anillos para Yamaha YBR 125',
(select top 1 IdCategoria from CATEGORIA where Descripcion = 'Partes de Motor')
)
GO
INSERT INTO PRODUCTO(Codigo,ValorCodigo,Nombre,Descripcion,IdCategoria)
values
(
RIGHT('000000' + convert(varchar(max),(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO)),6),
(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO),
'Batería GS 12V 7Ah',
'Batería para moto 12 voltios 7 amperios',
(select top 1 IdCategoria from CATEGORIA where Descripcion = 'Sistema Eléctrico')
)
GO
INSERT INTO PRODUCTO(Codigo,ValorCodigo,Nombre,Descripcion,IdCategoria)
values
(
RIGHT('000000' + convert(varchar(max),(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO)),6),
(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO),
'Pastillas de Freno Delantero Honda CG 150',
'Juego de pastillas para freno delantero',
(select top 1 IdCategoria from CATEGORIA where Descripcion = 'Frenos')
)
GO
INSERT INTO PRODUCTO(Codigo,ValorCodigo,Nombre,Descripcion,IdCategoria)
values
(
RIGHT('000000' + convert(varchar(max),(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO)),6),
(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO),
'Amortiguador Trasero Suzuki GN 125',
'Amortiguador trasero original',
(select top 1 IdCategoria from CATEGORIA where Descripcion = 'Suspensión')
)
GO
INSERT INTO PRODUCTO(Codigo,ValorCodigo,Nombre,Descripcion,IdCategoria)
values
(
RIGHT('000000' + convert(varchar(max),(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO)),6),
(select isnull(max(ValorCodigo),0) + 1 from PRODUCTO),
'Casco Integral LS2',
'Casco integral LS2 color negro talla M',
(select top 1 IdCategoria from CATEGORIA where Descripcion = 'Accesorios')
)

go
Insert into cliente(tipodocumento,numerodocumento,nombre,direccion,telefono) values 
('CED','0012807850023M','Carlos Martínez','Barrio Martha Quezada, Managua','88551234'),
('CED','0011204650012J','María González','Reparto San Juan, León','89652345'),
('CED','0010509850005R','Juan Pérez','Colonia Centroamérica, Managua','89993456'),
('CED','0012107850018S','Ana López','Barrio Santa Rosa, Masaya','89004567'),
('CED','0011504650009P','José Ramírez','Residencial Las Colinas, Granada','87895678'),
('CED','0011009850011T','Luisa Hernández','Barrio San Sebastián, Estelí','86786789'),
('CED','0010907850003L','Mario Sánchez','Reparto Monte Tabor, Chinandega','85677890'),
('CED','0010804650007N','Sofía Rodríguez','Colonia 14 de Septiembre, Rivas','84568901'),
('CED','0010709850014V','Pedro Gutiérrez','Barrio El Calvario, Matagalpa','83459012'),
('CED','0010607850006Q','Carmen Díaz','Residencial Los Robles, Managua','82340123')

go

insert into PROVEEDOR(ruc,RazonSocial,Telefono,Correo,Direccion) values
('J0310000005678','Importadora Motoparts S.A.','22785678','contacto@motoparts.com.ni','Km 12 Carretera Norte, Managua'),
('J0310000009876','Distribuidora Rápido Moto','22789876','ventas@rapidomoto.com.ni','Reparto San Judas, Managua'),
('J0310000003456','Repuestos Yamaha Nicaragua','22783456','info@yamahani.com.ni','Carretera Masaya Km 4.5, Managua')