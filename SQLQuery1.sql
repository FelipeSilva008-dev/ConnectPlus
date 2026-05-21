Create DataBase ConnectPlus;

use ConnectPlus;
go

create table TipoContato(
	IdTipoContato uniqueIdentifier primary key default ((newId())),
	Titulo varchar(100) not null,
	
);
go

create table Contato(
	IdContato uniqueIdentifier primary key default ((newId())),
	Nome varchar(100) not null,
	FormaContato varchar(256) not null, --telefone, email 
	Imagem varchar(256) not null, --caminho da imagem

	IdTipoContato uniqueIdentifier foreign key references TipoContato(IdTipoContato)
);

