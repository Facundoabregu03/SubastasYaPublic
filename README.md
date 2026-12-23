# SubastasYa

### Plataforma web de subastas online desarrollada con .NET, Blazor y SQL Server.

**SubastasYa** es una plataforma web que permite a los usuarios publicar subastas, participar mediante pujas y administrar sus fondos a través de una billetera virtual.

El sistema incorpora reglas de negocio orientadas a garantizar la integridad de las operaciones y la equidad durante las subastas. Entre ellas se destacan la validación del saldo disponible antes de realizar una oferta, las restricciones para evitar pujas inválidas y un mecanismo de extensión dinámica del tiempo (*Anti-sniping*), que permite mantener la competitividad de las subastas hasta su finalización.

El proyecto fue desarrollado utilizando **Clean Architecture**, buscando mantener una separación clara de responsabilidades, reducir el acoplamiento entre componentes y facilitar el mantenimiento y la evolución del sistema.

---

## Funcionalidades principales

- **Gestión de usuarios:** registro, autenticación y confirmación de correo electrónico.
- **Gestión de subastas:** creación, consulta y administración de subastas.
- **Sistema de pujas:** validación de ofertas, incrementos mínimos y control de concurrencia.
- **Billetera virtual:** administración de fondos y retención de saldo durante las pujas.
- **Actualizaciones en tiempo real:** comunicación mediante SignalR para mantener actualizada la información de las salas.
- **Sistema de notificaciones:** notificaciones sobre eventos relevantes de las subastas.
- **Seguridad:** autenticación mediante JWT y recuperación de contraseñas.
- **Anti-sniping:** extensión automática del tiempo de finalización cuando se reciben ofertas cerca del cierre.

## Tecnologías utilizadas

| Tecnología | Funcionalidad |
|---|---|
| C# / .NET 8 | Desarrollo de la aplicación. |
| ASP.NET Core Web API | Exposición de endpoints REST. |
| Blazor Server | Desarrollo de la interfaz web interactiva. |
| MudBlazor | Biblioteca de componentes visuales. |
| Entity Framework Core | ORM y persistencia de datos. |
| SQL Server | Sistema gestor de base de datos. |
| MediatR | Despacho de solicitudes hacia sus respectivos handlers. |
| CQRS | Separación de operaciones de lectura y escritura. |
| FluentValidation | Validación de solicitudes y reglas de entrada. |
| AutoMapper | Mapeo entre objetos y DTOs. |
| SignalR | Comunicación en tiempo real. |
| MailKit / SMTP | Envío de correos electrónicos. |
| Docker Compose | Orquestación de los servicios de la aplicación. |
| Postman | Pruebas de endpoints y escenarios funcionales. |
| xUnit / Moq | Pruebas automatizadas unitarias e integración. |

## Arquitectura

### Clean Architecture

La solución sigue los principios de Clean Architecture, organizando el código en capas con responsabilidades diferenciadas y manteniendo la dirección de las dependencias hacia el núcleo de la aplicación.

### Patrones y principios utilizados

- **CQRS:** separación de las operaciones de lectura (*Queries*) y escritura (*Commands*).
- **MediatR:** mediador encargado de despachar las solicitudes hacia sus respectivos handlers.
- **Dependency Injection:** inversión de dependencias y resolución de implementaciones.
- **FluentValidation:** validación de las solicitudes antes de ejecutar los casos de uso.
- **AutoMapper:** transformación entre entidades y objetos de transferencia de datos (DTOs).
- **Repository Pattern:** abstracción del acceso a los datos.
- **JWT:** mecanismo de autenticación mediante tokens.

### Documentación de arquitectura

Para conocer en detalle la organización interna del sistema, sus componentes, comunicaciones e infraestructura, consultar:

- [Arquitectura del sistema - Modelo C4](./Docs/Architecture/README.md)
- [Modelo entidad-relación - Base de datos](./Docs/Database/README.md)

---

## Requisitos previos

- Docker Desktop o Docker Engine.
- Docker Compose.
- Postman (opcional, para ejecutar la colección de pruebas).

## Configuración y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/Facundoabregu03/SubastasYaPublic.git
cd SubastasYaPublic
```

### 2. Configurar las variables de entorno

Tomar como referencia el archivo `.env.example.env` y crear el archivo de variables de entorno esperado por `docker-compose.yml`.

Completar las variables necesarias para la configuración de los servicios.

**Importante:** no publicar archivos `.env` ni credenciales reales en el repositorio.

### 3. Iniciar los servicios

Desde la raíz del proyecto, ejecutar:

```bash
docker compose up --build -d
```

### 4. Consultar el estado de los contenedores

```bash
docker compose ps
```

Una vez iniciados los servicios, la aplicación estará disponible según los puertos configurados en Docker Compose.

### 5. Acceso a la aplicacion
|Servicio|Direccion|
|---|---|
|Aplicacion Web| http://localhost:3000
|API| http://localhost:8080|
|Almacenamiento de correo|http://localhost:5000|
|SQL Server| localhost:1433|

---

## Pruebas

Durante el desarrollo se realizaron pruebas unitarias, de integración y pruebas funcionales mediante Postman.

Entre los escenarios funcionales contemplados se encuentran:

- Creación y consulta de subastas.
- Validaciones de las pujas.
- Restricciones sobre las ofertas de los usuarios.
- Operaciones de billetera.
- Comportamiento ante solicitudes concurrentes.
- Flujos de autenticación y administración de usuarios.

### Ejecutar la colección de Postman

La solución incluye una colección de Postman para verificar los principales endpoints y escenarios funcionales.

1. Iniciar los servicios mediante Docker Compose.
2. Esperar a que la base de datos y la API estén disponibles.
3. Importar los archivos:
   - `SubastaYaTest.postman_collection.json`
   - `EnviromentSubastaYa.postman_environment`
4. Seleccionar el environment importado.
5. Abrir la colección y ejecutar **Run**, respetando el orden de las solicitudes.

Los datos semilla se cargan automáticamente en la base de datos para facilitar la ejecución de las pruebas.

---

## Usuarios de prueba

Las siguientes cuentas están destinadas exclusivamente a probar los flujos de autenticación y las funcionalidades de la aplicación en el entorno local.

| Correo | Rol / finalidad |
|---|---|
| vendedor@test.com | Vendedor |
| comprador1@test.com | Comprador |
| comprador2@test.com | Comprador |
| sinfondos@test.com | Usuario sin fondos suficientes |

**Contraseña para las cuentas de prueba:**

```text
@UnaPasswordSeed123!
```

Estas credenciales corresponden a datos de prueba y no deben utilizarse en entornos productivos.

## Confirmación de correo electrónico (smtp4dev)

**SubastasYa utiliza SMTP** para el envío de correos electrónicos durante los procesos de registro y recuperación de contraseña.

Para el entorno de desarrollo, se utiliza **smtp4dev**, un servidor SMTP local que permite visualizar los mensajes enviados por la aplicación sin necesidad de configurar una cuenta de correo real.

#### Una vez iniciados los servicios mediante Docker Compose:

- Registrar un usuario desde la interfaz web.
- Abrir la interfaz de **smtp4dev** en el navegador: http://localhost:5000.
- Localizar el correo de confirmación enviado por **SubastasYa**.
- Abrir el mensaje y acceder al enlace de confirmación.
- Una vez validado el token, la cuenta quedará habilitada para iniciar sesión.
- El mismo entorno permite visualizar los correos correspondientes al proceso de recuperación de contraseña.

**Nota**: smtp4dev se utiliza exclusivamente para desarrollo y pruebas locales.

---

## Autor

**Facundo Abregú**
