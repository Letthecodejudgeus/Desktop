

// 第九天.cpp : 此文件包含 "main" 函数。程序执行将在此处开始并结束。
//

#include <iostream>
#include <vector>
using namespace std;
int main()
{
	vector<int> v = { 1,4,5,3,8 };
	int maxVal = v[0];
	for (int i = 1;i < v.size(); i++) {
		if (v[i] > maxVal) maxVal = v[i];
	}
	cout << "Max is" << maxVal << endl;
	return 0;
}
