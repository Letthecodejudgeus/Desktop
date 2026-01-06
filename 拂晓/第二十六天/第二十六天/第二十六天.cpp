#include<iostream>
using namespace std;
int main() {
	int score;
	cout << "请输入成绩:" << endl;
	cin >> score;
	if (score < 0 || score>100) {
		cout << "你输入的成绩有误,请重新输入:";
	}
	if (score >= 90) {
		cout << "优秀";

	}
	else if (score >= 60) {
		cout << "及格";
	}
	else {
		cout << "不及格";
	}
	/*int x, y;
	cout << "请输入两个整数:" << endl;
	if (y == 0) {
		cout << "除数不能为零";
	}
	if (x % y == 0) {
		cout << "x能被y整除";
	}
	else {
		cout << x << "不能被" << y << "整除" << endl;
	}*/
}