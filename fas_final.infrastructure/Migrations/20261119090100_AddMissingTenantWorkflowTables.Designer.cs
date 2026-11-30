using fas_final.infrastructure.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fas_final.infrastructure.Migrations.TenantCrmDb;

[DbContext(typeof(TenantCrmDbContext))]
[Migration("20261119090100_AddMissingTenantWorkflowTables")]
partial class AddMissingTenantWorkflowTables;
