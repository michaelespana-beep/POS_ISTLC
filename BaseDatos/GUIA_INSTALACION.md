# Guía para ejecutar POS_ISTLC en otra computadora

Esta guía sirve para cuando clonas el repositorio desde GitHub en una máquina
distinta (por ejemplo la del laboratorio del instituto), donde **no existe la
base de datos**.

> **Idea clave:** en GitHub solo viaja el **código**. La base de datos, las
> tablas, los datos y los procedimientos almacenados **viven dentro de SQL
> Server**, no en el repositorio. Por eso hay que volver a crearlos en cada
> computadora, y para eso está el script `00_INSTALACION_COMPLETA.sql`.

---

## Antes de empezar: qué debe tener la computadora

| Programa | Para qué | Cómo verificar |
|---|---|---|
| Visual Studio 2022 con "Desarrollo de escritorio de .NET" | compilar el proyecto | abre VS y revisa que pueda abrir `.slnx` |
| .NET 8 SDK | el proyecto es `net8.0-windows` | en una terminal: `dotnet --list-sdks` |
| SQL Server (Express sirve) | guardar los datos | busca el servicio "SQL Server" en Servicios de Windows |
| SQL Server Management Studio (SSMS) | ejecutar el script | menú Inicio → SSMS |
| Internet la primera vez | descargar el paquete NuGet `Microsoft.Data.SqlClient` | — |

---

## Paso 1 — Clonar el repositorio

```bash
git clone https://github.com/ANDERSONMUNOZR/POS_ISTLC.git
```

---

## Paso 2 — Averiguar el nombre del servidor SQL de esa máquina

Este es el paso que más problemas causa: en tu casa el servidor se llama
`ANDER\MSSQLSERVER_2026`, pero en la escuela se llamará de otra forma
(`PC-LAB05\SQLEXPRESS`, `localhost`, etc.).

1. Abre **SSMS**. En la ventana *Conectar al servidor*, el nombre aparece en
   el cuadro **Nombre del servidor**.
2. Para confirmarlo, conéctate y ejecuta:

```sql
SELECT @@SERVERNAME;
```

**Anota exactamente lo que salga**, lo vas a necesitar en el Paso 4.

También fíjate en **Autenticación**:
- *Autenticación de Windows* → es lo normal en el laboratorio.
- *Autenticación de SQL Server* → necesitas usuario y contraseña.

---

## Paso 3 — Crear la base de datos y los procedimientos

1. En SSMS: **Archivo → Abrir → Archivo…**
2. Selecciona `BaseDatos\00_INSTALACION_COMPLETA.sql`
3. Arriba, en la lista de bases de datos, deja **`master`**.
4. Presiona **F5** (Ejecutar).

Este script crea, si no existen:

- la base de datos `POS_ISTLC`
- las tablas `USUARIO`, `CLIENTE`, `PRODUCTOS`
- el usuario para iniciar sesión (`ANDERMUNOZ` / `123456`)
- los 9 procedimientos almacenados

Se puede ejecutar **las veces que quieras**: no borra datos, solo crea lo que
falta y actualiza los procedimientos.

**Al terminar** verás tres resultados abajo: el nombre del servidor, la lista
de objetos creados (deben ser **3 tablas y 9 procedimientos**) y el usuario de
acceso. Si ves eso, la parte de SQL ya está lista.

Para comprobarlo tú mismo:

```sql
USE POS_ISTLC;
SELECT name FROM sys.procedures ORDER BY name;
```

Deben aparecer estos nueve:

```
SP_ACT_CLIENTE     SP_ACT_PRODUCTO    SP_CONS_CLIENTES
SP_CONS_LOGIN      SP_CONS_PRODUCTOS  SP_ELI_CLIENTE
SP_ELI_PRODUCTO    SP_INS_CLIENTE     SP_INS_PRODUCTO
```

---

## Paso 4 — Apuntar la aplicación a ESE servidor

En la carpeta del proyecto (junto a `POS_ISTLC.slnx`) hay un archivo
`conexion.ejemplo.txt`.

1. Cópialo y ponle de nombre **`conexion.txt`**.
2. Descomenta **una** línea (quítale el `#`) y reemplaza el nombre del
   servidor por el que anotaste en el Paso 2. Por ejemplo:

```
Data Source=PC-LAB05\SQLEXPRESS;Initial Catalog=POS_ISTLC;Integrated Security=True;TrustServerCertificate=True;
```

Ese archivo **no se sube a GitHub** (está en `.gitignore`), así que cada
computadora tiene el suyo y no se pisan entre sí. Si no creas el archivo, el
programa usa la cadena que está escrita en `Data_POS_ISTLC\ConexionBD.cs`, que
apunta a tu computadora de casa.

