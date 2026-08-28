namespace CarProductionBalancing;

public interface IBalancingAlgorithm
{
    // Meratakan rencana produksi tanpa mengubah total.
    // <param name = "originalPlan" > Array rencana awal (tidak boleh null, tidak boleh negatif).</param>
    // <returns>Array hasil balancing dengan panjang yang sama.</returns>
    // <exception cref = "InvalidPlanningException" > Jika input tidak valid.</exception>
    int[] Balance(int[] originalPlan);
}