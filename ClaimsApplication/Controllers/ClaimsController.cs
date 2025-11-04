using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClaimsApplication.Controllers
{
    public class ClaimsController : BaseController
    {
        [HttpGet("/duplicates")]
        public ActionResult Index()
        {
            ViewBag.DuplicateClaimsMainList = new List<object>
            {
                new { SourceFileName = "source_filename.txt", InfraEventId = "12345", ClaimNumber = "86758", ClaimType = "O", CreatedDate = "2023-07-22", },
                new { SourceFileName = "source_filename_2.txt", InfraEventId = "22345", ClaimNumber = "86759", ClaimType = "T", CreatedDate = "2024-01-22", },
                new { SourceFileName = "source_filename_3.txt", InfraEventId = "32345", ClaimNumber = "26758", ClaimType = "p", CreatedDate = "2022-04-22", },
                new { SourceFileName = "source_filename_4.txt", InfraEventId = "42345", ClaimNumber = "36758", ClaimType = "Y", CreatedDate = "2023-02-21", },
                new { SourceFileName = "source_filename_5.txt", InfraEventId = "52345", ClaimNumber = "86752", ClaimType = "R", CreatedDate = "2014-01-22", },
                new { SourceFileName = "source_filename_6.txt", InfraEventId = "62345", ClaimNumber = "86757", ClaimType = "E", CreatedDate = "2023-02-12", },
                new { SourceFileName = "source_filename_7.txt", InfraEventId = "72345", ClaimNumber = "86750", ClaimType = "O", CreatedDate = "2011-10-02", },
                new { SourceFileName = "source_filename_8.txt", InfraEventId = "82345", ClaimNumber = "96758", ClaimType = "I", CreatedDate = "2023-09-23", },
                new { SourceFileName = "source_filename_9.txt", InfraEventId = "92345", ClaimNumber = "46758", ClaimType = "E", CreatedDate = "2023-11-24", },
                new { SourceFileName = "source_filename_10.txt", InfraEventId = "02345", ClaimNumber = "56758", ClaimType = "E", CreatedDate = "2018-03-22", },
                new { SourceFileName = "source_filename_11.txt", InfraEventId = "32345", ClaimNumber = "86757", ClaimType = "E", CreatedDate = "2019-08-22", },
                new { SourceFileName = "source_filename_12.txt", InfraEventId = "92345", ClaimNumber = "06758", ClaimType = "P", CreatedDate = "2022-03-22", },
                new { SourceFileName = "source_filename_13.txt", InfraEventId = "22345", ClaimNumber = "16758", ClaimType = "Y", CreatedDate = "2021-04-22", },
                new { SourceFileName = "source_filename_14.txt", InfraEventId = "72345", ClaimNumber = "26758", ClaimType = "T", CreatedDate = "2024-01-22", },
                new { SourceFileName = "source_filename_15.txt", InfraEventId = "62345", ClaimNumber = "66758", ClaimType = "I", CreatedDate = "2022-07-22", },

            };

            ViewBag.DuplicateClaimsDetailList = new List<object>
            {
                new { SourceFileName = "source_filename.txt", InfraEventId = "12345", ClaimNumber = "86758", ClaimType = "O", CreatedDate = "2023-07-22", UpdatedDate = "2023-08-21",   RecType= "BEC", Claimmst = "TEST", ChargeCode = "AA" },
                new { SourceFileName = "source_filename_2.txt", InfraEventId = "22345", ClaimNumber = "86759", ClaimType = "T", CreatedDate = "2024-01-22", UpdatedDate = "2023-08-21" , RecType= "QWE", Claimmst = "TEST_2", ChargeCode = "BB"},
                new { SourceFileName = "source_filename_3.txt", InfraEventId = "32345", ClaimNumber = "26758", ClaimType = "p", CreatedDate = "2022-04-22", UpdatedDate = "2023-08-21" , RecType= "WER", Claimmst = "TEST_3", ChargeCode = "CC"},
                new { SourceFileName = "source_filename_4.txt", InfraEventId = "42345", ClaimNumber = "36758", ClaimType = "Y", CreatedDate = "2023-02-21", UpdatedDate = "2023-08-21" , RecType= "ERT", Claimmst = "TEST_4", ChargeCode = "DD"},
                new { SourceFileName = "source_filename_5.txt", InfraEventId = "52345", ClaimNumber = "86752", ClaimType = "R", CreatedDate = "2014-01-22", UpdatedDate = "2023-08-21" , RecType= "RTY", Claimmst = "TEST_5", ChargeCode = "EE"},
                new { SourceFileName = "source_filename_6.txt", InfraEventId = "62345", ClaimNumber = "86757", ClaimType = "E", CreatedDate = "2023-02-12", UpdatedDate = "2023-08-21" , RecType= "TYU", Claimmst = "TEST_6", ChargeCode = "FF"},
                new { SourceFileName = "source_filename_7.txt", InfraEventId = "72345", ClaimNumber = "86750", ClaimType = "O", CreatedDate = "2011-10-02", UpdatedDate = "2023-08-21" , RecType= "YUI", Claimmst = "TEST_7", ChargeCode = "GG"},
                new { SourceFileName = "source_filename_8.txt", InfraEventId = "82345", ClaimNumber = "96758", ClaimType = "I", CreatedDate = "2023-09-23", UpdatedDate = "2023-08-21" , RecType= "UIO", Claimmst = "TEST_8", ChargeCode = "HH"},
                new { SourceFileName = "source_filename_9.txt", InfraEventId = "92345", ClaimNumber = "46758", ClaimType = "E", CreatedDate = "2023-11-24", UpdatedDate = "2023-08-21" , RecType= "IOP", Claimmst = "TEST_9", ChargeCode = "II"},
                new { SourceFileName = "source_filename_10.txt", InfraEventId = "02345", ClaimNumber = "56758", ClaimType = "E", CreatedDate = "2018-03-22", UpdatedDate = "2023-08-21", RecType= "ASD", Claimmst = "TEST_10", ChargeCode = "OO" },
                new { SourceFileName = "source_filename_11.txt", InfraEventId = "32345", ClaimNumber = "86757", ClaimType = "E", CreatedDate = "2019-08-22", UpdatedDate = "2023-08-21", RecType= "SDF", Claimmst = "TEST_11", ChargeCode = "PP" },
                new { SourceFileName = "source_filename_12.txt", InfraEventId = "92345", ClaimNumber = "06758", ClaimType = "P", CreatedDate = "2022-03-22", UpdatedDate = "2023-08-21", RecType= "DFG", Claimmst = "TEST_12", ChargeCode = "LL" },
                new { SourceFileName = "source_filename_13.txt", InfraEventId = "22345", ClaimNumber = "16758", ClaimType = "Y", CreatedDate = "2021-04-22", UpdatedDate = "2023-08-21", RecType= "FGH", Claimmst = "TEST_13", ChargeCode = "KK" },
                new { SourceFileName = "source_filename_14.txt", InfraEventId = "72345", ClaimNumber = "26758", ClaimType = "T", CreatedDate = "2024-01-22", UpdatedDate = "2023-08-21", RecType= "GHJ", Claimmst = "TEST_14", ChargeCode = "HH" },
                new { SourceFileName = "source_filename_15.txt", InfraEventId = "62345", ClaimNumber = "66758", ClaimType = "I", CreatedDate = "2022-07-22", UpdatedDate = "2023-08-21", RecType= "HJK", Claimmst = "TEST_15", ChargeCode = "NN" },

            };

            return View();
        }

        public ActionResult Details(int id)
        {
            var email = Request.Cookies["UserEmail"];
            if (string.IsNullOrEmpty(email) || email.Equals("raja.kotapati789@gmail.com"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }
    }
}
