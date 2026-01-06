
#include <iostream>
using namespace std;
//定义链表、
struct ListNode {
    int val;
    ListNode* next;
};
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
    cout << endl;
    return 0;
}

