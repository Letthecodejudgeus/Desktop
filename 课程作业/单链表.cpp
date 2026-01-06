#include<stdio.h>
#include<stdlib.h>
struct Node{
	int data;
	struct Node* next; 
};
// 创建新节点
struct Node* createNode(int data) {
    struct Node* newNode = (struct Node*)malloc(sizeof(struct Node));
    if (newNode == NULL) {
        printf("内存分配失败\n");
    }
    newNode->data = data;
    newNode->next = NULL;
    return newNode;
}
// 头插
void insertAtHead(struct Node** head, int data) {
    struct Node* newNode = createNode(data);
    newNode->next = *head;
    *head = newNode;
}
// 尾插
void insertAtTail(struct Node** head, int data) {
    struct Node* newNode = createNode(data);
    if (*head == NULL) {
        *head = newNode;
        return;
    }
    struct Node* current = *head;
    while (current->next != NULL) {
        current = current->next;
    }
    current->next = newNode;
}
//删除节点 
void deleteNode(struct Node*head,int key){
	 if(*head==NULL){
	 	return 0;
	 }
}
//反转链表
void reverseList(struct Node*head){
	 struct Node* newNode = createNode(data);
	 *head=*head->next;
	 *head->next=newNode;
} 
//打印链表
void printList(struct Node* head){
	struct Node* current=head;
	current=current->next;
	if(*head!=NULL){
		printf("%d\n",current->data); 
		current=current->next;
	}
} 
int main(){

 struct Node* head = NULL;
    insertAtHead(&head, 1);
    insertAtTail(&head, 2);
    insertAtTail(&head, 3);
    printf("原始链表：");
    deleteNode(&head,2);
    printf("删除节点2后的链表:");
    reverseList(&head);
    printf("反转:"); 
    printList(head);
    return 0;
}
