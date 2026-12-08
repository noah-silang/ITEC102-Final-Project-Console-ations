using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

class Donation
{
    public int DonationID { get; set; }
    public string DonorName { get; set; } = "";
    public string DonationType { get; set; } = "";
    public decimal? DonationAmount { get; set; }
    public string ItemName { get; set; } = "";
    public string ItemUnit { get; set; } = "";
    public decimal? ItemQuantity { get; set; }
    public DateTime DateRecorded { get; set; }
    public DateTime? DateLastUpdated { get; set; }
    public DateTime? DateDeleted { get; set; }
    public string DeletionReason { get; set; } = "";
}

class GoodsGoal
{
    public string ItemName { get; set; } = "";
    public string ItemUnit { get; set; } = "";
    public decimal TargetQuantity { get; set; }
}

class Program
{
    static List<Donation> donationRecords = new List<Donation>();
    static List<Donation> deletedDonationRecords = new List<Donation>();
    static int nextDonationID = 1;
    static Dictionary<string, decimal> itemTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
    static decimal totalMoney = 0;
    static decimal donationTarget = 0;
    static bool monetaryGoalHasBeenSet = false;
    static List<GoodsGoal> goodsGoals = new List<GoodsGoal>();

    static void SuccessMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void WarningMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void ErrorMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void InfoMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void DisplayUserManual()
    {
        Console.Clear();

        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                  USER MANUAL                     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        Console.WriteLine("\n═════ GETTING STARTED ═════");
        Console.WriteLine("Welcome to CONSOLE-ATIONS!");
        Console.WriteLine("A system for recording, managing, and monitoring monetary and goods donations.");
        Console.WriteLine("Press [?], [M], or [H] from the main menu to access this manual.");

        Console.WriteLine("\n═════ MAIN MENU OPTIONS ═════");
        Console.WriteLine("[1] Record a Donation - Record a monetary or goods donation.");
        Console.WriteLine("[2] View Donation History - Browse active and deleted donation records.");
        Console.WriteLine("[3] Update a Donation - Update an existing donation record.");
        Console.WriteLine("[4] Delete a Donation - Move a donation record to deleted history.");
        Console.WriteLine("[5] Search for a Donation - Search by donor name or Donation ID.");
        Console.WriteLine("[6] View Donation Summary - View contribution totals and donation goal progress.");
        Console.WriteLine("[7] Manage Donation Goal - Set or update monetary and goods donation goals.");

        Console.WriteLine("\n═════ IMPORTANT REMINDERS ═════");
        Console.WriteLine("- Each donation receives a unique Donation ID that remains unchanged when updated or deleted.");
        Console.WriteLine("- Deleted donations remain accessible in donation history but are excluded from active totals.");
        Console.WriteLine("- Follow the on-screen instructions and review entered information before confirming changes.");
        Console.WriteLine("- All data are temporarily stored and will be lost when the application closes.");

        SuccessMessage("\nThank you for using CONSOLE-ATIONS!");
    }

    static void CalculateTotals()
    {
        totalMoney = 0;
        itemTotals.Clear();

        foreach (Donation record in donationRecords)
        {
            if (record.DonationType == "Monetary")
                totalMoney += record.DonationAmount ?? 0;
            else
            {
                string itemKey = record.ItemName + " (" + record.ItemUnit + ")";

                if (itemTotals.ContainsKey(itemKey))
                    itemTotals[itemKey] += record.ItemQuantity ?? 0;
                else
                    itemTotals.Add(itemKey, record.ItemQuantity ?? 0);
            }
        }
    }

    static void DisplayDonationDetails(Donation record)
    {
        Console.WriteLine($"\nDONATION RECORD #{record.DonationID:D3}");
        Console.WriteLine("────────────────────────────────────────");

        Console.WriteLine("Donor: " + record.DonorName);
        Console.WriteLine("Type: " + record.DonationType);

        if (record.DonationType == "Monetary")
            Console.WriteLine("Amount: PHP " + (record.DonationAmount?.ToString("N2") ?? "0.00"));
        else
        {
            Console.WriteLine("Item: " + record.ItemName);
            Console.WriteLine("Quantity: " + (record.ItemQuantity?.ToString("0.##") ?? "0") + " " + record.ItemUnit);
        }

        Console.WriteLine("Date Recorded: " + record.DateRecorded.ToString("MMMM dd, yyyy hh:mm tt"));

        if (record.DateLastUpdated.HasValue)
            Console.WriteLine("Date Last Updated: " + record.DateLastUpdated.Value.ToString("MMMM dd, yyyy hh:mm tt"));
        else
            Console.WriteLine("Date Last Updated: Never");
    }

