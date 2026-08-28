using CarProductionBalancing.Exceptions;

namespace CarProductionBalancing;

// Implementasi algoritma balancing untuk meratakan rencana produksi.
// Ini adalah PURE FUNCTION - tidak ada side effects, tidak mengakses database/UI.
public class ProductionBalancer : IBalancingAlgorithm
{
    public int[] Balance(int[] originalPlan)
    {
        // 1. Validasi input
        ValidateInput(originalPlan);

        // 2. Hitung total produksi
        int total = CalculateTotal(originalPlan);

        // 3. Identifikasi slot aktif (nilai > 0)
        var activeSlots = GetActiveSlots(originalPlan);

        // 4. Edge case: semua slot tidak aktif (semua 0)
        if (activeSlots.Count == 0)
        {
            return new int[originalPlan.Length]; // Return array penuh 0
        }

        // 5. Hitung nilai dasar dan sisa
        int baseValue = total / activeSlots.Count;
        int remainder = total % activeSlots.Count;

        // 6. Urutkan slot aktif berdasarkan:
        //    - Prioritas 1: nilai awal TERBESAR (descending)
        //    - Prioritas 2: index TERKECIL (ascending) untuk tie-breaker
        var sortedActiveSlots = activeSlots
            .OrderByDescending(index => originalPlan[index])
            .ThenBy(index => index)
            .ToList();

        // 7. Bangun array hasil
        int[] result = new int[originalPlan.Length];

        for (int i = 0; i < sortedActiveSlots.Count; i++)
        {
            int slotIndex = sortedActiveSlots[i];

            // Slot yang mendapat sisa (+1)
            if (i < remainder)
            {
                result[slotIndex] = baseValue + 1;
            }
            // Slot yang hanya dapat nilai dasar
            else
            {
                result[slotIndex] = baseValue;
            }
        }

        // Slot yang tidak aktif (nilai awal = 0) otomatis tetap 0
        // karena array di-inisialisasi dengan default value 0

        return result;
    }

    // <summary>
    // Validasi input planning.
    // </summary>
    private void ValidateInput(int[] originalPlan)
    {
        if (originalPlan == null)
        {
            throw new InvalidPlanningException("Planning tidak boleh null.");
        }

        if (originalPlan.Length == 0)
        {
            throw new InvalidPlanningException("Planning tidak boleh kosong.");
        }

        for (int i = 0; i < originalPlan.Length; i++)
        {
            if (originalPlan[i] < 0)
            {
                throw new InvalidPlanningException(
                    $"Slot ke-{i + 1} memiliki nilai negatif ({originalPlan[i]}). " +
                    "Nilai tidak boleh negatif."
                );
            }
        }
    }

    // <summary>
    // Hitung total produksi dari semua slot.
    // </summary>
    private int CalculateTotal(int[] originalPlan)
    {
        int total = 0;
        foreach (int value in originalPlan)
        {
            total += value;
        }
        return total;
    }

    // <summary>
    // Dapatkan list index dari slot yang aktif (nilai > 0).
    // </summary>
    private List<int> GetActiveSlots(int[] originalPlan)
    {
        var activeSlots = new List<int>();

        for (int i = 0; i < originalPlan.Length; i++)
        {
            if (originalPlan[i] > 0)
            {
                activeSlots.Add(i);
            }
        }

        return activeSlots;
    }
}