
#include <iostream>
using namespace std;
int getMax(int a, int b);
void printStar(int rows);
int main()
{
    int num1, num2;
    cout << "请输入两个整数:";
    cin >> num1 >> num2;
    int maxVal = getMax(num1, num2);
    cout << "较大值:" << maxVal << endl;
    int rows;
    cout << "请输入直角三角形的行数:";
    cin >> rows;
    printStar(rows);
    return 0;
}
int getMax(int a, int b) {
    return (a > b ? a : b);

}
void printStar(int rows){
    for (int i = 1;i <= rows;i++) {
        for (int j = 1;j <= i;j++) {
            cout << "*";
        }
        cout << endl;
    }

}