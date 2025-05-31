using CodeTrails.Entities.TransferEntities;
using System.Collections.Generic;

namespace CodeTrails.Entities.Models
{
    public class TransferPriceListModel
    {
        public int TransferPriceListId { get; set; }
        public string CurrencyName { get; set; }
        public string TransferPriceListName { get; set; }
        public Dictionary<int, bool> TranslationArr { get; set; }
        public DateTime SaleStartDate { get; set; }
        public DateTime SaleEndDate { get; set; }
        public DateTime OperationStartDate { get; set; }
        public DateTime OperationEndDate { get; set; }
        public string SupplierName { get; set; }
    }
}