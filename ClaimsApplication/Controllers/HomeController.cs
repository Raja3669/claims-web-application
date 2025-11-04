using ClaimsApplication.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClaimsApplication.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {

            ViewBag.DuplicateClaims = new List<object>
            {
                new { Createdate = "2023-09-13", TotalClaimCount = 520, DuplicateClaimCount = 120 },
                new { Createdate = "2024-02-21", TotalClaimCount = 326, DuplicateClaimCount = 98 },
                new { Createdate = "2023-10-23", TotalClaimCount = 597, DuplicateClaimCount = 201 },
                new { Createdate = "2022-04-19", TotalClaimCount = 900, DuplicateClaimCount = 367 },
                new { Createdate = "2024-03-23", TotalClaimCount = 299, DuplicateClaimCount = 67 },
                new { Createdate = "2023-09-13", TotalClaimCount = 778, DuplicateClaimCount = 97 },
                new { Createdate = "2020-11-17", TotalClaimCount = 193, DuplicateClaimCount = 20 },
                new { Createdate = "2021-06-19", TotalClaimCount = 867, DuplicateClaimCount = 212 }
            };

            ViewBag.FailedClaims = new List<object>
            {
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_100614.txt", Createdate = "2023-09-13", TotalClaimCount = 20, FailedClaimCount = 10 },
                new { Fliename = "OptumMDHClaims_Final_012022_110720_100614.txt", Createdate = "2024-02-21", TotalClaimCount = 26, FailedClaimCount = 8 },
                new { Fliename = "OptumMDHClaims_Final_012022_110724_100614.txt", Createdate = "2023-10-23", TotalClaimCount = 97, FailedClaimCount = 21 },
                new { Fliename = "OptumMDHClaims_Final_012022_110024_100614.txt", Createdate = "2022-04-19", TotalClaimCount = 150, FailedClaimCount = 37 },
                new { Fliename = "OptumMDHClaims_Final_012022_112024_100614.txt", Createdate = "2024-03-23", TotalClaimCount = 99, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_172024_100614.txt", Createdate = "2023-09-13", TotalClaimCount = 78, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_072024_100614.txt", Createdate = "2020-11-17", TotalClaimCount = 93, FailedClaimCount = 15 },
                new { Fliename = "OptumMDHClaims_Final_01202_1072024_100614.txt", Createdate = "2021-06-19", TotalClaimCount = 67, FailedClaimCount = 22 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_100614.txt", Createdate = "2023-09-13", TotalClaimCount = 20, FailedClaimCount = 10 },
                new { Fliename = "OptumMDHClaims_Final_012022_110720_100614.txt", Createdate = "2024-01-21", TotalClaimCount = 26, FailedClaimCount = 8 },
                new { Fliename = "OptumMDHClaims_Final_012022_110724_100614.txt", Createdate = "2023-11-23", TotalClaimCount = 97, FailedClaimCount = 21 },
                new { Fliename = "OptumMDHClaims_Final_012022_110024_100614.txt", Createdate = "2022-05-19", TotalClaimCount = 150, FailedClaimCount = 37 },
                new { Fliename = "OptumMDHClaims_Final_012022_112024_100614.txt", Createdate = "2024-04-23", TotalClaimCount = 99, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_172024_100614.txt", Createdate = "2023-08-13", TotalClaimCount = 78, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_072024_100614.txt", Createdate = "2020-12-17", TotalClaimCount = 93, FailedClaimCount = 15 },
                new { Fliename = "OptumMDHClaims_Final_01202_1072024_100614.txt", Createdate = "2021-07-19", TotalClaimCount = 67, FailedClaimCount = 22 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_100614.txt", Createdate = "2023-09-13", TotalClaimCount = 20, FailedClaimCount = 10 },
                new { Fliename = "OptumMDHClaims_Final_012022_110720_100614.txt", Createdate = "2024-01-21", TotalClaimCount = 26, FailedClaimCount = 8 },
                new { Fliename = "OptumMDHClaims_Final_012022_110724_100614.txt", Createdate = "2023-06-23", TotalClaimCount = 97, FailedClaimCount = 21 },
                new { Fliename = "OptumMDHClaims_Final_012022_110024_100614.txt", Createdate = "2022-07-19", TotalClaimCount = 150, FailedClaimCount = 37 },
                new { Fliename = "OptumMDHClaims_Final_012022_112024_100614.txt", Createdate = "2024-04-23", TotalClaimCount = 99, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_172024_100614.txt", Createdate = "2023-08-13", TotalClaimCount = 78, FailedClaimCount = 27 },
                new { Fliename = "OptumMDHClaims_Final_012022_072024_100614.txt", Createdate = "2020-12-17", TotalClaimCount = 93, FailedClaimCount = 15 },
                new { Fliename = "OptumMDHClaims_Final_01202_1072024_100614.txt", Createdate = "2021-04-19", TotalClaimCount = 67, FailedClaimCount = 22 }
            };

            ViewBag.ProcessedClaimsStatus = new List<object>
            {
                new { StatusId =  1, ClaimCount = 212 },
                new { StatusId =  2, ClaimCount = 112 },
                new { StatusId =  10, ClaimCount = 212 },
                new { StatusId =  11, ClaimCount = 112 },
                new { StatusId =  20, ClaimCount = 312 },
                new { StatusId =  21, ClaimCount = 112 },
                new { StatusId =  30, ClaimCount = 512 },
                new { StatusId =  99, ClaimCount = 212 }
            };

            ViewBag.ProcessedHeaderClaims = new List<object>
            {
                new { Createdate = "2022-09-13", ClaimCount = 520, FileCount = 120 },
                new { Createdate = "2022-02-21", ClaimCount = 326, FileCount = 98 },
                new { Createdate = "2022-10-23", ClaimCount = 597, FileCount = 201 },
                new { Createdate = "2022-04-19", ClaimCount = 900, FileCount = 367 },
                new { Createdate = "2018-03-23", ClaimCount = 299, FileCount = 67 },
                new { Createdate = "2017-09-13", ClaimCount = 778, FileCount = 97 },
                new { Createdate = "2021-11-17", ClaimCount = 193, FileCount = 20 },
                new { Createdate = "2022-06-19", ClaimCount = 867, FileCount = 212 }
            };

            ViewBag.OptumClaimProcessTable = new List<object>
            {
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_100614.txt", EventId = 491969, TotalClaimLines = 1796238, Duplicates = 100, DataIssues = 281594, TotalClaimsLinesRolledUp = 1509239,
                        TotalClaimLineLoadedToCAS = 1509239, MNFCountLineLevel = 76342, PNFCountLineLevel = 98738, MNFPNFCountLineLevel = 10 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_101448.txt", EventId = 678063, TotalClaimLines = 1793745, Duplicates = 987, DataIssues = 271272, TotalClaimsLinesRolledUp = 1455452,
                        TotalClaimLineLoadedToCAS = 1455452, MNFCountLineLevel = 73943, PNFCountLineLevel = 20391, MNFPNFCountLineLevel = 111 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_205038.txt", EventId = 493850, TotalClaimLines = 1684645, Duplicates = 345, DataIssues = 224440, TotalClaimsLinesRolledUp = 1456086,
                        TotalClaimLineLoadedToCAS = 1000, MNFCountLineLevel = 741417, PNFCountLineLevel = 11596, MNFPNFCountLineLevel = 0 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_205757.txt", EventId = 493905, TotalClaimLines = 1799971, Duplicates = 294, DataIssues = 291561, TotalClaimsLinesRolledUp = 1505645,
                        TotalClaimLineLoadedToCAS = 8483, MNFCountLineLevel = 744903, PNFCountLineLevel = 11974, MNFPNFCountLineLevel = 0 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_210735.txt", EventId = 494104, TotalClaimLines = 2020392, Duplicates = 75, DataIssues = 303239, TotalClaimsLinesRolledUp = 1715734,
                        TotalClaimLineLoadedToCAS = 23456, MNFCountLineLevel = 839381, PNFCountLineLevel = 13253, MNFPNFCountLineLevel = 99 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_211442.txt", EventId = 689398, TotalClaimLines = 1873853, Duplicates = 9, DataIssues = 275441, TotalClaimsLinesRolledUp = 1597281,
                        TotalClaimLineLoadedToCAS = 95907, MNFCountLineLevel = 725757, PNFCountLineLevel = 11893, MNFPNFCountLineLevel = 49 },
                new { Fliename = "OptumMDHClaims_Final_012022_11072024_212208.txt", EventId = 689779, TotalClaimLines = 1964062, Duplicates = 187, DataIssues = 306677, TotalClaimsLinesRolledUp = 1656164,
                        TotalClaimLineLoadedToCAS = 0, MNFCountLineLevel = 825006, PNFCountLineLevel = 14906, MNFPNFCountLineLevel = 17417 }
            };

            ViewBag.OptumProcessLog = new List<OptumProcessLog>()
            {
                new(){ SourceFileName = "test1.txt", EventId = 9234, TotalClaimLines = 823456, DuplicateClaimLines = 22345, DataIssueClaimLines = 123 },
                new(){ SourceFileName = "test2.txt", EventId = 7264, TotalClaimLines = 654321, DuplicateClaimLines = 1456, DataIssueClaimLines = 234 },
                new(){ SourceFileName = "test3.txt", EventId = 9231, TotalClaimLines = 987654, DuplicateClaimLines = 323, DataIssueClaimLines = 345 },
                new(){ SourceFileName = "test4.txt", EventId = 9232, TotalClaimLines = 567890, DuplicateClaimLines = 2500, DataIssueClaimLines = 432 },
                new(){ SourceFileName = "test5.txt", EventId = 9345, TotalClaimLines = 750123, DuplicateClaimLines = 3100, DataIssueClaimLines = 156 },
                new(){ SourceFileName = "test6.txt", EventId = 8234, TotalClaimLines = 800456, DuplicateClaimLines = 290, DataIssueClaimLines = 289 },
                new(){ SourceFileName = "test7.txt", EventId = 9230, TotalClaimLines = 910234, DuplicateClaimLines = 3200, DataIssueClaimLines = 1 },
                new(){ SourceFileName = "test8.txt", EventId = 9239, TotalClaimLines = 678912, DuplicateClaimLines = 24000, DataIssueClaimLines = 256 },
                new(){ SourceFileName = "test9.txt", EventId = 9244, TotalClaimLines = 899876, DuplicateClaimLines = 2800, DataIssueClaimLines = 2298 },
                new(){ SourceFileName = "test10.txt", EventId = 9254, TotalClaimLines = 765432, DuplicateClaimLines = 3300, DataIssueClaimLines = 411 },
                new(){ SourceFileName = "test11.txt", EventId = 9264, TotalClaimLines = 504321, DuplicateClaimLines = 2100, DataIssueClaimLines = 322 },
                new(){ SourceFileName = "test12.txt", EventId = 9274, TotalClaimLines = 950000, DuplicateClaimLines = 4400, DataIssueClaimLines = 4 },
                new(){ SourceFileName = "test13.txt", EventId = 9284, TotalClaimLines = 712345, DuplicateClaimLines = 3700, DataIssueClaimLines = 276 },
                new(){ SourceFileName = "test14.txt", EventId = 9294, TotalClaimLines = 601234, DuplicateClaimLines = 2200, DataIssueClaimLines = 398 },
                new(){ SourceFileName = "test15.txt", EventId = 9334, TotalClaimLines = 890123, DuplicateClaimLines = 83100, DataIssueClaimLines = 9140 },
                new(){ SourceFileName = "test16.txt", EventId = 9334, TotalClaimLines = 923456, DuplicateClaimLines = 3000, DataIssueClaimLines = 12 },
                new(){ SourceFileName = "test17.txt", EventId = 9434, TotalClaimLines = 710000, DuplicateClaimLines = 41, DataIssueClaimLines = 287 },
                new(){ SourceFileName = "test18.txt", EventId = 9534, TotalClaimLines = 840567, DuplicateClaimLines = 3200, DataIssueClaimLines = 220 },
                new(){ SourceFileName = "test19.txt", EventId = 9634, TotalClaimLines = 930123, DuplicateClaimLines = 4000, DataIssueClaimLines = 302 },
                new(){ SourceFileName = "test20.txt", EventId = 9734, TotalClaimLines = 600234, DuplicateClaimLines = 100, DataIssueClaimLines = 478 },
                new(){ SourceFileName = "test21.txt", EventId = 9834, TotalClaimLines = 780456, DuplicateClaimLines = 2800, DataIssueClaimLines = 365 },
                new(){ SourceFileName = "test22.txt", EventId = 9934, TotalClaimLines = 510123, DuplicateClaimLines = 2400, DataIssueClaimLines = 189 },
                new(){ SourceFileName = "test23.txt", EventId = 9034, TotalClaimLines = 940567, DuplicateClaimLines = 3, DataIssueClaimLines = 29 },
                new(){ SourceFileName = "test24.txt", EventId = 10234, TotalClaimLines = 870123, DuplicateClaimLines = 4200, DataIssueClaimLines = 150 },
                new(){ SourceFileName = "test25.txt", EventId = 19234, TotalClaimLines = 620456, DuplicateClaimLines = 2900, DataIssueClaimLines = 176 }

            };

            return View();
        }

        public IActionResult Privacy()
        {
            var email = Request.Cookies["UserEmail"];
            if (string.IsNullOrEmpty(email) || email.Equals("raja.kotapati789@gmail.com"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
