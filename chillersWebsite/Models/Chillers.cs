using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace chillersWebsite.Models
{
    public class Chillers
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int ChillerNum { get; set; }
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
<<<<<<< HEAD
        public bool IsRentPaid { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public string? PaymentReference { get; set; }
=======
>>>>>>> 2fe88181585ef6cc33a731e087893af72b6b92a1
    }
    public class Store
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int StoreNum { get; set; }
        public int InvestNum { get; set; }
        public string StoreName { get; set; }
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
        [System.ComponentModel.DataAnnotations.Key]
        public int OrderNum { get; set; }
        public int ChillerNum { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class Item
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int ItenNum { get; set; }
        public int OrderNum { get; set; }
        public int ProductNum { get; set; }
        public int Quantity { get; set; }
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






}

