using System;
using System.Linq;

namespace WallpaperApp.Services
{
    public static class MaterialCalculator
    {
        public static int CalculateMaterial(int productTypeId, int materialTypeId, int productCount, double param1, double param2, double warehouseStock)
        {
            using (var db = new WallpaperProductionEntities())
            {
                var productType = db.ProductTypes.FirstOrDefault(p => p.ID == productTypeId);
                var materialType = db.MaterialTypes.FirstOrDefault(m => m.ID == materialTypeId);

                if (productType == null || materialType == null || productCount <= 0 || param1 <= 0 || param2 <= 0 || warehouseStock < 0)
                    return -1;

                double coefficient = productType.DefectCoefficient;

                double scrapRate = materialType.DefectRate;

                double materialPerUnit = param1 * param2 * coefficient;

                double totalNeeded = materialPerUnit * productCount;

                totalNeeded = totalNeeded * (1.0 + scrapRate);

                double toBuy = totalNeeded - warehouseStock;

                if (toBuy < 0) toBuy = 0;

                return (int)Math.Ceiling(toBuy);
            }
        }
    }
}