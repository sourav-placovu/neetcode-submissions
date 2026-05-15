public class Solution {
    public int MaxProfit(int[] prices) {
        int buy = 0,
            sell = 1,
            maxProfit = 0;
        while(sell < prices.Length){
            if(prices[buy]<prices[sell]){
                int profit = prices[sell]-prices[buy];
                maxProfit = Math.Max(maxProfit,profit);
            }else{
                buy=sell;
            }
            sell++;
        }
        return maxProfit;
    }
}
