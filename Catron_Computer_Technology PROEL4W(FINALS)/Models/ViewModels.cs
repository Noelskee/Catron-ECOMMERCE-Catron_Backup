using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Catron_Computer_Technology_PROEL4W_FINALS_.Models.ViewModels
{
    // ══════════════════════════════════════════════════════════════
    //  CUSTOMER AUTH
    // ══════════════════════════════════════════════════════════════
    public class CustomerLoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email.")]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    public class CustomerRegisterViewModel
    {
        [Required, StringLength(100)] public string FirstName { get; set; } = "";
        [Required, StringLength(100)] public string LastName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Phone] public string? PhoneNumber { get; set; }
        [Required, DataType(DataType.Password), MinLength(6, ErrorMessage = "Minimum 6 characters.")]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN AUTH
    // ══════════════════════════════════════════════════════════════
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")] public string Username { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    }

    public class AdminRegisterViewModel
    {
        [Required, StringLength(100)] public string Username { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password), MinLength(6)] public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare("Password")] public string ConfirmPassword { get; set; } = "";
    }

    public class ForgotPasswordViewModel
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
    }

    public class ResetPasswordViewModel
    {
        [Required] public string Token { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password), MinLength(6)] public string NewPassword { get; set; } = "";
        [Required, DataType(DataType.Password), Compare("NewPassword")] public string ConfirmPassword { get; set; } = "";
    }

    // ══════════════════════════════════════════════════════════════
    //  CUSTOMER – HOME / PRODUCTS / CART / CHECKOUT / PAYMENT
    // ══════════════════════════════════════════════════════════════
    public class HomeViewModel
    {
        public IEnumerable<Product> FeaturedProducts { get; set; } = new List<Product>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }

    public class ProductListViewModel
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public int? SelectedCategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; }
    }

    public class ProductDetailViewModel
    {
        public Product Product { get; set; } = null!;
        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
        public IEnumerable<Product> RelatedProducts { get; set; } = new List<Product>();
        public bool IsInWishlist { get; set; }
        public double AverageRating { get; set; }
    }

    public class CartViewModel
    {
        public IEnumerable<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
    }

    public class CheckoutViewModel
    {
        public IEnumerable<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalAmount { get; set; }
        public List<CustomerAddress> SavedAddresses { get; set; } = new();
        public int? SelectedAddressId { get; set; }
        [Required(ErrorMessage = "Full name is required.")] public string ShippingFullName { get; set; } = "";
        [Required(ErrorMessage = "Address is required.")] public string ShippingAddress { get; set; } = "";
        [Required(ErrorMessage = "Phone is required."), Phone] public string ShippingPhone { get; set; } = "";
    }

    public class PaymentViewModel
    {
        public Order Order { get; set; } = null!;
        public PaymentMethod SelectedMethod { get; set; }
        public string? GCashNumber { get; set; }
        public string? QrCodeBase64 { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  CUSTOMER – ACCOUNT
    // ══════════════════════════════════════════════════════════════
    public class AccountDashboardViewModel
    {
        public Customer Customer { get; set; } = null!;
        public IEnumerable<Order> RecentOrders { get; set; } = new List<Order>();
    }

    public class ManageAccountViewModel
    {
        public Customer Customer { get; set; } = null!;
        public List<CustomerAddress> Addresses { get; set; } = new();
        public CustomerAddress? DefaultBillingAddress { get; set; }
        public List<Order> RecentOrders { get; set; } = new();
    }

    public class UpdateProfileViewModel
    {
        [Required, StringLength(100)] public string FirstName { get; set; } = "";
        [Required, StringLength(100)] public string LastName { get; set; } = "";
        [Phone] public string? PhoneNumber { get; set; }
    }

    public class OrderListViewModel
    {
        public IEnumerable<Order> Orders { get; set; } = new List<Order>();
        public string Filter { get; set; } = "All";
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – DASHBOARD / ORDERS / PRODUCTS / CUSTOMERS
    // ══════════════════════════════════════════════════════════════
    public class AdminDashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public decimal TotalRevenue { get; set; }
        public IEnumerable<Order> RecentOrders { get; set; } = new List<Order>();
        public IEnumerable<Product> LowStockProducts { get; set; } = new List<Product>();
        public IEnumerable<ReturnRequest> PendingReturns { get; set; } = new List<ReturnRequest>();
        public IEnumerable<Customer> RecentCustomers { get; set; } = new List<Customer>();
    }

    public class ProductFormViewModel
    {
        public int Id { get; set; }
        [Required, StringLength(200)] public string Name { get; set; } = "";
        public string? Description { get; set; }
        [Required, Range(0.01, 9999999)] public decimal Price { get; set; }
        [Range(0.01, 9999999)] public decimal? DiscountPrice { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public string? Brand { get; set; }
        public bool IsActive { get; set; } = true;
        [Required] public int CategoryId { get; set; }
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }

    public class AddDeliveryTrackingViewModel
    {
        public int OrderId { get; set; }
        [Required, StringLength(200)] public string Status { get; set; } = "";
        [StringLength(300)] public string? Location { get; set; }
        public string? Notes { get; set; }
        public DateTime TrackingTime { get; set; } = DateTime.Now;
    }

    public class CustomerDetailViewModel
    {
        public Customer Customer { get; set; } = null!;
        public List<CustomerAddress> Addresses { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }

    // ══════════════════════════════════════════════════════════════
    //  JOB APPLICATION (public-facing form)
    // ══════════════════════════════════════════════════════════════
    public class JobApplicationViewModel
    {
        [Required(ErrorMessage = "Full name is required."), StringLength(100)]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Email is required."), EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Phone is required."), Phone]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Please select a position.")]
        public JobPosition? Position { get; set; }

        [StringLength(500)] public string? Experience { get; set; }

        [Required(ErrorMessage = "Please tell us why we should hire you.")]
        [StringLength(2000)] public string WhyHireYou { get; set; } = "";

        [Url, StringLength(500)] public string? ResumeLink { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – JOB APPLICATIONS LIST
    // ══════════════════════════════════════════════════════════════
    public class JobApplicationsListViewModel
    {
        public IEnumerable<JobApplication> Applications { get; set; } = new List<JobApplication>();
        public string Filter { get; set; } = "All";
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int HiredCount { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – ONBOARD EMPLOYEE (when application is approved/hired)
    // ══════════════════════════════════════════════════════════════
    public class OnboardEmployeeViewModel
    {
        public int JobApplicationId { get; set; }
        public string ApplicantName { get; set; } = "";
        public JobPosition Position { get; set; }

        [Required] public WorkMode WorkMode { get; set; } = WorkMode.OnSite;

        [Required, Range(1, 99999, ErrorMessage = "Please enter a valid daily rate.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DailySalaryRate { get; set; }

        [StringLength(200)] public string? Department { get; set; }
        [StringLength(300)] public string? Address { get; set; }

        [Required] public DateTime StartDate { get; set; } = DateTime.Today;

        [StringLength(1000)] public string? AdminNote { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – EMPLOYEES LIST
    // ══════════════════════════════════════════════════════════════
    public class EmployeesListViewModel
    {
        public IEnumerable<Employee> Employees { get; set; } = new List<Employee>();
        public string Filter { get; set; } = "All";
        public int ActiveCount { get; set; }
        public int OnSiteCount { get; set; }
        public int OnlineCount { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – EMPLOYEE DETAIL (DTR + Salary all in one)
    // ══════════════════════════════════════════════════════════════
    public class EmployeeDetailViewModel
    {
        public Employee Employee { get; set; } = null!;
        public List<DtrEntry> DtrEntries { get; set; } = new();
        public List<SalaryRecord> SalaryRecords { get; set; } = new();

        // Aggregates
        public decimal TotalHoursThisMonth { get; set; }
        public decimal TotalEarningsThisMonth { get; set; }
        public decimal WalletBalance { get; set; }  // sum of deposits - withdrawals

        // Form models for quick entry on the same page
        public DtrEntryViewModel NewDtr { get; set; } = new();
        public SalaryRecordViewModel NewSalary { get; set; } = new();

        public int SelectedMonth { get; set; } = DateTime.Now.Month;
        public int SelectedYear { get; set; } = DateTime.Now.Year;
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – DTR ENTRY FORM
    // ══════════════════════════════════════════════════════════════
    public class DtrEntryViewModel
    {
        public int EmployeeId { get; set; }

        [Required] public DateTime WorkDate { get; set; } = DateTime.Today;

        // "HH:mm" strings — parsed in controller
        public string? TimeIn { get; set; }
        public string? TimeOut { get; set; }

        public bool IsAbsent { get; set; } = false;
        public bool IsHalfDay { get; set; } = false;

        [StringLength(500)] public string? Notes { get; set; }
    }

    // ══════════════════════════════════════════════════════════════
    //  ADMIN – SALARY RECORD FORM
    // ══════════════════════════════════════════════════════════════
    public class SalaryRecordViewModel
    {
        public int EmployeeId { get; set; }

        [Required] public SalaryTxType Type { get; set; } = SalaryTxType.Deposit;

        [Required, Range(1, 9999999, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [StringLength(300)] public string? Description { get; set; }

        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Today;

        [StringLength(100)] public string? ReferenceNo { get; set; }
    }
}