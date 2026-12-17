using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Database.Migrations;

/// <inheritdoc />
public partial class _20261214212824_AddWorkStatusToAssignmentTrack : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "Inspectors");

        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "InformationRequests");

        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "Departments");

        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "Attachments");

        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "AssignmentTracks");

        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "Assignments");

        migrationBuilder.AddColumn<int>(
            name: "WorkStatus",
            table: "AssignmentTracks",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "WorkStatus",
            table: "AssignmentTracks");

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "Inspectors",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "InformationRequests",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "Departments",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "Attachments",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "AssignmentTracks",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "CreateDate",
            table: "Assignments",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }
}
