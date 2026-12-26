using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using u24892272_Prac09.Models;
using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace u24892272_Prac09.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> productList = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "Blue Pen", Category = "Stationery", Price = 10.50m, Quantity = 100},
            new Product { ProductId = 2, ProductName = "Notebook", Category = "Stationery", Price = 35.00m, Quantity = 50},
            new Product { ProductId = 3, ProductName = "USB Mouse", Category = "Electronics", Price = 250.00m, Quantity = 20},
            new Product { ProductId = 4, ProductName = "Desk Calculator", Category = "Electronics", Price = 180.00m, Quantity = 15},
            new Product { ProductId = 5, ProductName = "File Folder", Category = "Stationery", Price = 25.00m, Quantity = 40}
        };

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetProducts()
        {
            return Json(productList);
        }

        [HttpPost]
        public IActionResult ImportProducts(IFormFile excelFile)
        {
            //Validate the file upload
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Message"] = "Please select a valid Excel file.";
                return RedirectToAction("Index");
            }

            //EPPlus requires this license context configuration for non-commercial use
            ExcelPackage.License.SetNonCommercialPersonal("John Doe");

            //Open and read the Excel file using a memory stream
            using (var stream = new MemoryStream())
            {
                excelFile.CopyTo(stream);
                using (var package = new ExcelPackage(stream))
                {
                    //Target the first worksheet
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    //Loop through the rows (starting at 2 to skip headers)
                    for (int row = 2; row <= rowCount; row++)
                    {
                        var newProduct = new Product
                        {
                            //Generate a new ID based on the current list size
                            ProductId = productList.Count + 1,
                            ProductName = worksheet.Cells[row, 1].Value?.ToString(),
                            Category = worksheet.Cells[row, 2].Value?.ToString(),
                            Price = Convert.ToDecimal(worksheet.Cells[row, 3].Value),
                            Quantity = Convert.ToInt32(worksheet.Cells[row, 4].Value)
                        };

                        //Add to the existing static list
                        productList.Add(newProduct);
                    }
                }
            }

            //Store a success message to display on the view
            TempData["Message"] = "Products were successfully imported!";

            //Refresh the page
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ExportProducts()
        {
            //Retrieve the productList from the C# List<Product>
            var products = productList;

            //Apply the same EPPlus license fix from earlier
            ExcelPackage.License.SetNonCommercialPersonal("");

            //Use EPPlus to create a new Excel workbook and worksheet
            using (var package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Product List");

                //Set the column headings exactly as requested
                worksheet.Cells[1, 1].Value = "ProductId";
                worksheet.Cells[1, 2].Value = "ProductName";
                worksheet.Cells[1, 3].Value = "Category";
                worksheet.Cells[1, 4].Value = "Price";
                worksheet.Cells[1, 5].Value = "Quantity";

                // Make headers bold for readability
                worksheet.Cells["A1:E1"].Style.Font.Bold = true;

                //Add the product information to the worksheet
                int row = 2; //Start on row 2 to skip the headers
                foreach (var product in products)
                {
                    worksheet.Cells[row, 1].Value = product.ProductId;
                    worksheet.Cells[row, 2].Value = product.ProductName;
                    worksheet.Cells[row, 3].Value = product.Category;
                    worksheet.Cells[row, 4].Value = product.Price;
                    worksheet.Cells[row, 5].Value = product.Quantity;
                    row++;
                }

                //Auto-fit the columns to match the data width
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                //Convert the Excel package to a byte array
                var stream = new MemoryStream();
                package.SaveAs(stream);
                var content = stream.ToArray();

                //Return the Excel file to the browser so that the user can download it
                string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                return File(content, contentType, "NewProductsList.xlsx");
            }
        }
    }
}