    static void DisplayDonationPreview(Donation record)
    {
        Console.Write($"[ID: {record.DonationID:D3}] {record.DonorName} - ");

        if (record.DonationType == "Monetary")
            Console.WriteLine($"Monetary - PHP {record.DonationAmount:N2}");
        else
            Console.WriteLine($"Goods - {record.ItemName} ({record.ItemQuantity:0.##} {record.ItemUnit})");
    }

    static string? SelectItemUnit(string? currentUnit = null)
    {
        Console.WriteLine("\nUnit Categories:");
        Console.WriteLine("1. Discrete Counts");
        Console.WriteLine("2. Weight (kg)");
        Console.WriteLine("3. Volume (L)");

        while (true)
        {
            Console.Write("\nSelect a category: ");
            char categoryChoice = Console.ReadKey(true).KeyChar;

            if (categoryChoice == '\r')
            {
                Console.WriteLine();
                return currentUnit;
            }

            Console.WriteLine(categoryChoice);

            switch (categoryChoice)
            {
                case '1':
                    Console.WriteLine("\nDiscrete Count Units:");
                    Console.WriteLine("1. Pieces (pcs)");
                    Console.WriteLine("2. Bottles");
                    Console.WriteLine("3. Cans");
                    Console.WriteLine("4. Boxes");
                    Console.WriteLine("5. Packs");
                    Console.WriteLine("6. Dozens");
                    Console.WriteLine("7. Sacks");

                    while (true)
                    {
                        Console.Write("\nSelect a unit: ");
                        char unitChoice = Console.ReadKey(true).KeyChar;

                        if (unitChoice == '\r')
                        {
                            Console.WriteLine();
                            return currentUnit;
                        }

                        Console.WriteLine(unitChoice);

                        switch (unitChoice)
                        {
                            case '1': return "pcs";
                            case '2': return "bottles";
                            case '3': return "cans";
                            case '4': return "boxes";
                            case '5': return "packs";
                            case '6': return "dozens";
                            case '7': return "sacks";
                            default:
                                ErrorMessage("Invalid unit selection!");
                                break;
                        }
                    }
                case '2':
                    return "kg";
                case '3':
                    return "L";
                default:
                    ErrorMessage("Invalid category selection!");
                    break;
            }
        }
    }

    static void RecordDonation()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                RECORD A DONATION                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════════╣");
        Console.WriteLine("║ Press Enter to cancel the current operation.     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        string donorName = "";

        while (true)
        {
            Console.Write("\nEnter donor name: ");
            donorName = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(donorName))
            {
                Console.WriteLine("Recording donation cancelled.");
                return;
            }
            else if (!donorName.Any(char.IsLetter))
                ErrorMessage("Donor name must include letters!");
            else if (donorName.Length > 100)
                ErrorMessage("Donor name must not exceed 100 characters!");
            else break;
        }

        Console.WriteLine("\n═════ DONATION TYPES ═════");
        Console.WriteLine("[1] Monetary Donation");
        Console.WriteLine("[2] Donated Goods");
        char donationType;

        while (true)
        {
            Console.Write("\nSelect a donation type (1 or 2): ");
            donationType = Console.ReadKey(true).KeyChar;
            Console.WriteLine(donationType);

            if (donationType == '\r')
            {
                Console.WriteLine("Recording donation cancelled.");
                return;
            }
            else if (donationType != '1' && donationType != '2')
                ErrorMessage("Invalid donation type!");
            else break;
        }

        Donation donationRecord = new Donation();

        donationRecord.DonorName = donorName;

        if (donationType == '1')
        {
            decimal donationAmount;

            while (true)
            {
                Console.Write("\nEnter donation amount (PHP): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Recording donation cancelled.");
                    return;
                }
                else if (!decimal.TryParse(input, out donationAmount))
                    ErrorMessage("Invalid donation amount!");
                else if (donationAmount <= 0)
                    ErrorMessage("Donation amount must be greater than 0!");
                else if (donationAmount > 1000000000m)
                    ErrorMessage("Donation amount must not exceed 1 billion!");
                else if (input.Contains('.') && input.Substring(input.IndexOf('.') + 1).Length > 2)
                    ErrorMessage("Maximum of 2 decimal places allowed!");
                else break;
            }

