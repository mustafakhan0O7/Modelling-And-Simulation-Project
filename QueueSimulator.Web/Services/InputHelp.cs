namespace QueueSimulator.Web.Services;

/// <summary>One plain-language line under each input: what it means, its unit and an example.</summary>
public static class InputHelp
{
 public const string Model="First letter: arrivals. Second: service. M = random (Poisson / exponential), G = any distribution.";
 public const string Servers="How many servers work in parallel (c). One queue feeds them all. Example: 1 for a single counter, 3 for three counters.";
 public const string Priority="None: first come, first served. Preemptive: a higher-priority customer (1 = highest) stops a lower-priority one in service; the stopped customer resumes later.";
 public const string TimeUnit="The unit every time on this page is in. Changing it relabels the numbers; it does not convert them.";
 public const string Distribution="How the times vary from customer to customer. The model above decides which choices are allowed.";
 public const string GivenAs="Pick the form the question gives you: the distribution's own parameters, or its mean with a spread (σ, σ² or k).";
 public const string MeanInterArrival="Average time between two arrivals, in the time unit. Example: 2.65 means a new customer comes every 2.65 minutes on average.";
 public const string MeanService="Average time one server spends on one customer, in the time unit. Example: 7.45 means each service takes 7.45 minutes on average.";
 public const string PoissonMean="λ, the mean of the Poisson table. Each inter-arrival time is read from this table with a random number R. Example: 2.65.";
 public const string Minimum="a, the shortest possible time. Every value from a to b is equally likely. Example: a = 2.";
 public const string Maximum="b, the longest possible time; must be larger than a. Example: b = 6.";
 public const string StandardDeviation="σ, how far times typically sit from the mean, in the time unit. 0 means every time is the same.";
 public const string Variance="σ², the standard deviation squared, in the time unit squared. Give σ or σ², not both.";
 public const string NormalMean="μ, the centre of the bell curve, in the time unit. Example: 5.";
 public const string Shape="k, the number of exponential stages added together. Larger k means less spread. Example: k = 2.";
 public const string Scale="θ, the mean length of one stage, in the time unit. Mean = k · θ. Example: θ = 2.";
 public const string Cv="Coefficient of variation = σ ÷ mean, with no unit. 1 behaves like exponential; 0 means constant times.";
 public const string Customers="Poisson table: one customer per row of the table. Until closing: customers keep arriving until the closing time. Fixed: exactly the number you type.";
 public const string CloseTime="Arrivals stop at this time, in the time unit. Customers already inside are still served.";
 public const string FixedCustomers="Exactly how many customers to simulate (1 to 1000).";
 public const string RoundTimes="Rounds every generated time to a whole number, as in the class spreadsheet.";
 public const string PriorityTable="Each level's chance of being drawn. A random number R picks the level whose range contains it. The chances must add up to 1.";
 public const string GivenPriorities="Type one priority per customer, in arrival order, separated by commas. 1 is the most urgent.";
}
