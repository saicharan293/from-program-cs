int[] nums = {1, 2, 3};

int maxNo = nums[0];

for(int i = 1; i < nums.Length; i++ ){
    if(nums[i]<maxNo){
        maxNo = nums[i];
    }
}

Console.WriteLine(maxNo);