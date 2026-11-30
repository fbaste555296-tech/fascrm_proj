using fas_final.infrastructure.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fas_final.infrastructure.Migrations;

[DbContext(typeof(MasterCrmDbContext))]
[Migration("20261119090000_AddSuperAdminManagement")]
partial class AddSuperAdminManagement;
