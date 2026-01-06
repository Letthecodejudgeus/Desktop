
#include <iostream>
//指针基础
using namespace std;
int main()
{
	int a = 20;
	int* p = &a;
	cout << "a="<<a << endl;
	cout << "ADDRESS:" << &a << endl;
	cout << "p points to:" << p << endl;
	cout << "p的值" << *p << endl;
	*p = 30;
	cout << "p改完的值为:" << *p << endl;
}

