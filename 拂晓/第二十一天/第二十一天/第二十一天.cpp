#include <iostream>
#include <vector>
using namespace std;

// 二叉树节点定义
struct TreeNode {
    int val;
    TreeNode* left;
    TreeNode* right;
    TreeNode() : val(0), left(nullptr), right(nullptr) {}
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
    TreeNode(int x, TreeNode* left, TreeNode* right) : val(x), left(left), right(right) {}
};

// 前序遍历：根 → 左 → 右
vector<int> preorder(TreeNode* root) {
    if (!root) return {};

    vector<int> left = preorder(root->left);
    vector<int> right = preorder(root->right);

    vector<int> res = { root->val };
    res.insert(res.end(), left.begin(), left.end());
    res.insert(res.end(), right.begin(), right.end());
    return res;
}

// 主函数：测试前序遍历
int main() {
    // 构建如下二叉树：
    //       1
    //      / \
    //     2   3
    //    /
    //   4
    TreeNode* root = new TreeNode(1);
    root->left = new TreeNode(2);
    root->right = new TreeNode(3);
    root->left->left = new TreeNode(4);

    // 执行前序遍历
    vector<int> result = preorder(root);

    // 输出结果：应为 [1, 2, 4, 3]
    cout << "Preorder traversal: ";
    for (int val : result) {
        cout << val << " ";
    }
    cout << endl;

    // （可选）释放内存（简单场景可省略，但良好习惯）
    // 实际中可用智能指针或递归 delete，此处略

    return 0;
}