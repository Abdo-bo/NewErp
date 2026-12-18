using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class FIXPromotion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingId",
                table: "Promotions");

            migrationBuilder.RenameColumn(
                name: "PromotionSettingId",
                table: "Promotions",
                newName: "PromotionSettingID");

            migrationBuilder.RenameIndex(
                name: "IX_Promotions_PromotionSettingId",
                table: "Promotions",
                newName: "IX_Promotions_PromotionSettingID");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingID",
                table: "Promotions",
                column: "PromotionSettingID",
                principalTable: "PromotionSettings",
                principalColumn: "PromotionSettingId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingID",
                table: "Promotions");

            migrationBuilder.RenameColumn(
                name: "PromotionSettingID",
                table: "Promotions",
                newName: "PromotionSettingId");

            migrationBuilder.RenameIndex(
                name: "IX_Promotions_PromotionSettingID",
                table: "Promotions",
                newName: "IX_Promotions_PromotionSettingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_PromotionSettings_PromotionSettingId",
                table: "Promotions",
                column: "PromotionSettingId",
                principalTable: "PromotionSettings",
                principalColumn: "PromotionSettingId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
