-- CREATE DATABASE ReservacionesDB


use ReservacionesDB;

CREATE TABLE Sala
(
Id int not null identity(1,1),
Nombre varchar(200) not null,
Capacidad int not null,
Ubicacion varchar(200) not null,
Activa bit not null,
HoraInicio time not null,
HoraFin time not null,
constraint PK_Sala_Id primary key(Id),
constraint UQ_Sala_Nombre unique(Nombre),
);

Create table ReservacionEstado
(
Id int not null identity(1,1),
Nombre varchar(100) not null,
constraint PK_ReservacionEstado_Id primary key(Id),
)

Create table Reservacion
(
Id int not null identity(1,1),
SalaId int not null,
CorreoOrganizador varchar(50) not null,
Titulo varchar(100) not null,
Fecha datetime not null,
HoraInicio time not null,
HoraFin time not null,
EstadoId int not null,
constraint PK_Reservacion_Id primary key(Id),
constraint FK_Reservacion_SalaId FOREIGN KEY (SalaId) REFERENCES Sala(Id),
constraint FK_Reservacion_EstadoId FOREIGN KEY (EstadoId) REFERENCES ReservacionEstado(Id)
)

Create table ReservacionDetalle
(
Id int not null identity(1,1),
ReservacionId int not null,
NombreAsistente varchar(100) not null,
constraint PK_ReservacionDetalle_Id primary key(Id),
constraint FK_ReservacionDetalle_ReservacionId FOREIGN KEY (ReservacionId) REFERENCES Reservacion(Id),
)

insert into ReservacionEstado
values('Confirmada'), ('Cancelada'), ('Completada')