---

## Paso 5 — Compilar y ejecutar

1. Abre `POS_ISTLC.slnx` con Visual Studio.
2. La primera compilación descarga el paquete `Microsoft.Data.SqlClient`
   (necesita internet). Si el laboratorio no tiene internet, ver la sección de
   errores más abajo.
3. Clic derecho en el proyecto **View_POS_ISTLC** → *Establecer como proyecto
   de inicio*.
4. **F5**.
5. Inicia sesión con:

```
Usuario:    ANDERMUNOZ
Contraseña: 123456
```

---

## Errores frecuentes y qué significan

| Mensaje | Causa real | Solución |
|---|---|---|
| *A network-related or instance-specific error… / El servidor no fue encontrado* | El nombre del servidor no es el de esa máquina, o el servicio de SQL está apagado | Paso 2 y Paso 4. Revisa también *Servicios de Windows → SQL Server (…) → Iniciar* |
| *Cannot open database "POS_ISTLC" requested by the login* | La base no existe todavía | Ejecuta `00_INSTALACION_COMPLETA.sql` (Paso 3) |
| *Login failed for user 'sa'* | Esa máquina no tiene el usuario `sa` o usa otra clave | Usa la cadena con `Integrated Security=True` (Windows) |
| *No se encontró el procedimiento almacenado 'SP_...'* | Faltan los procedimientos | Ejecuta `00_INSTALACION_COMPLETA.sql` |
| *El procedimiento SP_CONS_CLIENTES tiene demasiados argumentos especificados* | Quedó una versión vieja del procedimiento (sin el parámetro `@CEDULA`) | Vuelve a ejecutar el script: lo reemplaza con `CREATE OR ALTER` |
| *Invalid object name 'dbo.CLIENTE'* | Estás ejecutando consultas sobre la base equivocada | En SSMS selecciona `POS_ISTLC` arriba, o escribe `USE POS_ISTLC;` |
| *NU1101 / no se pudo restaurar Microsoft.Data.SqlClient* | No hay internet para NuGet | Ver abajo |
| *El certificado de SSL no es de confianza* | Falta `TrustServerCertificate=True` | Agrégalo al final de la cadena |
| La grilla sale vacía y no da error | No hay registros todavía | Es normal: graba un cliente o producto |

### Si el laboratorio no tiene internet (NuGet)

En tu casa, antes de ir, copia la carpeta de paquetes ya descargados:

```
C:\Users\TU_USUARIO\.nuget\packages\microsoft.data.sqlclient
```

y pégala en la misma ruta de la máquina de la escuela. Con eso la restauración
funciona sin conexión.

---

## Cómo llevar también los DATOS (opcional)

El script crea las tablas **vacías**. Si necesitas presentar el proyecto con
clientes y productos ya cargados, tienes dos opciones:

**Opción A — Un script con los INSERT.** En SSMS: clic derecho sobre la base
`POS_ISTLC` → *Tareas* → *Generar scripts…* → selecciona las tablas → en
*Opciones avanzadas* pon **Tipo de datos para script = Esquema y datos**.
Guarda el `.sql`, súbelo al repo y ejecútalo en la otra máquina.

**Opción B — Backup.** Clic derecho en la base → *Tareas* → *Copia de
seguridad*, y en la otra máquina *Restaurar base de datos*. El archivo `.bak`
suele ser pesado, así que es mejor no subirlo a GitHub.

Para un trabajo de clase, lo más práctico es la Opción A o simplemente volver
a grabar tres o cuatro registros de prueba.

---

## Resumen de qué hacer cada vez que cambias de máquina

1. `git clone` (o `git pull`)
2. Averiguar el nombre del servidor → `SELECT @@SERVERNAME`
3. Ejecutar `BaseDatos\00_INSTALACION_COMPLETA.sql` en SSMS
4. Crear `conexion.txt` con el nombre de ese servidor
5. F5 en Visual Studio → entrar con `ANDERMUNOZ` / `123456`

---

## Nota de seguridad

La contraseña del usuario `sa` estaba escrita dentro de `ConexionBD.cs`, y ese
archivo está publicado en GitHub. Ahora la cadena se lee de `conexion.txt`,
que no se sube al repositorio.

Como esa clave (`123456`) ya quedó en el historial de commits, si el servidor
alguna vez se expone fuera de tu computadora, conviene cambiarla en SQL Server.
Para un servidor local de práctica no representa mayor riesgo, pero es buena
costumbre no publicar contraseñas.
