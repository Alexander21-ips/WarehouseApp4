using Xunit;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseTests
{
    public class ServicesTests
    {
        private void ClearData()
        {
            DataStorage.Instance.Organizations.Clear();
            DataStorage.Instance.Warehouses.Clear();
            DataStorage.Instance.Products.Clear();
            DataStorage.Instance.Invoices.Clear();
        }

        #region OrganizationService Tests

        [Fact]
        public void OrganizationService_GetAll_ShouldReturnAllOrganizations()
        {
            ClearData();
            var service = new OrganizationService();
            var org1 = new Organization("ООО Ромашка");
            var org2 = new Organization("ИП Иванов");
            service.Add(org1);
            service.Add(org2);

            var result = service.GetAll();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void OrganizationService_GetById_ShouldReturnCorrectOrganization()
        {
            ClearData();
            var service = new OrganizationService();
            var org = new Organization("Тест");
            service.Add(org);

            var result = service.GetById(org.Id);

            Assert.NotNull(result);
            Assert.Equal("Тест", result?.Name);
        }

        [Fact]
        public void OrganizationService_GetById_WithWrongId_ShouldReturnNull()
        {
            ClearData();
            var service = new OrganizationService();

            var result = service.GetById(999);

            Assert.Null(result);
        }

        [Fact]
        public void OrganizationService_Add_ShouldAddOrganization()
        {
            ClearData();
            var service = new OrganizationService();
            var org = new Organization("Тестовая организация");

            service.Add(org);

            Assert.Contains(org, service.GetAll());
        }

        [Fact]
        public void OrganizationService_Add_ShouldThrowException_WhenNameEmpty()
        {
            var service = new OrganizationService();
            var org = new Organization("");

            Assert.Throws<ArgumentException>(() => service.Add(org));
        }

        [Fact]
        public void OrganizationService_Update_ShouldUpdateOrganizationName()
        {
            ClearData();
            var service = new OrganizationService();
            var org = new Organization("Старое имя");
            service.Add(org);

            org.Name = "Новое имя";
            service.Update(org);

            var updated = service.GetById(org.Id);
            Assert.Equal("Новое имя", updated?.Name);
        }

        [Fact]
        public void OrganizationService_Delete_ShouldRemoveOrganization()
        {
            ClearData();
            var service = new OrganizationService();
            var org = new Organization("Тест");
            service.Add(org);

            service.Delete(org.Id);

            Assert.DoesNotContain(org, service.GetAll());
        }

        #endregion

        #region WarehouseService Tests

        [Fact]
        public void WarehouseService_GetAll_ShouldReturnAllWarehouses()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh1 = new Warehouse("Склад 1", "Адрес 1", org.Id);
            var wh2 = new Warehouse("Склад 2", "Адрес 2", org.Id);
            service.Add(wh1);
            service.Add(wh2);

            var result = service.GetAll();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void WarehouseService_GetById_ShouldReturnCorrectWarehouse()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh = new Warehouse("Склад", "Адрес", org.Id);
            service.Add(wh);

            var result = service.GetById(wh.Id);

            Assert.NotNull(result);
            Assert.Equal("Склад", result?.Name);
        }

        [Fact]
        public void WarehouseService_GetByOrganizationId_ShouldReturnCorrectWarehouses()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org1 = new Organization("Орг 1");
            var org2 = new Organization("Орг 2");
            orgService.Add(org1);
            orgService.Add(org2);

            var service = new WarehouseService();
            var wh1 = new Warehouse("Склад 1", "Адрес 1", org1.Id);
            var wh2 = new Warehouse("Склад 2", "Адрес 2", org1.Id);
            var wh3 = new Warehouse("Склад 3", "Адрес 3", org2.Id);
            service.Add(wh1);
            service.Add(wh2);
            service.Add(wh3);

            var result = service.GetByOrganizationId(org1.Id);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void WarehouseService_Add_ShouldAddWarehouse()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh = new Warehouse("Склад", "Адрес", org.Id);

            service.Add(wh);

            Assert.Contains(wh, service.GetAll());
        }

        [Fact]
        public void WarehouseService_Add_ShouldThrowException_WhenNameEmpty()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh = new Warehouse("", "Адрес", org.Id);

            Assert.Throws<ArgumentException>(() => service.Add(wh));
        }

        [Fact]
        public void WarehouseService_Update_ShouldUpdateWarehouse()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh = new Warehouse("Старое имя", "Старый адрес", org.Id);
            service.Add(wh);

            wh.Name = "Новое имя";
            wh.Address = "Новый адрес";
            service.Update(wh);

            var updated = service.GetById(wh.Id);
            Assert.Equal("Новое имя", updated?.Name);
            Assert.Equal("Новый адрес", updated?.Address);
        }

        [Fact]
        public void WarehouseService_Delete_ShouldRemoveWarehouse()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var service = new WarehouseService();
            var wh = new Warehouse("Склад", "Адрес", org.Id);
            service.Add(wh);

            service.Delete(wh.Id);

            Assert.DoesNotContain(wh, service.GetAll());
        }

        #endregion

        #region ProductService Tests

        [Fact]
        public void ProductService_GetAll_ShouldReturnAllProducts()
        {
            ClearData();
            var service = new ProductService();
            var product1 = new Product { Article = "P001", Name = "Товар 1", Price = 100, StockQuantity = 10 };
            var product2 = new Product { Article = "P002", Name = "Товар 2", Price = 200, StockQuantity = 20 };
            service.Add(product1);
            service.Add(product2);

            var result = service.GetAll();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void ProductService_GetById_ShouldReturnCorrectProduct()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Тест", Price = 100, StockQuantity = 10 };
            service.Add(product);

            var result = service.GetById("P001");

            Assert.NotNull(result);
            Assert.Equal("Тест", result?.Name);
        }

        [Fact]
        public void ProductService_GetByWarehouseId_ShouldReturnCorrectProducts()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var whService = new WarehouseService();
            var wh1 = new Warehouse("Склад 1", "Адрес", org.Id);
            var wh2 = new Warehouse("Склад 2", "Адрес", org.Id);
            whService.Add(wh1);
            whService.Add(wh2);

            var productService = new ProductService();
            var product1 = new Product { Article = "P001", Name = "Товар 1", Price = 100, StockQuantity = 10 };
            var product2 = new Product { Article = "P002", Name = "Товар 2", Price = 200, StockQuantity = 20 };
            productService.AddToWarehouse(product1, wh1.Id);
            productService.AddToWarehouse(product2, wh2.Id);

            var result = productService.GetByWarehouseId(wh1.Id);

            Assert.Single(result);
            Assert.Equal("Товар 1", result[0].Name);
        }

        [Fact]
        public void ProductService_Add_ShouldAddProduct()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тестовый товар",
                Category = "Тест",
                Manufacturer = "Тест",
                Supplier = "Тест",
                Price = 100,
                StockQuantity = 10
            };

            service.Add(product);

            Assert.Contains(product, service.GetAll());
        }

        [Fact]
        public void ProductService_AddToWarehouse_ShouldAddProductToWarehouse()
        {
            ClearData();
            var orgService = new OrganizationService();
            var org = new Organization("Тест");
            orgService.Add(org);

            var whService = new WarehouseService();
            var wh = new Warehouse("Склад", "Адрес", org.Id);
            whService.Add(wh);

            var productService = new ProductService();
            var product = new Product { Article = "P001", Name = "Товар", Price = 100, StockQuantity = 10 };

            productService.AddToWarehouse(product, wh.Id);

            var warehouseProducts = productService.GetByWarehouseId(wh.Id);
            Assert.Contains(product, warehouseProducts);
        }

        [Fact]
        public void ProductService_Update_ShouldUpdateProduct()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Старое имя", Price = 100, StockQuantity = 10 };
            service.Add(product);

            product.Name = "Новое имя";
            product.Price = 200;
            service.Update(product);

            var updated = service.GetById("P001");
            Assert.Equal("Новое имя", updated?.Name);
            Assert.Equal(200, updated?.Price);
        }

        [Fact]
        public void ProductService_Delete_ShouldRemoveProduct()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Тест", Price = 100, StockQuantity = 10 };
            service.Add(product);

            service.Delete("P001");

            Assert.DoesNotContain(product, service.GetAll());
        }

        [Fact]
        public void ProductService_ChangeStockQuantity_ShouldIncreaseStock()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Тест", Price = 100, StockQuantity = 50 };
            service.Add(product);

            service.ChangeStockQuantity("P001", 10);

            var updated = service.GetById("P001");
            Assert.Equal(60, updated?.StockQuantity);
        }

        [Fact]
        public void ProductService_ChangeStockQuantity_ShouldDecreaseStock()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Тест", Price = 100, StockQuantity = 50 };
            service.Add(product);

            service.ChangeStockQuantity("P001", -10);

            var updated = service.GetById("P001");
            Assert.Equal(40, updated?.StockQuantity);
        }

        [Fact]
        public void ProductService_ChangeStockQuantity_ShouldNotGoBelowZero()
        {
            ClearData();
            var service = new ProductService();
            var product = new Product { Article = "P001", Name = "Тест", Price = 100, StockQuantity = 5 };
            service.Add(product);

            service.ChangeStockQuantity("P001", -10);

            var updated = service.GetById("P001");
            Assert.Equal(0, updated?.StockQuantity);
        }

        [Fact]
        public void ProductService_Validate_ShouldThrowException_WhenPriceNegative()
        {
            var service = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = -100,
                StockQuantity = 10
            };

            Assert.Throws<ArgumentException>(() => service.Add(product));
        }

        [Fact]
        public void ProductService_Validate_ShouldThrowException_WhenArticleEmpty()
        {
            var service = new ProductService();
            var product = new Product
            {
                Article = "",
                Name = "Тест",
                Price = 100,
                StockQuantity = 10
            };

            Assert.Throws<ArgumentException>(() => service.Add(product));
        }

        [Fact]
        public void ProductService_Validate_ShouldThrowException_WhenNameEmpty()
        {
            var service = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "",
                Price = 100,
                StockQuantity = 10
            };

            Assert.Throws<ArgumentException>(() => service.Add(product));
        }

        #endregion

        #region InvoiceService Tests

        [Fact]
        public void InvoiceService_GetAll_ShouldReturnAllInvoices()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice1 = new Invoice("Входящая", 1);
            var invoice2 = new Invoice("Исходящая", 1);
            service.Add(invoice1);
            service.Add(invoice2);

            var result = service.GetAll();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void InvoiceService_GetById_ShouldReturnCorrectInvoice()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            service.Add(invoice);

            var result = service.GetById(invoice.Id);

            Assert.NotNull(result);
            Assert.Equal("Входящая", result?.Type);
        }

        [Fact]
        public void InvoiceService_GetByWarehouseId_ShouldReturnCorrectInvoices()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice1 = new Invoice("Входящая", 1);
            var invoice2 = new Invoice("Исходящая", 1);
            var invoice3 = new Invoice("Входящая", 2);
            service.Add(invoice1);
            service.Add(invoice2);
            service.Add(invoice3);

            var result = service.GetByWarehouseId(1);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void InvoiceService_Add_ShouldAddInvoice()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);

            service.Add(invoice);

            Assert.Contains(invoice, service.GetAll());
        }

        [Fact]
        public void InvoiceService_Update_ShouldUpdateInvoice()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            service.Add(invoice);

            invoice.Comment = "Новый комментарий";
            invoice.Status = "Проведена";
            service.Update(invoice);

            var updated = service.GetById(invoice.Id);
            Assert.Equal("Новый комментарий", updated?.Comment);
            Assert.Equal("Проведена", updated?.Status);
        }

        [Fact]
        public void InvoiceService_Delete_ShouldRemoveInvoice()
        {
            ClearData();
            var service = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            service.Add(invoice);

            service.Delete(invoice.Id);

            Assert.DoesNotContain(invoice, service.GetAll());
        }

        [Fact]
        public void InvoiceService_PostInvoice_Income_ShouldIncreaseStock()
        {
            ClearData();
            var productService = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = 100,
                StockQuantity = 10
            };
            productService.Add(product);

            var invoiceService = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            invoice.Items.Add(new InvoiceItem("P001", "Тест", 5, 100));
            invoiceService.Add(invoice);

            bool result = invoiceService.PostInvoice(invoice.Id, productService);

            Assert.True(result);
            var updated = productService.GetById("P001");
            Assert.Equal(15, updated?.StockQuantity);
            Assert.Equal("Проведена", invoice.Status);
        }

        [Fact]
        public void InvoiceService_PostInvoice_Outcome_ShouldDecreaseStock()
        {
            ClearData();
            var productService = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = 100,
                StockQuantity = 10
            };
            productService.Add(product);

            var invoiceService = new InvoiceService();
            var invoice = new Invoice("Исходящая", 1);
            invoice.Items.Add(new InvoiceItem("P001", "Тест", 3, 100));
            invoiceService.Add(invoice);

            bool result = invoiceService.PostInvoice(invoice.Id, productService);

            Assert.True(result);
            var updated = productService.GetById("P001");
            Assert.Equal(7, updated?.StockQuantity);
        }

        [Fact]
        public void InvoiceService_PostInvoice_Outcome_ShouldFailWhenNotEnoughStock()
        {
            ClearData();
            var productService = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = 100,
                StockQuantity = 5
            };
            productService.Add(product);

            var invoiceService = new InvoiceService();
            var invoice = new Invoice("Исходящая", 1);
            invoice.Items.Add(new InvoiceItem("P001", "Тест", 10, 100));
            invoiceService.Add(invoice);

            bool result = invoiceService.PostInvoice(invoice.Id, productService);

            Assert.False(result);
            var updated = productService.GetById("P001");
            Assert.Equal(5, updated?.StockQuantity);
            Assert.Equal("Черновик", invoice.Status);
        }

        [Fact]
        public void InvoiceService_PostInvoice_ShouldNotPostTwice()
        {
            ClearData();
            var productService = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = 100,
                StockQuantity = 10
            };
            productService.Add(product);

            var invoiceService = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            invoice.Items.Add(new InvoiceItem("P001", "Тест", 5, 100));
            invoiceService.Add(invoice);

            invoiceService.PostInvoice(invoice.Id, productService);
            bool result = invoiceService.PostInvoice(invoice.Id, productService);

            Assert.False(result);
            var updated = productService.GetById("P001");
            Assert.Equal(15, updated?.StockQuantity);
        }

        [Fact]
        public void InvoiceService_UnpostInvoice_ShouldRevertStock()
        {
            ClearData();
            var productService = new ProductService();
            var product = new Product
            {
                Article = "P001",
                Name = "Тест",
                Price = 100,
                StockQuantity = 10
            };
            productService.Add(product);

            var invoiceService = new InvoiceService();
            var invoice = new Invoice("Входящая", 1);
            invoice.Items.Add(new InvoiceItem("P001", "Тест", 5, 100));
            invoiceService.Add(invoice);

            invoiceService.PostInvoice(invoice.Id, productService);
            bool result = invoiceService.UnpostInvoice(invoice.Id, productService);

            Assert.True(result);
            var updated = productService.GetById("P001");
            Assert.Equal(10, updated?.StockQuantity);
            Assert.Equal("Черновик", invoice.Status);
        }

        #endregion
    }
}
