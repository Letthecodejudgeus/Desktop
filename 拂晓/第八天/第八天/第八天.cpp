// 第八天.cpp : 
#include <iostream>
#include<string>
using namespace std;


struct Student {
	int age;
	string name;
};
int main()
{
	Student S;
	S.age = 17;
	S.name = "donk";
	cout << S.name << "冠军的年龄是:" << S.age << endl;
	return 0;
}
