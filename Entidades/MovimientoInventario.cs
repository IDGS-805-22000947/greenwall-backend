using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenWall.Api.Entidades
{
    public class MovimientoInventario
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public virtual Material Material { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } // "Entrada" o "Salida"

        // Columnas de Entrada
        public int CantidadEntrada { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal CostoUnitarioEntrada { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal Debe { get; set; }

        // Columnas de Salida
        public int CantidadSalida { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal Haber { get; set; }

        // Columnas de Saldo (Snapshot en el momento de la transacción)
        public int SaldoCantidad { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal SaldoValor { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal CostoPromedioPonderado { get; set; }
    }
}