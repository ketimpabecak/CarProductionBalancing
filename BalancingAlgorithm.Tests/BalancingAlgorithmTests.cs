using Xunit;
using CarProductionBalancing;
using CarProductionBalancing.Exceptions;

namespace BalancingAlgorithm.Tests;

public class BalancingAlgorithmTests
{
    private readonly IBalancingAlgorithm _algorithm = new CarProductionBalancing.BalancingAlgorithm();

    // Test 1: Sample dari dokumen
    [Fact]
    public void Balance_SampleFromDocument_ReturnsExpected()
    {
        int[] input = { 4, 5, 1, 7, 6, 4, 0 };
        int[] expected = { 4, 5, 4, 5, 5, 4, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 2: Total habis dibagi (tidak ada sisa)
    [Fact]
    public void Balance_TotalDivisible_ReturnsEvenDistribution()
    {
        int[] input = { 2, 4, 6, 0 };
        int[] expected = { 4, 4, 4, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 3: Total bersisa (remainder > 0)
    [Fact]
    public void Balance_WithRemainder_DistributesToLargestOriginal()
    {
        int[] input = { 3, 2, 0 };
        int[] expected = { 3, 2, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 4: Semua slot tidak aktif (semua 0)
    [Fact]
    public void Balance_AllZeros_ReturnsAllZeros()
    {
        int[] input = { 0, 0, 0, 0 };
        int[] expected = { 0, 0, 0, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 5: Hanya satu slot aktif
    [Fact]
    public void Balance_OnlyOneActiveSlot_KeepsTotal()
    {
        int[] input = { 0, 0, 5, 0 };
        int[] expected = { 0, 0, 5, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 6: Tie (nilai sama, tie-breaker = index lebih kecil)
    [Fact]
    public void Balance_WithTie_EarlierSlotGetsPriority()
    {
        // Total 7, 3 aktif, base=2, remainder=1
        // Slot 0 dan 1 sama-sama bernilai 3 (tie)
        // Slot 0 harus dapat +1 karena index lebih kecil
        int[] input = { 3, 3, 1 };
        int[] expected = { 3, 2, 2 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }

    // Test 7: Input tidak valid (negatif)
    [Fact]
    public void Balance_NegativeInput_ThrowsException()
    {
        int[] input = { -1, 2, 3 };

        var exception = Assert.Throws<InvalidPlanningException>(
            () => _algorithm.Balance(input)
        );

        Assert.Contains("negatif", exception.Message);
    }

    // === INVARIANT TESTS (Wajib sesuai requirement) ===

    [Fact]
    public void Balance_Invariant_TotalDoesNotChange()
    {
        int[] input = { 4, 5, 1, 7, 6, 4, 0 };
        int originalTotal = input.Sum();

        int[] result = _algorithm.Balance(input);

        Assert.Equal(originalTotal, result.Sum());
    }

    [Fact]
    public void Balance_Invariant_ZeroSlotsStayZero()
    {
        int[] input = { 4, 5, 1, 7, 6, 4, 0 };

        int[] result = _algorithm.Balance(input);

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == 0)
            {
                Assert.Equal(0, result[i]);
            }
        }
    }

    [Fact]
    public void Balance_Invariant_MaxDifferenceAmongActiveSlotsIsOne()
    {
        int[] input = { 4, 5, 1, 7, 6, 4, 0 };

        int[] result = _algorithm.Balance(input);

        var activeValues = result.Where((val, idx) => input[idx] > 0).ToList();
        int maxDiff = activeValues.Max() - activeValues.Min();

        Assert.True(maxDiff <= 1, $"Selisih max adalah {maxDiff}, seharusnya <= 1");
    }

    //3 Edge case tambahan
    //Array kosong
    [Fact]
    public void Balance_EmptyArray_ThrowsException()
    {
        int[] input = Array.Empty<int>();

        var exception = Assert.Throws<InvalidPlanningException>(
            () => _algorithm.Balance(input)
        );

        Assert.Contains("kosong", exception.Message.ToLower());
    }

    //Value yang sangat besar
    [Fact]
    public void Balance_LargeValues_PreventsIntegerOverflow()
    {
        // Total = 2.000.000.000 (masih muat di int, tapi berisiko overflow jika dijumlahkan sembarangan)
        int[] input = { 1_000_000_000, 1_000_000_000, 0 };
        int[] expected = { 1_000_000_000, 1_000_000_000, 0 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
        Assert.Equal(2_000_000_000, result.Sum()); // Memastikan total tidak overflow menjadi negatif
    }

    //Semua slot memiliki value yang sama
    [Fact]
    public void Balance_AlreadyBalancedActiveSlots_RemainsUnchanged()
    {
        int[] input = { 4, 4, 4, 4 };
        int[] expected = { 4, 4, 4, 4 };

        int[] result = _algorithm.Balance(input);

        Assert.Equal(expected, result);
    }
}