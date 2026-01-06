
#include <iostream>
using namespace std;
#include<string>
#include <unordered_map>
int main()
{
	unordered_map<string, int> wordCount;
	wordCount["apple"]++;
	wordCount["banana"]++;
	wordCount["apple"]++;
	for (auto& pair : wordCount) {
		cout << pair.first << ":" << pair.second << endl;
	}
	return 0;
}
