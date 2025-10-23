namespace DigimonMVC.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ataques",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreAtaque = c.String(nullable: false),
                        tipoAtaque = c.String(nullable: false),
                        PoderBase = c.Int(nullable: false),
                        DigimonId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Digimons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Nivel = c.String(nullable: false),
                        Tipo = c.String(nullable: false),
                        Elemento = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DigimonAtaques",
                c => new
                    {
                        Digimon_Id = c.Int(nullable: false),
                        Ataque_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Digimon_Id, t.Ataque_Id })
                .ForeignKey("dbo.Digimons", t => t.Digimon_Id, cascadeDelete: true)
                .ForeignKey("dbo.Ataques", t => t.Ataque_Id, cascadeDelete: true)
                .Index(t => t.Digimon_Id)
                .Index(t => t.Ataque_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DigimonAtaques", "Ataque_Id", "dbo.Ataques");
            DropForeignKey("dbo.DigimonAtaques", "Digimon_Id", "dbo.Digimons");
            DropIndex("dbo.DigimonAtaques", new[] { "Ataque_Id" });
            DropIndex("dbo.DigimonAtaques", new[] { "Digimon_Id" });
            DropTable("dbo.DigimonAtaques");
            DropTable("dbo.Digimons");
            DropTable("dbo.Ataques");
        }
    }
}
