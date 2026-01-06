// 第十天.cpp : 此文件包含 "main" 函数。程序执行将在此处开始并结束。
//

#include <iostream>
#include <vector>
#include<string>
using namespace std;
struct Student {
    string name;
    int age;
   
};
int main()
{
    vector<Student> students;
    Student s1 = {"Alice",20 };
    Student s2 = { "Werer",23 };
    Student s3 = { "wdsda",34 };
    Student s4 = { "dsdsa",32 };
    students.push_back(s1);
    students.push_back(s2);
    students.push_back(s3);
    students.push_back(s4);
    for (int i = 0;i < students.size();i++) { cout << "Name:" << students[i].name << "Age:" << students[i].age << endl; }
    return 0;
}
