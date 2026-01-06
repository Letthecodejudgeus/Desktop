
#include <iostream>
using namespace std;
struct ListNode {
	int val;
	ListNode* next;
};
//写一个函数 bool find(ListNode* head, int target) 查找目标值
bool find(ListNode* head, int target) {
	ListNode* p = head;
	while (p != nullptr) {
		if (p->val = target) return true;
		p = p->next;
	}
	return false;
}
int main()
{
	ListNode* head = new ListNode();
	ListNode* second = new ListNode();
	ListNode* third = new ListNode();
	head->val = 1;
	second->val = 2;
	third->val = 3;
	head->next = second;
	second->next = third;
	third->next = nullptr;
	ListNode* p = head;
	while (p != nullptr) {
		cout << p->val << " ";
		p = p->next;
	}
	if (find(head, 2)) {
		cout<<"10";
	}
	cout << endl;

}

