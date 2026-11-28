using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeVitalsNullableAndComprehensive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "WeightKg",
                table: "VitalsRecords",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<double>(
                name: "TemperatureCelsius",
                table: "VitalsRecords",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<int>(
                name: "HeartRateBpm",
                table: "VitalsRecords",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "BloodPressure",
                table: "VitalsRecords",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<double>(
                name: "BloodGlucose",
                table: "VitalsRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Bmi",
                table: "VitalsRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HeadCircumferenceCm",
                table: "VitalsRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HeightCm",
                table: "VitalsRecords",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrthostaticVitals",
                table: "VitalsRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OxygenSaturation",
                table: "VitalsRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PainLevel",
                table: "VitalsRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PeakFlow",
                table: "VitalsRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RespiratoryRate",
                table: "VitalsRecords",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BloodGlucose",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "Bmi",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "HeadCircumferenceCm",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "HeightCm",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "OrthostaticVitals",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "OxygenSaturation",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "PainLevel",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "PeakFlow",
                table: "VitalsRecords");

            migrationBuilder.DropColumn(
                name: "RespiratoryRate",
                table: "VitalsRecords");

            migrationBuilder.AlterColumn<double>(
                name: "WeightKg",
                table: "VitalsRecords",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "TemperatureCelsius",
                table: "VitalsRecords",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HeartRateBpm",
                table: "VitalsRecords",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BloodPressure",
                table: "VitalsRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
