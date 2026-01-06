
#include <iostream>
#include <set>
using namespace std;
int main()
{
	set<int> nums;
	nums.insert(5);
	nums.insert(3);
	nums.insert(7);
	nums.insert(3);
	nums.insert(5);
	for (int n : nums) {
		cout << n << endl;
	}
	return 0;
}
