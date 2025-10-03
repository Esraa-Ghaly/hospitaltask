using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Migrations
{
    public partial class AddDataToDoctorModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Doctors (Id, Name, ImageFileName, Specialty) VALUES (1, 'Mohamed', 'doctor1.jpg', 'Heart');
                INSERT INTO Doctors (Id, Name, ImageFileName, Specialty) VALUES (2, 'Ahmed', 'doctor2.jpg', 'Surgeon');
                INSERT INTO Doctors (Id, Name, ImageFileName, Specialty) VALUES (3, 'Islam', 'doctor3.jpg', 'Surgeon');
                INSERT INTO Doctors (Id, Name, ImageFileName, Specialty) VALUES (4, 'Mohamed', 'doctor4.jpg', 'Dentist');
                INSERT INTO Doctors (Id, Name, ImageFileName, Specialty) VALUES (5, 'Ahmed', 'doctor5.jpg', 'Surgeon');
            ");
            migrationBuilder.Sql("TRUNCATE TABLE Doctor");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Doctors WHERE Id IN (1, 2, 3, 4, 5);");
        }
    }
}
