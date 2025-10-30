using System;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Forms;
using CampusQ.MVP.Views;

namespace CampusQ.MVP.Presenters
{
 public class MainPresenter
 {
 private readonly IMainView _view;
 public MainPresenter(IMainView view)
 {
 _view = view;
 }

 public void Submit(string nameText, string yearText, string purposeText, bool isCash, bool isReg)
 {
 var namePattern = new Regex(@"^[A-Za-z][A-Za-z'\- ]{0,98}$", RegexOptions.Compiled);
 var yearPattern = new Regex(@"^[1-4]$", RegexOptions.Compiled);
 var purposePattern = new Regex(@"^[A-Za-z &\-]{2,60}$", RegexOptions.Compiled);

 if (!namePattern.IsMatch(nameText))
 {
 _view.ShowMessage("Invalid name. Use letters, spaces, apostrophes and hyphens only (no numbers).", "Validation Error", MessageBoxIcon.Warning);
 return;
 }

 if (!yearPattern.IsMatch(yearText) || !int.TryParse(yearText, out var year))
 {
 _view.ShowMessage("Invalid year level. Enter a single digit between1 and4.", "Validation Error", MessageBoxIcon.Warning);
 return;
 }

 if (!purposePattern.IsMatch(purposeText))
 {
 _view.ShowMessage("Please select a valid purpose from the list.", "Validation Error", MessageBoxIcon.Warning);
 return;
 }

 var service = isCash ? "Cashier" : isReg ? "Registrar" : "Other";
 _view.AddToQueue(nameText, year, purposeText, service);
 _view.ShowMessage("ThankYou for Using CampusQ", "", MessageBoxIcon.Information);
 }
 }
}