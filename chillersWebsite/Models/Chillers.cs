using Microsoft.EntityFrameworkCore;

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
        [System.ComponentModel.DataAnnotations.Key]
        public int OwnerNum { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Postion { get; set; }
    }

    public class Investor
    {
        [System.ComponentModel.DataAnnotations.Key]
        public int InvestNum { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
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






}

