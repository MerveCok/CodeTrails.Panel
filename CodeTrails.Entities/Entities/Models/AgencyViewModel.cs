using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CodeTrails.Entities.Models
{
    public class AgencyViewModel
    {
        public AgencyViewModel()
        {
            //AgencyToTransferPriceLists = new List<AgencyToTransferPriceList>();
            //AgencyToTourPriceLists = new List<AgencyToTourPriceList>();
            PaymentTypes =new List<PaymentType>();
        }
      
        public int AgencyId { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public bool IsSupplier { get; set; }
       // public List<AgencyToTransferPriceList> AgencyToTransferPriceLists { get; set; }
        //public List<AgencyToTourPriceList> AgencyToTourPriceLists { get; set; }
        public List<PaymentType> PaymentTypes { get; set; }
    }
}