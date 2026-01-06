
#include <iostream>
using namespace std;
struct TreeNode {
	int val;
	TreeNode* left;
	TreeNode* right;



};
int main()
{
	TreeNode* root = new TreeNode();
	root->val = 1;
	root->left = new TreeNode();
	root->left->val = 2;
	root->right = new TreeNode();
	root->right->val = 3;
	root->left->left = root->left->right = nullptr;
	root->right->left = root->right->right = nullptr;
	cout << "Tree created: " << root->val << endl;
	return 0;
}
