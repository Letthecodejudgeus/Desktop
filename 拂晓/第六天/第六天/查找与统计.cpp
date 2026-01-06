#include<iostream>
#include<vector>
#include<algorithm>
using namespace std;
int main() {
	vector<int> v = { 12,23,34,21,23,81,96,99 };
	int evenCount = 0;
	int maxVal = v[0], int minVal = v[0]; 
	int target = 30;
	int targetIndex = -1;
	for (int i = 0;i < v.size();i++) {
		if (v[i] % 2 == 0)
			evenCount++;
		if (v[i] > maxVal) 
			maxVal = v[i];
		if (v[i] < minVal) 
			minVal = v[i];
		if (v[i] = target) targetIndex = i;  
	}
	cout << "偶数个数: " << evenCount << endl;
	cout << "最大值: " << maxVal << "最小值: " << minVal << endl;
	if (targetIndex != -1)
		cout << "值:" << target << "存在,索引为:" << targetIndex << endl;
	else
		cout << "值:" << target << "不存在" << endl;
	return 0;
	
}
