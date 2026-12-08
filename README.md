# Rotisería · Trabajo grupal de Programación I

> Trabajo práctico de **Programación I** · Tecnicatura Universitaria en Programación, UTN FRC.
>
> **Proyecto grupal:** lo desarrollamos en equipo seis estudiantes; no es un trabajo individual.

Aplicación de escritorio para gestionar los clientes de una rotisería y consultar información de pedidos, repartos y stock.

## Funcionalidades

- Alta, edición, baja y búsqueda de clientes.
- Seis consultas sobre la base de datos de la rotisería, una por integrante del equipo:
  - Cantidad de pedidos por mes.
  - Clientes con su contacto, preferencia y barrio.
  - Pedidos del último año.
  - Movimiento de repartidores.
  - Clientes activos ordenados por gasto total en pedidos.
  - Productos e ingredientes con los días que faltan para su vencimiento.
- Menú principal con acceso a cada sección y pantalla "Acerca de".

## Tecnologías

| Capa | Stack |
|---|---|
| Aplicación | C#, Windows Forms (.NET Framework 4.7.2) |
| Base de datos | SQL Server, ADO.NET |

Arquitectura en capas: Presentación, Negocio y Datos.

## Cómo ejecutarlo

Abrir `GRUPO 5 TUP PI.sln` en Visual Studio. Necesita la base de datos de la rotisería en una instancia local de SQL Server; el script de creación no forma parte del repositorio. La cadena de conexión (`Conexion`) está en `Properties/Resources.resx` y por defecto apunta a `.\SQLEXPRESS`.
