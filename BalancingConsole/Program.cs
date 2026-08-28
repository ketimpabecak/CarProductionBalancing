using CarProductionBalancing.Exceptions;
using CarProductionBalancing;

Console.WriteLine("=== Balancing Algorithm - Manual Test ===\n");

var algorithm = new BalancingAlgorithm();

// Test 1: Sample dari dokumen
Console.WriteLine("Test 1: Sample dari dokumen");
int[] input1 = { 4, 5, 1, 7, 6, 4, 0 };
PrintResult(algorithm, input1);

// Test 2: Total habis dibagi
Console.WriteLine("\nTest 2: Total habis dibagi");
int[] input2 = { 2, 4, 6, 0 };
PrintResult(algorithm, input2);

// Test 3: Semua slot tidak aktif
Console.WriteLine("\nTest 3: Semua slot tidak aktif");
int[] input3 = { 0, 0, 0, 0 };
PrintResult(algorithm, input3);

// Test 4: Hanya satu slot aktif
Console.WriteLine("\nTest 4: Hanya satu slot aktif");
int[] input4 = { 0, 0, 5, 0 };
PrintResult(algorithm, input4);

// Test 5: Input tidak valid (negatif)
Console.WriteLine("\nTest 5: Input tidak valid (negatif)");
try
{
    int[] input5 = { -1, 2, 3 };
    int[] result5 = algorithm.Balance(input5);
}
catch (InvalidPlanningException ex)
{
    Console.WriteLine($"Error tertangkap: {ex.Message}");
}

// Helper function untuk print hasil
void PrintResult(IBalancingAlgorithm algo, int[] input)
{
    Console.WriteLine($"Input    : [{string.Join(", ", input)}]");
    int[] result = algo.Balance(input);
    Console.WriteLine($"Output   : [{string.Join(", ", result)}]");
    Console.WriteLine($"Total in : {input.Sum()}");
    Console.WriteLine($"Total out: {result.Sum()}");
    Console.WriteLine($"Invariant terjaga: {input.Sum() == result.Sum()}");
}