using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebGoiYMuaSam.Models;
using Microsoft.Data.SqlClient;

namespace WebGoiYMuaSam.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public IActionResult Index(string searchString)
        {
            List<RecommendationRule> rules = new List<RecommendationRule>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT p.ProductName AS ProductA, 
                   p.Price,
                   ISNULL(MAX(r.Lift), 0) AS Lift
            FROM Products p
            LEFT JOIN RecommendationRules r ON p.ProductName = r.ProductA
            WHERE 1=1 ";

                if (!string.IsNullOrEmpty(searchString))
                {
                    query += " AND p.ProductName LIKE @search ";
                }

                query += " GROUP BY p.ProductName, p.Price ORDER BY Lift DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(searchString))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchString + "%");
                    }

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rules.Add(new RecommendationRule
                            {
                                ProductA = reader["ProductA"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                ProductB = "",
                                Lift = Convert.ToDouble(reader["Lift"])
                            });
                        }
                    }
                }
            }
            ViewData["CurrentFilter"] = searchString;
            return View(rules);
        }

        public IActionResult Details(string productName)
        {
            if (string.IsNullOrEmpty(productName)) return RedirectToAction("Index");

            List<RecommendationRule> suggestions = new List<RecommendationRule>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            decimal productPrice = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string priceQuery = "SELECT Price FROM Products WHERE ProductName = @name";
                using (SqlCommand priceCmd = new SqlCommand(priceQuery, conn))
                {
                    priceCmd.Parameters.AddWithValue("@name", productName);
                    var result = priceCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        productPrice = Convert.ToDecimal(result);
                    }
                }

                string query = "SELECT ProductB, Support, Confidence, Lift FROM RecommendationRules WHERE ProductA = @name ORDER BY Lift DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", productName);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suggestions.Add(new RecommendationRule
                            {
                                ProductA = productName,
                                ProductB = reader["ProductB"] != DBNull.Value ? reader["ProductB"].ToString() : "",
                                Support = reader["Support"] != DBNull.Value ? Convert.ToDouble(reader["Support"]) : 0,
                                Confidence = reader["Confidence"] != DBNull.Value ? Convert.ToDouble(reader["Confidence"]) : 0,
                                Lift = reader["Lift"] != DBNull.Value ? Convert.ToDouble(reader["Lift"]) : 0
                            });
                        }
                    }
                }
            }

            ViewBag.ProductName = productName;
            ViewBag.ProductPrice = productPrice;
            return View(suggestions);
        }

        public IActionResult Dashboard()
        {
            List<RecommendationRule> topRules = new List<RecommendationRule>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 5 ProductA + ' & ' + ProductB as Pair, Lift FROM RecommendationRules ORDER BY Lift DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topRules.Add(new RecommendationRule
                            {
                                ProductA = reader["Pair"].ToString(),
                                Lift = Convert.ToDouble(reader["Lift"])
                            });
                        }
                    }
                }
            }
            return View(topRules);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}