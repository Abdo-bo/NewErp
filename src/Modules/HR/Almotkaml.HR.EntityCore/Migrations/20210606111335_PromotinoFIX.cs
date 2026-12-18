using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class PromotinoFIX : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionSettings_Promotions_PromotionId",
                table: "PromotionSettings");

            migrationBuilder.DropIndex(
                name: "IX_PromotionSettings_PromotionId",
                table: "PromotionSettings");

            migrationBuilder.DropColumn(
                name: "PromotionId",
                table: "PromotionSettings");

            migrationBuilder.AddColumn<int>(
                name: "PromotionSettingId",
                table: "Promotions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_PromotionSettingId",
                table: "Promotions",
                column: "PromotionSettingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingId",
                table: "Promotions",
                column: "PromotionSettingId",
                principalTable: "PromotionSettings",
                principalColumn: "PromotionSettingId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_PromotionSettingId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "PromotionSettingId",
                table: "Promotions");

            migrationBuilder.AddColumn<int>(
                name: "PromotionId",
                table: "PromotionSettings",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionSettings_PromotionId",
                table: "PromotionSettings",
                column: "PromotionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionSettings_Promotions_PromotionId",
                table: "PromotionSettings",
                column: "PromotionId",
                principalTable: "Promotions",
                principalColumn: "PromotionId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
