using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace chillersWebsite.Models
{
    public class Chillers
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int ChillerNum { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    // Standalone Model definitions mirroring your SQL Schema
    public class Owner
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
 
        public int OwnerNum { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsFirstLogin { get; set; } = true;
        public string Postion { get; set; }
    }

    public class Investor
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int InvestNum { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsRentPaid { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public string? PaymentReference { get; set; }
    }

    public class InvestorRentalViewModel
    {
        public int InvestorNum { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public int StoreCount { get; set; }
        public bool IsRentPaid { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public string? PaymentReference { get; set; }

    }
    public class Store
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int StoreNum { get; set; }
        public int InvestNum { get; set; }
        public string StoreName { get; set; }

        [Column("Description")]
        public string Discription { get; set; }

    }

    public class Product
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int ProductNum { get; set; }
        public int? StoreNum { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        // Stored in SQL Server (e.g. "/images/products/guid_filename.jpg")
        public string? ImageUrl { get; set; }

        // Used only for uploading from the form — not a database column
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }

    public class Order
    {
        [Key]
        public int OrderNum { get; set; }
        public int ChillerNum { get; set; }

        [Column("TotalAmount")] // Replace with the exact column name in SSMS tblOrders
        public decimal TotalAmount { get; set; }

        public string Status { get; set; }
    }

    [Table("tbltems")]
    public class Item
    {
        [Key]
        public int ItenNum { get; set; }
        public int OrderNum { get; set; }
        public int ProductNum { get; set; }
        public int Quantity { get; set; }

        [Column("price_at_purchase")]
        public decimal PriceAtPurchase { get; set; }
    }

    public class VwSuperAdminMasterSales
    {
        [Column("Investor Name")] // ◄— Put the EXACT SQL column name here
        public string InvestorName { get; set; }

        [Column("Product Name")]   // ◄— Put the EXACT SQL column name here
        public string Product { get; set; }

        [Column("Unit Price")]  // ◄— Put the EXACT SQL column name here
        public decimal TotalAmount { get; set; }

        [Column("Order Date")]     // ◄— Put the EXACT SQL column name here
        public DateTime SaleDate { get; set; }
    }
    [Table("tblStreams")]
    public class Stream
    {
        [Key]
        public int StreamNum { get; set; }

        [Required]
        [StringLength(150)]
        public string StreamTitle { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(255)]
        public string? StreamUrl { get; set; }

        public DateTime StreamDate { get; set; } = DateTime.Now;

        public int ViewCount { get; set; }

        public bool IsLive { get; set; }
    }


    public class AuthRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
}


}

