//*****************************************************************************
//** 2141. Maximum Running Time of N Computers                      leetcode **
//*****************************************************************************
//** Batteries scattered, each with fading light,                            **
//** We search for minutes all machines can fight.                           **
//** By testing time through binary’s gentle art,                            **
//** We find the longest run when every spark does its part.                 **
//*****************************************************************************

long long maxRunTime(int n, int* batteries, int batteriesSize) {
    long long total = 0;
    int i = 0;
    
    for(i = 0; i < batteriesSize; i++)
    {
        total += (long long)batteries[i];
    }
    
    long long left = 1;
    long long right = total / n;
    long long ans = 0;
    
    while(left <= right)
    {
        long long mid = (left + right) / 2;
        long long power = 0;
        
        for(i = 0; i < batteriesSize; i++)
        {
            long long b = batteries[i];
            power += b < mid ? b : mid;
        }
        
        if(power >= mid * n)
        {
            ans = mid;
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }
    
    return ans;
}