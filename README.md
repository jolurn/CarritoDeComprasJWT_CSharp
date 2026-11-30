# CarritoDeComprasJWT: API de Carrito de Compras Seguro

Este repositorio contiene la implementacion final del modulo de backend del Bootcamp de C#. El proyecto es una Web API construida en ASP.NET Core que gestiona un sistema de carrito de compras, implementando seguridad avanzada y una arquitectura orientada al alto rendimiento.

## 1. Arquitectura y Decisiones de Diseno

Antes de ejecutar el codigo, es crucial entender por que el software se estructuro de esta manera. Las decisiones tomadas reflejan las mejores practicas utilizadas en entornos empresariales reales.

### A. CQRS Ligero (Segregacion de Responsabilidades)

En lugar de depender exclusivamente de Entity Framework Core para todo, hemos dividido las operaciones en dos vias:

* Escrituras (EF Core): Operaciones como POST, PUT y DELETE utilizan Entity Framework Core. EF Core nos proporciona seguimiento de cambios (Tracking), validacion de integridad referencial y transacciones seguras (ACID). Es ideal para asegurar que los datos del carrito no se corrompan.

* Lecturas (Dapper): Operaciones como GET utilizan Dapper. Para mostrar reportes o listar el carrito, no necesitamos el peso del seguimiento de memoria de EF Core. Dapper abre una conexion directa a SQL Server, ejecuta consultas crudas (INNER JOIN) y mapea los resultados a gran velocidad, optimizando los tiempos de respuesta.

### B. Autenticacion Continua (JSON Web Tokens - JWT)

Se elimino la necesidad de solicitar el ID del usuario en el cuerpo de las peticiones HTTP. En su lugar, el sistema emite un JWT tras el inicio de sesion. Este token almacena temporalmente y de forma segura (firmado digitalmente) el ID y el Rol del usuario en su carga util (Payload). El backend extrae esta informacion directamente de la cabecera HTTP (Bearer Token), haciendo la aplicacion "Stateless" (sin estado) y cerrando vulnerabilidades criticas de suplantacion de identidad.

### C. Proteccion de Credenciales (BCrypt)

Las contrasenas jamas se almacenan en texto plano. Se implemento el algoritmo BCrypt, el cual aplica un "Salt" automatico y un factor de trabajo que ralentiza el procesamiento intencionalmente. Esto mitiga ataques de fuerza bruta y de tablas precalculadas en caso de que la base de datos sea comprometida.

### D. Controladores sin Capa de Repositorio

Se inyecto el contexto de base de datos (AppDbContext) y la conexion de Dapper directamente en los controladores. Para operaciones CRUD basicas, crear una interfaz de repositorio adicional solo anade sobreingenieria y complejidad innecesaria. El patron Repositorio ya esta implementado internamente por EF Core mediante los DbSet.

## 2. Requisitos Previos

Para ejecutar este proyecto en su maquina local, necesitara lo siguiente:

* .NET 8 SDK (o superior) instalado.

* SQL Server (Developer, Express o LocalDB) en ejecucion.

* Visual Studio 2022 o 2026, Visual Studio Code o JetBrains Rider.

## 3. Instalacion de Dependencias (Paquetes NuGet)

Si esta construyendo el proyecto desde cero, necesitara instalar las siguientes librerias. Abra la "Consola del Administrador de Paquetes" y ejecute los siguientes comandos:

* Entity Framework Core (Para ORM y base de datos SQL Server):
  `Install-Package Microsoft.EntityFrameworkCore.SqlServer`
  `Install-Package Microsoft.EntityFrameworkCore.Tools`

* Dapper (Para consultas de lectura de alto rendimiento):
  `Install-Package Dapper`
  `Install-Package Microsoft.Data.SqlClient`

* Seguridad y JWT (Para emitir y validar tokens):
  `Install-Package Microsoft.AspNetCore.Authentication.JwtBearer`

* BCrypt (Para el hashing seguro de contrasenas):
  `Install-Package BCrypt.Net-Next`

* Swagger (Para documentar la API y realizar pruebas visuales, usualmente incluido por defecto, pero actualizable asi):
  `Install-Package Swashbuckle.AspNetCore`

## 4. Instrucciones de Configuracion y Ejecucion

### Paso 1: Configurar la Base de Datos

1. Abra el archivo [`appsettings.json`](https://github.com/dabc312GitHub/CarritoDeComprasJWT/blob/master/CarritoDeComprasJWT/appsettings.json)

3. Localice la seccion `ConnectionStrings` y modifique el valor de `DefaultConnection` para que coincida con su servidor SQL local. Por ejemplo, cambie `Server=localhost` por el nombre de su instancia si es diferente.

### Paso 2: Generar la Migracion

La aplicacion utiliza Code-First. La estructura de la base de datos esta definida en las clases de C#.

1. Abra la "Consola del Administrador de Paquetes".

2. Ejecute el siguiente comando para generar el archivo de migracion:
   `Add-Migration Inicial`
   Nota: Verificara que se creo una carpeta llamada "Migrations" en su proyecto.

### Paso 3: Ejecutar la Aplicacion

Pulse el boton "Iniciar" (F5) en su editor.
El archivo `Program.cs` contiene una instruccion especial (`context.Database.Migrate();`) que detectara la migracion pendiente y creara la base de datos en SQL Server automaticamente. Ademas, insertara productos de prueba y los roles predeterminados.

## 5. Guia de Pruebas con Swagger

Una vez que el navegador abra la interfaz de Swagger, siga este flujo secuencial para probar la seguridad y el carrito:

### 1. Registrar un Usuario

* Navegue al endpoint `POST /api/auth/registro`.

* En el cuerpo de la peticion (Body), ingrese un correo electronico valido, una contrasena de su eleccion y establezca `RolId` en 1 (que corresponde al rol de Cliente).

* Ejecute la peticion y espere la respuesta de exito.

### 2. Iniciar Sesion (Obtener el Token)

* Navegue al endpoint `POST /api/auth/login`.

* Ingrese el mismo correo y contrasena que acaba de registrar.

* Al ejecutar, el servidor le devolvera un objeto JSON que contiene una cadena de texto larga. Este es su JWT. Copie UNICAMENTE el valor del token (sin comillas).

### 3. Autorizar la Interfaz de Swagger

* Desplacese a la parte superior de la pagina de Swagger y haga clic en el boton que dice "Authorize".

* En el cuadro de texto que aparece, escriba la palabra `Bearer`, un espacio en blanco, y luego pegue su token.
  Ejemplo: `Bearer eyJhbGciOiJIUzI1Ni...`

* Haga clic en "Authorize" y luego cierre la ventana. Swagger ahora adjuntara este pase de seguridad a todas sus peticiones futuras.

### 4. Operar el Carrito de Compras

* Localice el endpoint `POST /api/carrito/agregar`. Notara que no se le solicita su ID de usuario, unicamente el `ProductoId` y la `Cantidad`. Ingrese `ProductoId: 1` y `Cantidad: 2` y ejecute.

* Localice el endpoint `GET /api/carrito/mis-items` y ejecutelo. El servidor reconocera quien es usted mediante el Token y le devolvera el calculo total de sus productos utilizando Dapper.

* Si intenta ejecutar estos ultimos pasos sin haber autorizado Swagger, recibira un error "401 Unauthorized".
