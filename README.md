# HospitalManagement

## Introduccion del proyecto

HospitalManagement es una Web API para administrar procesos clinicos y administrativos de un hospital. El sistema busca centralizar pacientes, personal, medicos, citas, historias clinicas, laboratorio, imagenologia, hospitalizacion, farmacia, inventario, facturacion, pagos y seguros.

La necesidad principal es mantener trazabilidad entre la atencion medica y las operaciones del hospital. Cada area trabaja con informacion relacionada, por lo que el proyecto se organiza por modulos independientes dentro de la capa de aplicacion, respetando la arquitectura base usada en el proyecto actual.

## Arquitectura

- `HospitalManagement.API`: controladores HTTP.
- `HospitalManagement.Application`: casos de uso por modulo, separados en `Commands`, `Queries` y `DTOs`.
- `HospitalManagement.Domain`: entidades, contratos y reglas base.
- `HospitalManagement.Infrastructure`: `AppDbContext`, EF Core, PostgreSQL, repositorios y `UnitOfWork`.

## Organizacion de modulos

Cada modulo tiene esta estructura:

```text
UseCases/{Modulo}UseCases/
  Commands/
    Create{Modulo}UseCase.cs
  Queries/
    Get{Modulo}InfoUseCase.cs
  DTOs/
    {Modulo}Dto.cs
```

Los 20 modulos iniciales son: Pacientes, Personal, Especialidades medicas, Medicos, Citas, Historias clinicas, Diagnosticos, Recetas, Ordenes de laboratorio, Resultados de laboratorio, Imagenologia, Habitaciones, Admisiones, Altas medicas, Cirugias, Farmacia, Inventario, Facturacion, Pagos y Seguros.

## Alcance

La entrega inicial incluye estructura por capas, 20 modulos independientes en aplicacion, entidades de dominio, `DbSet` por modulo en `AppDbContext`, repositorio generico, `UnitOfWork`, configuracion PostgreSQL y endpoint `GET /api/modules` para listar el alcance funcional.

## DbContext y scaffolding

El contexto se encuentra en:

```text
src/HospitalManagement.Infrastructure/Persistence/AppDbContext.cs
```

Crear migracion:

```powershell
dotnet ef migrations add InitialHospitalSchema `
  --project src/HospitalManagement.Infrastructure `
  --startup-project src/HospitalManagement.API `
  --context AppDbContext
```

Aplicar migracion:

```powershell
dotnet ef database update `
  --project src/HospitalManagement.Infrastructure `
  --startup-project src/HospitalManagement.API `
  --context AppDbContext
```

Scaffolding desde base existente respetando carpetas:

```powershell
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=hospital_management_db;Username=postgres;Password=123456" `
  Npgsql.EntityFrameworkCore.PostgreSQL `
  --project src/HospitalManagement.Infrastructure `
  --startup-project src/HospitalManagement.API `
  --context AppDbContext `
  --context-dir Persistence `
  --output-dir Persistence/Scaffolded `
  --force
```