            donationRecord.DonationType = "Monetary";
            donationRecord.DonationAmount = donationAmount;
        }
        else
        {
            string itemName;

            while (true)
            {
                Console.Write("\nEnter item name: ");
                itemName = Console.ReadLine()?.Trim() ?? "";
                
                if (string.IsNullOrWhiteSpace(itemName))
                {
                    Console.WriteLine("Recording donation cancelled.");
                    return;
                }
                else if (!itemName.Any(char.IsLetter))
                    ErrorMessage("Item name must include letters!");
                else if (itemName.Length > 50)
                    ErrorMessage("Item name must not exceed 50 characters!");
                else
                {
                    TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
                    itemName = textInfo.ToTitleCase(itemName.ToLower());
                    break;
                }
            }

            string? itemUnit = SelectItemUnit();

            if (itemUnit == null)
            {
                Console.WriteLine("Recording donation cancelled.");
                return;
            }

            decimal itemQuantity;

            while (true)
            {
                Console.Write($"\nEnter item quantity ({itemUnit}): ");
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Recording donation cancelled.");
                    return;
                }
                else if (!decimal.TryParse(input, out itemQuantity))
                    ErrorMessage("Invalid item quantity!");
                else if (itemQuantity <= 0)
                    ErrorMessage("Item quantity must be greater than 0!");
                else if (itemQuantity > 1000000)
                    ErrorMessage("Item quantity must not exceed 1 million!");
                else if (itemUnit != "kg" && itemUnit != "L" && itemQuantity % 1 != 0)
                    ErrorMessage("Discrete item quantities must be whole numbers!");
                else break;
            }

            donationRecord.DonationType = "Goods";
            donationRecord.ItemName = itemName;
            donationRecord.ItemUnit = itemUnit;
            donationRecord.ItemQuantity = itemQuantity;
        }

        donationRecord.DateRecorded = DateTime.Now;
        donationRecord.DonationID = nextDonationID++;

        donationRecords.Add(donationRecord);

        CalculateTotals();

        SuccessMessage("\nDonation recorded successfully!");
    }    

    static void ViewDonationHistory()
    {
        char menuOption;

        do
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║              VIEW DONATION HISTORY               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║ [1] View Active Donations                        ║");
            Console.WriteLine("║ [2] View Deleted Donations                       ║");
            Console.WriteLine("║                                                  ║");
            Console.WriteLine("║ [0] Return to Main Menu                          ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");

            Console.Write("\nSelect an option (0-2): ");
            menuOption = Console.ReadKey(true).KeyChar;
            Console.WriteLine(menuOption);

            switch (menuOption)
            {
                case '1':
                {
                    if (donationRecords.Count == 0)
                        Console.WriteLine("\nNo donation records found!");
                    else
                    {
                        Console.WriteLine("\n═════ DONATION RECORDS ═════");

                        foreach (Donation record in donationRecords)
                            DisplayDonationDetails(record);
                    }

                    InfoMessage("\nPress any key to return to the submenu...");
                    Console.ReadKey(true);
                    break;
                }
                case '2':
                {
                    if (deletedDonationRecords.Count == 0)
                        Console.WriteLine("\nNo deleted donation records found!");
                    else
                    {
                        Console.WriteLine("\n═════ DELETED DONATIONS ═════");

                        foreach (Donation record in deletedDonationRecords)
                        {
                            DisplayDonationDetails(record);

                            Console.WriteLine("Date Deleted: " + (record.DateDeleted?.ToString("MMMM dd, yyyy hh:mm tt") ?? "Unknown"));
                            Console.WriteLine("Deletion Reason: " + record.DeletionReason);
                        }
                    }

                    InfoMessage("\nPress any key to return to the submenu...");
                    Console.ReadKey(true);
                    break;
                }
                case '0':
                    break;
                default:
                    ErrorMessage("Invalid menu option! Press any key to return to the submenu...");
                    Console.ReadKey(true);
                    break;
            }
        } while (menuOption != '0');
    }
    
    static void UpdateDonation()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                UPDATE A DONATION                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════════╣");
        Console.WriteLine("║ Press Enter to cancel the current operation.     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        Console.Write("\nEnter donor name to update: ");
        string searchName = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(searchName))
        {
            Console.WriteLine("Update cancelled.");
            return;
        }

        List<Donation> matchingRecords = new List<Donation>();

        foreach (Donation record in donationRecords)
        {
            if (string.Equals(record.DonorName, searchName, StringComparison.OrdinalIgnoreCase))
                matchingRecords.Add(record);
        }

        if (matchingRecords.Count == 0)
        {
            Console.WriteLine("\nNo donation records found for \"" + searchName + "\"!");
            return;
        }

        Console.WriteLine("\n═════ MATCHING DONATIONS ═════");

        foreach (Donation record in matchingRecords)
            DisplayDonationPreview(record);

        int selectedID = matchingRecords[0].DonationID;
        Donation? selectedDonation = null;

        if (matchingRecords.Count > 1)
        {
            while (true)
            {
                Console.Write("\nEnter Donation ID to update: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Update cancelled.");
                    return;
                }
                else if (!int.TryParse(input, out selectedID) || selectedID <= 0)
                {
                    ErrorMessage("Invalid Donation ID!");
                    continue;
                }

                selectedDonation = null;

                foreach (Donation record in matchingRecords)
                {
                    if (record.DonationID == selectedID)
                    {
                        selectedDonation = record;
                        break;
                    }
                }

                if (selectedDonation == null)
                    Console.WriteLine("Donation ID not found!");
                else
                    break;
            }
        }
        else
            selectedDonation = matchingRecords[0];

        Console.WriteLine("\n┌──────────────────────────────────────────────────┐");
        Console.WriteLine("│ Press Enter to keep the existing information.    │");
        Console.WriteLine("└──────────────────────────────────────────────────┘");

        string newName;

        while (true)
        {
            Console.Write("\nEnter new donor name: ");
            newName = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(newName))
            {
                newName = selectedDonation.DonorName;
                break;
            }
            else if (!newName.Any(char.IsLetter))
                ErrorMessage("Donor name must include letters!");
            else if (newName.Length > 100)
                ErrorMessage("Donor name must not exceed 100 characters!");
            else break;
        }

        decimal? newAmount = selectedDonation.DonationAmount;
        string newItemName = selectedDonation.ItemName;
        string newItemUnit = selectedDonation.ItemUnit;
        decimal? newQuantity = selectedDonation.ItemQuantity;

        if (selectedDonation.DonationType == "Monetary")
        {
            decimal donationAmount;

            while (true)
            {
                Console.Write("\nEnter new donation amount (PHP): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                    break;

                if (!decimal.TryParse(input, out donationAmount))
                    ErrorMessage("Invalid donation amount!");
                else if (donationAmount <= 0)
                    ErrorMessage("Donation amount must be greater than 0!");
                else if (donationAmount > 1000000000m)
                    ErrorMessage("Donation amount must not exceed 1 billion!");
                else if (input.Contains('.') && input.Substring(input.IndexOf('.') + 1).Length > 2)
                    ErrorMessage("Maximum of 2 decimal places allowed!");
                else
                {
                    newAmount = donationAmount;
                    break;
                }
            }
        }

        else
        {
            while (true)
            {
                Console.Write("\nEnter new item name: ");
                newItemName = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(newItemName))
                {
                    newItemName = selectedDonation.ItemName;
                    break;
                }
                else if (!newItemName.Any(char.IsLetter))
                    ErrorMessage("Item name must include letters!");
                else if (newItemName.Length > 50)
                    ErrorMessage("Item name must not exceed 50 characters!");
                else
                {
                    TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
                    newItemName = textInfo.ToTitleCase(newItemName.ToLower());
                    break;
                }
            }

            newItemUnit = SelectItemUnit(selectedDonation.ItemUnit) ?? selectedDonation.ItemUnit;

            decimal itemQuantity;

            while (true)
            {
                Console.Write($"\nEnter new item quantity ({newItemUnit}): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (newItemUnit != "kg" && newItemUnit != "L" && newQuantity.HasValue && newQuantity.Value % 1 != 0)
                    {
                        ErrorMessage("Please enter a whole-number quantity for this unit!");
                        continue;
                    }

                    break;
                }

                if (!decimal.TryParse(input, out itemQuantity))
                    ErrorMessage("Invalid item quantity!");
                else if (itemQuantity <= 0)
                    ErrorMessage("Item quantity must be greater than 0!");
                else if (itemQuantity > 1000000)
                    ErrorMessage("Item quantity must not exceed 1 million!");
                else if (newItemUnit != "kg" && newItemUnit != "L" && itemQuantity % 1 != 0)
                    ErrorMessage("Discrete item quantities must be whole numbers!");
                else
                {
                    newQuantity = itemQuantity;
                    break;
                }
            }
        }

        bool hasChanges =
            selectedDonation.DonorName != newName ||
            selectedDonation.DonationAmount != newAmount ||
            selectedDonation.ItemName != newItemName ||
            selectedDonation.ItemUnit != newItemUnit ||
            selectedDonation.ItemQuantity != newQuantity;
        
        if (!hasChanges)
        {
            Console.WriteLine("\nNo changes were made.");
            return;
        }

        selectedDonation.DonorName = newName;

        if (selectedDonation.DonationType == "Monetary")
            selectedDonation.DonationAmount = newAmount;
        else
        {
            selectedDonation.ItemName = newItemName;
            selectedDonation.ItemUnit = newItemUnit;
            selectedDonation.ItemQuantity = newQuantity;
        }

        selectedDonation.DateLastUpdated = DateTime.Now;

        CalculateTotals();

        SuccessMessage("\nDonation updated successfully!");
    }

    static void DeleteDonation()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                DELETE A DONATION                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════════╣");
        Console.WriteLine("║ Press Enter to cancel the current operation.     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        Console.Write("\nEnter donor name to delete: ");
        string searchName = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(searchName))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        List<Donation> matchingRecords = new List<Donation>();

        foreach (Donation record in donationRecords)
        {
            if (string.Equals(record.DonorName, searchName, StringComparison.OrdinalIgnoreCase))
                matchingRecords.Add(record);
        }

        if (matchingRecords.Count == 0)
        {
            Console.WriteLine("\nNo donation records found for \"" + searchName + "\"!");
            return;
        }

        Console.WriteLine("\n═════ MATCHING DONATIONS ═════");

        foreach (Donation record in matchingRecords)
            DisplayDonationPreview(record);

        int selectedID = matchingRecords[0].DonationID;
        Donation? selectedDonation = null;

        if (matchingRecords.Count > 1)
        {
            while (true)
            {
                Console.Write("\nEnter Donation ID to delete: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Deletion cancelled.");
                    return;
                }
                else if (!int.TryParse(input, out selectedID) || selectedID <= 0)
                {
                    ErrorMessage("Invalid Donation ID!");
                    continue;
                }

                selectedDonation = null;

                foreach (Donation record in matchingRecords)
                {
                    if (record.DonationID == selectedID)
                    {
                        selectedDonation = record;
                        break;
                    }
                }

                if (selectedDonation == null)
                    Console.WriteLine("Donation ID not found!");
                else
                    break;
            }
        }
        else
            selectedDonation = matchingRecords[0];

        Console.WriteLine("\n═════ DONATION DETAILS ═════");
        DisplayDonationDetails(selectedDonation);

        Console.WriteLine("\n┌──────────────────────────────────────────────────┐");
        Console.WriteLine("│ Review the donation details before confirming.   │");
        Console.WriteLine("└──────────────────────────────────────────────────┘");

        Console.Write("\nWhy is this donation being deleted? ");
        string deletionReason = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(deletionReason))
        {
            ErrorMessage("\nDeletion reason cannot be empty! Deletion cancelled.");
            return;
        }
        else if (deletionReason.Length < 5)
        {
            ErrorMessage("\nDeletion reason must contain at least 5 characters! Deletion cancelled.");
            return;
        }
        else if (!deletionReason.Any(char.IsLetter))
        {
            ErrorMessage("\nDeletion reason must include letters! Deletion cancelled.");
            return;
        }

        Console.Write("\nRe-enter donor name: ");
        string confirmationName = Console.ReadLine()?.Trim() ?? "";

        if (!string.Equals(confirmationName, selectedDonation.DonorName, StringComparison.OrdinalIgnoreCase))
        {
            ErrorMessage("\nDonor name does not match! Deletion cancelled.");
            return;
        }

        Console.Write($"Type EXACTLY \"CONFIRM\" to delete Donation #{selectedDonation.DonationID:D3}: ");
        string confirmationWord = Console.ReadLine()?.Trim() ?? "";

        if (confirmationWord != "CONFIRM")
        {
            ErrorMessage("\nConfirmation failed! Deletion cancelled.");
            return;
        }

        selectedDonation.DateDeleted = DateTime.Now;
        selectedDonation.DeletionReason = deletionReason;

        donationRecords.Remove(selectedDonation);
        deletedDonationRecords.Add(selectedDonation);

        CalculateTotals();

        SuccessMessage("\nDonation record successfully marked as deleted!");
        Console.WriteLine("Donation totals have been updated.");
    }

    static void SearchDonation()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║              SEARCH FOR A DONATION               ║");
        Console.WriteLine("╠══════════════════════════════════════════════════╣");
        Console.WriteLine("║ Press Enter to cancel the current operation.     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        Console.WriteLine("\n═════ SEARCH TYPES ═════");
        Console.WriteLine("[1] Search by Donor Name");
        Console.WriteLine("[2] Search by Donation ID");

        char searchType;

        while (true)
        {
            Console.Write("\nSelect a search type (1 or 2): ");
            searchType = Console.ReadKey(true).KeyChar;
            Console.WriteLine(searchType);

            if (searchType == '\r')
            {
                Console.WriteLine("Search cancelled.");
                return;
            }
            else if (searchType != '1' && searchType != '2')
                ErrorMessage("Invalid search type!");
            else
                break;
        }

        if (searchType == '1')
        {
            Console.Write("\nEnter donor name to search: ");
            string searchName = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(searchName))
                Console.WriteLine("Search cancelled.");
            else
            {
                bool matchFound = false;

                foreach (Donation record in donationRecords)
                {
                    if (string.Equals(record.DonorName, searchName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!matchFound)
                            Console.WriteLine("\n═════ MATCHING DONATIONS ═════");

                        DisplayDonationDetails(record);
                        matchFound = true;
                    }
                }

                if (!matchFound)
                    Console.WriteLine("\nNo donation records found for \"" + searchName + "\"!");
            }
        }
        else
        {
            string input;
            int searchID;

            while (true)
            {
                Console.Write("\nEnter Donation ID to search: ");
                input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Search cancelled.");
                    return;
                }
                else if (!int.TryParse(input, out searchID) || searchID <= 0)
                    ErrorMessage("Invalid Donation ID!");
                else
                    break;
            }

            bool matchFound = false;

            foreach (Donation record in donationRecords)
            {
                if (record.DonationID == searchID)
                {
                    Console.WriteLine("\n═════ MATCHING DONATION ═════");
                    DisplayDonationDetails(record);
                    matchFound = true;
                    break;
                }
            }

            if (!matchFound)
                Console.WriteLine("\nNo donation record found with ID #" + searchID.ToString("D3") + "!");
        }
    }

    static void ViewSummary()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                 DONATION SUMMARY                 ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        int recordCount = donationRecords.Count;

        Console.WriteLine("Total Active Donation Records: " + recordCount);

        CalculateTotals();

        Console.WriteLine("\nTotal Monetary Donations: PHP " + totalMoney.ToString("N2"));

        Console.WriteLine("\nTotal Donated Goods:");
        if (itemTotals.Count == 0)
            Console.WriteLine("No donated goods recorded!");
        else
        {
            foreach (var item in itemTotals)
                Console.WriteLine($"- {item.Key}: {item.Value:0.##}");
        }

        Console.WriteLine("\n═════ MONETARY DONATION GOAL ═════");

        if (monetaryGoalHasBeenSet)
        {
            decimal remainingAmount = Math.Max(0, donationTarget - totalMoney);
            decimal progressPercentage = totalMoney / donationTarget * 100;

            Console.WriteLine("\nCollected: PHP " + totalMoney.ToString("N2"));
            Console.WriteLine("Target: PHP " + donationTarget.ToString("N2"));
            Console.WriteLine("Remaining: PHP " + remainingAmount.ToString("N2"));
            Console.WriteLine("Progress: " + progressPercentage.ToString("F2") + "%");

            if (totalMoney >= donationTarget)
                SuccessMessage("\nGoal reached!");
            else
                WarningMessage("\nGoal in progress!");
        }
        else
            Console.WriteLine("No monetary target has been set!");

        Console.WriteLine("\n═════ GOODS DONATION GOALS ═════");

        if (goodsGoals.Count == 0)
        {
            Console.WriteLine("No goods donation goals have been set!");
        }
        else
        {
            foreach (GoodsGoal goal in goodsGoals)
            {
                decimal collectedQuantity = 0;

                string itemKey = goal.ItemName + " (" + goal.ItemUnit + ")";

                foreach (var item in itemTotals)
                {
                    if (item.Key.Equals(itemKey, StringComparison.OrdinalIgnoreCase))
                    {
                        collectedQuantity = item.Value;
                        break;
                    }
                }

                decimal remainingQuantity = Math.Max(0, goal.TargetQuantity - collectedQuantity);

                decimal progressPercentage = collectedQuantity / goal.TargetQuantity * 100;

                Console.WriteLine("\n" + goal.ItemName + " (" + goal.ItemUnit + ")");
                Console.WriteLine("Collected: " + collectedQuantity.ToString("0.##") + " " + goal.ItemUnit);
                Console.WriteLine("Target: " + goal.TargetQuantity.ToString("0.##") + " " + goal.ItemUnit);
                Console.WriteLine("Remaining: " + remainingQuantity.ToString("0.##") + " " + goal.ItemUnit);
                Console.WriteLine("Progress: " + progressPercentage.ToString("F2") + "%");

                if (collectedQuantity >= goal.TargetQuantity)
                    SuccessMessage("\nGoal reached!");
                else
                    WarningMessage("\nGoal in progress!");
            }
        }
    }

    static void SetDonationGoal()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║                SET DONATION GOAL                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════════╣");
        Console.WriteLine("║ Press Enter to cancel the current operation.     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");

        Console.WriteLine("\n═════ DONATION GOAL TYPES ═════");
        Console.WriteLine("[1] Monetary Donation Goal");
        Console.WriteLine("[2] Goods Donation Goal");

        char goalType;

        while (true)
        {
            Console.Write("\nSelect a goal type (1 or 2): ");
            goalType = Console.ReadKey(true).KeyChar;
            Console.WriteLine(goalType);

            if (goalType == '\r')
            {
                Console.WriteLine("Setting donation goal cancelled.");
                return;
            }
            else if (goalType != '1' && goalType != '2')
                ErrorMessage("Invalid goal type!");
            else
                break;
        }

        decimal newTarget = 0;

        if (goalType == '1')
        {
            while (true)
            {
                Console.Write("\nEnter monetary donation goal (PHP): ");
                string input = Console.ReadLine()?.Trim() ?? "";
                
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Setting monetary donation goal cancelled.");
                    return;
                }

                if (!decimal.TryParse(input, out newTarget))
                    ErrorMessage("Invalid monetary donation goal!");
                else if (newTarget <= 0)
                    ErrorMessage("Monetary donation goal must be greater than 0!");
                else if (newTarget > 1000000000m)
                    ErrorMessage("Monetary donation goal must not exceed 1 billion!");
                else if (input.Contains('.') && input.Substring(input.IndexOf('.') + 1).Length > 2)
                    ErrorMessage("Maximum of 2 decimal places allowed!");
                else break;
            }
            
            CalculateTotals();

            decimal remainingAmount = Math.Max(0, newTarget - totalMoney);
            decimal progressPercentage = totalMoney / newTarget * 100;

            Console.WriteLine("\n═════ MONETARY DONATION GOAL PREVIEW ═════");
            if (monetaryGoalHasBeenSet) Console.WriteLine("Current Target: PHP " + donationTarget.ToString("N2"));
            Console.WriteLine("New Target: PHP " + newTarget.ToString("N2"));

            Console.WriteLine("\nTotal Collected: PHP " + totalMoney.ToString("N2"));
            Console.WriteLine("Remaining Amount: PHP " + remainingAmount.ToString("N2"));
            Console.WriteLine("Progress: " + progressPercentage.ToString("F2") + "%");

            Console.WriteLine("\n┌──────────────────────────────────────────────────┐");
            Console.WriteLine("│ Review the donation goal details before          │");
            Console.WriteLine("│ confirming your target.                          │");
            Console.WriteLine("└──────────────────────────────────────────────────┘");

            char confirmation;
            
            while (true)
            {
                Console.Write("\nConfirm new monetary donation goal? (Y/N): ");
                confirmation = char.ToUpper(Console.ReadKey(true).KeyChar);
                Console.WriteLine(confirmation);

                if (confirmation == 'Y' || confirmation == 'N')
                    break;
                
                ErrorMessage("Please enter Y or N!");
            }            

            if (confirmation == 'N')
            {
                Console.WriteLine("Setting monetary donation goal cancelled.");
                return;
            }

            donationTarget = newTarget;
            monetaryGoalHasBeenSet = true;            
            
            SuccessMessage("\nMonetary donation goal set!");
        }
        else
        {
            string itemName = "";
            string itemUnit = "";
            decimal targetQuantity = 0;

            while (true)
            {
                Console.Write("\nEnter item name: ");
                itemName = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(itemName))
                {
                    Console.WriteLine("Setting goods donation goal cancelled.");
                    return;
                }

                if (!itemName.Any(char.IsLetter))
                    ErrorMessage("Item name must include letters!");
                else if (itemName.Length > 50)
                    ErrorMessage("Item name must not exceed 50 characters!");
                else
                {
                    TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
                    itemName = textInfo.ToTitleCase(itemName.ToLower());
                    break;
                }
            }

            string? selectedUnit = SelectItemUnit();

            if (selectedUnit == null)
            {
                Console.WriteLine("Setting goods donation goal cancelled.");
                return;
            }

            itemUnit = selectedUnit;

            while (true)
            {
                Console.Write($"\nEnter target quantity ({itemUnit}): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Setting goods donation goal cancelled.");
                    return;
                }

                if (!decimal.TryParse(input, out targetQuantity))
                    ErrorMessage("Invalid target quantity!");
                else if (targetQuantity <= 0)
                    ErrorMessage("Target quantity must be greater than 0!");
                else if (targetQuantity > 1000000)
                    ErrorMessage("Target quantity must not exceed 1 million!");
                else if (itemUnit != "kg" && itemUnit != "L" && targetQuantity % 1 != 0)
                    ErrorMessage("Discrete item quantities must be whole numbers!");
                else
                    break;
            }

            GoodsGoal? existingGoal = null;

            foreach (GoodsGoal goal in goodsGoals)
            {
                if (goal.ItemName.Equals(itemName, StringComparison.OrdinalIgnoreCase) && goal.ItemUnit == itemUnit)
                {
                    existingGoal = goal;
                    break;
                }
            }

            CalculateTotals();

            string itemKey = itemName + " (" + itemUnit + ")";
            decimal collectedQuantity = 0;

            itemTotals.TryGetValue(itemKey, out collectedQuantity);

            decimal remainingQuantity = Math.Max(0, targetQuantity - collectedQuantity);
            decimal progressPercentage = collectedQuantity / targetQuantity * 100;

            Console.WriteLine("\n═════ GOODS DONATION GOAL PREVIEW ═════");
            Console.WriteLine("Item: " + itemName);
            Console.WriteLine("Unit: " + itemUnit);            
            if (existingGoal != null) Console.WriteLine("Current Target: " + existingGoal.TargetQuantity.ToString("0.##") + " " + itemUnit);
            Console.WriteLine("New Target: " + targetQuantity.ToString("0.##") + " " + itemUnit);

            Console.WriteLine("\nTotal Collected: " + collectedQuantity.ToString("0.##") + " " + itemUnit);
            Console.WriteLine("Remaining Quantity: " + remainingQuantity.ToString("0.##") + " " + itemUnit);
            Console.WriteLine("Progress: " + progressPercentage.ToString("F2") + "%");

            Console.WriteLine("\n┌──────────────────────────────────────────────────┐");
            Console.WriteLine("│ Review the donation goal details before          │");
            Console.WriteLine("│ confirming your target.                          │");
            Console.WriteLine("└──────────────────────────────────────────────────┘");
            
            char confirmation;

            while (true)
            {
                Console.Write("\nConfirm new goods donation goal? (Y/N): ");
                confirmation = char.ToUpper(Console.ReadKey(true).KeyChar);
                Console.WriteLine(confirmation);

                if (confirmation == 'Y' || confirmation == 'N')
                    break;

                ErrorMessage("Please enter Y or N!");
            }

            if (confirmation == 'N')
            {
                Console.WriteLine("Setting goods donation goal cancelled.");
                return;
            }

            if (existingGoal != null)
            {
                existingGoal.TargetQuantity = targetQuantity;
                SuccessMessage("\nExisting goods donation goal updated!");
            }
            else
            {
                GoodsGoal newGoal = new GoodsGoal();

                newGoal.ItemName = itemName;
                newGoal.ItemUnit = itemUnit;
                newGoal.TargetQuantity = targetQuantity;

                goodsGoals.Add(newGoal);

                SuccessMessage("\nNew goods donation goal added!");
            }
        }
    }

    static void Main()
    {
        char menuOption;

        do
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║                  CONSOLE-ATIONS                  ║");
            Console.WriteLine("║           A Donation Management System           ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║ [1] Record a Donation                            ║");
            Console.WriteLine("║ [2] View Donation History                        ║");
            Console.WriteLine("║ [3] Update a Donation                            ║");
            Console.WriteLine("║ [4] Delete a Donation                            ║");
            Console.WriteLine("║ [5] Search for a Donation                        ║");
            Console.WriteLine("║ [6] View Donation Summary                        ║");
            Console.WriteLine("║ [7] Manage Donation Goal                         ║");
            Console.WriteLine("║                                                  ║");
            Console.WriteLine("║ [0] Exit                                         ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");

            Console.Write("\nSelect an option (0-7) or [?] for User Manual: ");
            menuOption = char.ToUpper(Console.ReadKey(true).KeyChar);
            Console.WriteLine(menuOption);

            if (menuOption == '?' || menuOption == 'M' || menuOption == 'H')
            {
                DisplayUserManual();
                InfoMessage("\nPress any key to return to the main menu...");
                Console.ReadKey(true);
                continue;
            }

            switch (menuOption)
            {
                case '1':
                    RecordDonation();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '2':
                    ViewDonationHistory();
                    break;
                case '3':
                    UpdateDonation();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '4':
                    DeleteDonation();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '5':
                    SearchDonation();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '6':
                    ViewSummary();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '7':
                    SetDonationGoal();
                    InfoMessage("\nPress any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
                case '0':
                    char exitConfirmation;

                    while (true)
                    {
                        Console.Write("\nAre you sure you want to exit? (Y/N): ");
                        exitConfirmation = char.ToUpper(Console.ReadKey(true).KeyChar);
                        Console.WriteLine(exitConfirmation);

                        if (exitConfirmation == 'Y' || exitConfirmation == 'N')
                            break;
                        
                        ErrorMessage("Invalid confirmation! Please enter Y or N.");
                    }

                    if (exitConfirmation == 'Y')
                        SuccessMessage("\nThank you for supporting CONSOLE-ATIONS!");
                    else
                        menuOption = ' ';
                    
                    break;
                default:
                    ErrorMessage("Invalid menu option! Press any key to return to the main menu...");
                    Console.ReadKey(true);
                    break;
            }
        } while (menuOption != '0');
    }
}