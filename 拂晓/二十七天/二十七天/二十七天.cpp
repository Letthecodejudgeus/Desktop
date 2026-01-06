#include <iostream>
#include<stdlib.h>
#include<time.h>
using namespace std;
int main() {
	int nums[5];
	int sum = 0;
	srand((unsigned int)time(NULL));
	//循环赋值(80-99)
	for (int i = 0;i < 5;i++) {
		nums[i] = rand() % 20 + 80;
	}
	cout << "学生成绩:" << endl;//打印成绩
	for (int i = 0;i < 5;i++) {
		cout << nums[i] << endl;
		sum += nums[i];//累加求和
	}
	float avg = (float)sum / 5;
	cout << "平均分:" << avg << endl;
	return 0;
}