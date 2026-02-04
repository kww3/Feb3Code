int[] Stock_prices = {7, 5, 2, 11, 5, 6};

public class Profit_price
{
    public int result = 0;
    public int max_profit = 0;
    public int[][] values_used ={};
    public int MaxProf(int[] Stock)
    {
        for (int i = 0; i < Stock.Length - 1; i++)
        {
            values_used[i] = Stock[i];
            for (int j = 0; j < Stock.Length; j++)
            {
                values_used[j] = Stock[j];
                result = Stock[j] - Stock[i];
                if (result > max_profit)
                    max_profit = result;   
            }
        }
    }
}