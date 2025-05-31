namespace CodeTrails.Admin
{
    public static class Routes
    {
        public static class Transfer
        {
            public const string Places = "/transfer/place";
            public const string PlaceUpdate = "/transfer/place-update";
            public const string PlaceDelete = "/transfer/place-delete";
            public const string Vehicles = "/transfer/vehicle";
            public const string VehicleUpdate = "/transfer/vehicle-update";
            public const string VehicleDelete = "/transfer/vehicle-delete";
            public const string VehicleOfDrivers = "/transfer/vehicleofdrivers";
            public const string VehicleOfDriversUpdate = "/transfer/vehicleofdrivers-update";
            public const string VehicleOfDriversDelete = "/transfer/vehicleofdrivers-delete";
            public const string VehiclesOfPlates = "/transfer/vehicleofplates";
            public const string VehiclesOfPlatesUpdate = "/transfer/vehicleofplates-update";
            public const string VehiclesOfPlatesDelete = "/transfer/vehicleofplates-delete";
            public const string TransferRoute = "/transfer/routes";
            public const string TransferRouteCreate = "/transfer/route-create";
            public const string TransferRouteUpdate = "/transfer/route-update";
            public const string TransferRouteDelete = "/transfer/routedelete";
            public const string TransferPriceList = "/transfer/transfer-price-list";
            public const string TransferPriceListCreate = "/transfer/transfer-price-list-create";
            public const string TransferPriceListUpdate = "/transfer/transfer-price-list-update";
            public const string TransferPriceListDelete = "/transfer/transfer-price-list-delete";
            public const string TransferPriceListCopy = "/transfer/transfer-price-list-copy";
            public const string TransferWorkTypes = "/transfer/work-types";
            public const string TransferWorkTypeUpdate = "/transfer/work-type-update";
            public const string TransferWorkTypeDelete = "/transfer/work-type-delete";
        }
    }
}
