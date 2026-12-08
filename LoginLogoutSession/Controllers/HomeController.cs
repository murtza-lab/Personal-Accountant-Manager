using LoginLogoutSession.Models;
using LoginLogoutSession.SessionAuthorize;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LoginLogoutSession.Controllers
{
    public class HomeController : Controller
    {
       private readonly ExpenseTrackerDbContext Read;

        public HomeController(ExpenseTrackerDbContext read)
        {
            Read = read;
        }
        public IActionResult Index()
        {
            return View();
        }
        [SessionAuthorization]
        
        public IActionResult ExpenseIndex()
        {
            var myE = Read.Expenses.ToList();

            return View(myE);
        }
        public IActionResult ExpenseEdit(int id)
        {
           var findExpense = Read.Expenses.Find(id);
            return View(findExpense);
        }
        [HttpPost]
        public IActionResult ExpenseEdit(Expense updateExpense)
        {
            Read.Expenses.Update(updateExpense);
            Read.SaveChanges();
            return RedirectToAction("ExpenseIndex");
        }
        public IActionResult ExpenseDelete(int id)
        {
           var deleteExpense= Read.Expenses.Find(id);

            return View(deleteExpense);
        }
        [HttpPost]
        public IActionResult ExpenseDelete(Expense deleteExpense)
        {
            Read.Expenses.Remove(deleteExpense);
            Read.SaveChanges();
            return RedirectToAction("ExpenseIndex");
        }
        public IActionResult ExpenseDetails(int id)
        {
            var details = Read.Expenses.Find(id);

            return View(details);
        }
        public IActionResult ExpenseDailyCalender(int? month, int? year)
        {
            month ??= DateTime.Now.Month;
            year ??= DateTime.Now.Year;
            
            
            

            ViewBag.Month = month;
            ViewBag.Year = year;

            ViewBag.Expenses = Read.Expenses
    .Where(x => x.ExpenseDate.Month == month &&
                x.ExpenseDate.Year == year)
    .GroupBy(x => x.ExpenseDate)
    .Select(g => new 
    {
        Date = g.Key,
        TotalExpense = g.Sum(x => x.Amount)
    })
    .ToList();

            //ViewBag.Expenses = Read.Expenses
            //    .Where(x => x.ExpenseDate.Month == month
            //             && x.ExpenseDate.Year == year)
            //    .GroupBy(x => x.ExpenseDate.Date)
            //    .Select(g => new
            //    {
            //        Date = g.Key,
            //        TotalExpense = g.Sum(x => x.Amount)
            //    })
            //    .ToList();

            return View();
        }



        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }
        

        [HttpPost]
        public IActionResult Login(UserCredential user)
        {
            var myUser = Read.UserCredentials.Where(x => x.UserName == user.UserName && x.UserPassword == user.UserPassword).FirstOrDefault();
            if(myUser != null)
            {
                HttpContext.Session.SetString("UserSession", myUser.UserName);
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Message = " Invalid Credentials";
            }

            return View();
        }
       
        public IActionResult Registration()
        {
            return View();
        }
       
        [HttpPost]
        public IActionResult Registration(UserCredential userData)
        {
            Read.UserCredentials.Add(userData);
            Read.SaveChanges();
            return RedirectToAction("Login");
        }
        [SessionAuthorization]
        public IActionResult Expensesreport()
        {
            ViewBag.MonthlyExpense = Read.Expenses.Where(x => x.ExpenseDate.Month == DateTime.Now.Month).Sum(x => x.Amount);
            ViewBag.TotalExpense = Read.Expenses.Sum(x => x.Amount);
            return View();
        }
        [SessionAuthorization]
        [HttpPost]
        public IActionResult Expensesreport(Expense ee)
        {
            Read.Expenses.Add(ee);
            Read.SaveChanges();

            return RedirectToAction("ExpenseIndex");
           
        }

        [SessionAuthorization]
        public IActionResult Dashboard()
        {
            
            ViewBag.MonthlyIncome = Read.IncomeAxisBanks.Where(x => x.TransactionDate.Month == DateTime.Now.Month && x.TransactionDate.Year == DateTime.Now.Year).Sum(x => x.Amount);
            ViewBag.MontlyExpense = Read.Expenses.Where(x => x.ExpenseDate.Month  == DateTime.Now.Month && x.ExpenseDate.Year == DateTime.Now.Year).Sum(x => x.Amount);
            ViewBag.Transactions = Read.Expenses.Where(x => x.ExpenseDate.Month == DateTime.Now.Month && x.ExpenseDate.Year == DateTime.Now.Year).Count();
            ViewBag.AvailableBalance = ViewBag.MonthlyIncome - ViewBag.MontlyExpense;
            ViewBag.DailyExpense = Read.Expenses.Where(x => x.ExpenseDate.Day == DateTime.Now.Day).Sum(x => x.Amount);
            //           var transactions = new List<dynamic>(); -------For overall trasactions

            //           transactions.AddRange(
            //    Read.IncomeAxisBanks.Select(x => new
            //    {
            //        Date = Convert.ToDateTime(x.TransactionDate),
            //        Type = "Income",
            //        Category = x.IncomeSource,
            //        Description = x.Description,
            //        Amount = x.Amount
            //    }).ToList<dynamic>()
            //);

            //           transactions.AddRange(
            //               Read.Expenses.Select(x => new
            //               {
            //                   Date = Convert.ToDateTime(x.ExpenseDate),
            //                   Type = "Expense",
            //                   Category = x.Category,
            //                   Description = x.Description,
            //                   Amount = x.Amount
            //               }).ToList<dynamic>()
            //           );

            //           transactions.AddRange(
            //               Read.SavingsJkbanks.Select(x => new
            //               {
            //                   Date = Convert.ToDateTime(x.TransactionDate),
            //                   Type = "Savings",
            //                   Category = x.IncomeSource,
            //                   Description = x.Description,
            //                   Amount = x.Amount
            //               }).ToList<dynamic>()
            //           );
            //           ViewBag.RecentTransactions = transactions
            //   .OrderByDescending(x => Convert.ToDateTime(x.Date))
            //   .Take(50)
            //   .ToList();


            return View();
        }
        public IActionResult Logout()
        {
            if(HttpContext.Session.GetString("UserSession") != null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            return View();
        }
        [SessionAuthorization]
        public IActionResult ViewReports()
        {
            //Health
            decimal totalIncome = Read.IncomeAxisBanks.Sum(x => x.Amount);

            decimal totalExpense = Read.Expenses.Sum(x => x.Amount);

            decimal savingsRate = 0;
            decimal budgetUtilization = 0;

            if (totalIncome > 0)
            {
                savingsRate = ((totalIncome - totalExpense) / totalIncome) * 100;
                budgetUtilization = (totalExpense / totalIncome) * 100;
            }

            ViewBag.SavingsRate = Math.Round(savingsRate, 0);
            ViewBag.BudgetUtilization = Math.Round(budgetUtilization, 0);

            if (savingsRate >= 50)
            {
                ViewBag.FinancialHealth = "Excellent";
                ViewBag.HealthColor = "text-success";
            }
            else if (savingsRate >= 30)
            {
                ViewBag.FinancialHealth = "Good";
                ViewBag.HealthColor = "text-primary";
            }
            else if (savingsRate >= 15)
            {
                ViewBag.FinancialHealth = "Average";
                ViewBag.HealthColor = "text-warning";
            }
            else
            {
                ViewBag.FinancialHealth = "Poor";
                ViewBag.HealthColor = "text-danger";
            }

            //---------------------------------

            ViewBag.Amount = Read.Expenses.Sum(x => x.Amount);
            ViewBag.Trasactions = Read.Expenses.Count();
            ViewBag.TotalIncome = Read.IncomeAxisBanks.Sum(x => x.Amount);
            ViewBag.TotalSavings = Read.SavingsJkbanks.Sum(x => x.Amount);
            ViewBag.CategoryExpenses = Read.Expenses
    .GroupBy(x => x.Category)
    .Select(g => new
    {
        Category = g.Key,
        TotalExpense = g.Sum(x => x.Amount)
    })
    .OrderByDescending(x => x.TotalExpense)
    .ToList();
            ViewBag.TotalRentExpense = Read.Expenses
    .Where(x => x.Category == "Rent")
    .Sum(x => x.Amount);

            return View();
        }
        public IActionResult AddIncome()
        {
            ViewBag.income = Read.IncomeAxisBanks.Sum(x => x.Amount);
            ViewBag.Incomes = Read.IncomeAxisBanks.OrderByDescending(x => x.TransactionDate).ToList();
            ViewBag.MonthlySummary = Read.IncomeAxisBanks
        .GroupBy(x => new
        {
            x.TransactionDate.Year,
            x.TransactionDate.Month
        })
        .Select(g => new
        {
            Month = g.Key.Month,
            Year = g.Key.Year,
            TotalIncome = g.Sum(x => x.Amount)
        })
        .OrderByDescending(x => x.Year)
        .ThenByDescending(x => x.Month)
        .ToList();


            return View();
        }
        [SessionAuthorization]

        [HttpPost]
        public IActionResult AddIncome(IncomeAxisBank axis)
        {
           

            Read.IncomeAxisBanks.Add(axis);

                Read.SaveChanges();


                return RedirectToAction("AddIncome");
           

           

          
        }
        public IActionResult AddSavings()
        {
            var savings = Read.SavingsJkbanks.ToList();
            return View(savings);

            return View();
        }
        [HttpPost]
        public IActionResult AddSavings(SavingsJkbank jkbank)
        {
            if (ModelState.IsValid)
            {
                var savings = Read.SavingsJkbanks.Add(jkbank);
                Read.SaveChanges();
                return RedirectToAction("AddSavings");
            }
            return View();

           

        }

        public IActionResult Privacy()
        {

            return View();
        }//------------------------------------------- For Khata Book---------------------------------------------

     
        public IActionResult BarrowPaidMoney()
        {
            var bpmoney = Read.BorrowPaidMoneys.ToList();
            return View(bpmoney);
        }
       
        public IActionResult BarrowPaidMoneyEdit(int id)
        {
            var edit = Read.BorrowPaidMoneys.Find(id);
            return View(edit);
        }
        [HttpPost]
        public IActionResult BarrowPaidMoneyEdit(BorrowPaidMoney edit)
        {
            Read.BorrowPaidMoneys.Update(edit);
            Read.SaveChanges();
            return RedirectToAction("BarrowPaidMoney");
            
        }
        public IActionResult BarrowPaidMoneyDetails(int id)
        {
            var edit = Read.BorrowPaidMoneys.Find(id);
            return View(edit);
        }
        public IActionResult BarrowPaidMoneyDelete(int id)
        {
            var edit = Read.BorrowPaidMoneys.Find(id);
            return View(edit);
        }
        [HttpPost]
        public IActionResult BarrowPaidMoneyDelete(BorrowPaidMoney delete)
        {
            Read.BorrowPaidMoneys.Remove(delete);
            Read.SaveChanges();
            return RedirectToAction("BarrowPaidMoney");
        }
        public IActionResult BarrowPaidMoneyCreate()
        {
            return View();
        }
        [HttpPost]
        public IActionResult BarrowPaidMoneyCreate(BorrowPaidMoney addnew)
        {
            Read.BorrowPaidMoneys.Add(addnew);
            Read.SaveChanges();

            return RedirectToAction("BarrowPaidMoney");
        }
        //-----------------------------------------------------------Khata Book End-----------------------------
        public IActionResult CreateBMTrasaction()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult CreateBMTrasaction(BorrowPaidMoney addTrasaction)
        {
            Read.BorrowPaidMoneys.Add(addTrasaction);
            Read.SaveChanges();
            return RedirectToAction("BarrowPaidMoney");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
