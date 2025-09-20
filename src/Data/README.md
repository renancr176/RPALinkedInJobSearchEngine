## Banco de dados

Documentation of the [migrations.](https://docs.microsoft.com/pt-br/ef/core/managing-schemas/migrations/)

Open the "Package Manager Console" and select the "Infra.Data" project as the "Default project" option

### Identity Context

Command to generate a new migration
```bash
Add-Migration MigrationName -Context MainDbContext -OutputDir DbContexts/MainContext/Migrations
```
To apply the new migration to the database.
```bash
Update-Database -Context MainDbContext
```

To undo the last migration.
```bash
Update-Database LastMigrationName -Context MainDbContext
Remove-Migration -Context MainDbContext
```