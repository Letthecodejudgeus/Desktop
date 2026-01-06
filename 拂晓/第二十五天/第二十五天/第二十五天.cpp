#include <iostream>//前序遍历
#include <vector>
using namespace std;
struct TreeNode {//创建treenode
    int val;
    TreeNode* left;
    TreeNode* right;
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
};

class Solution {
public:
    vector<int> preorderTraversal(TreeNode* root) {
        if (!root) return {};
        vector<int> res{ root->val };
        auto left = preorderTraversal(root->left);
        auto right = preorderTraversal(root->right);
        res.insert(res.end(), left.begin(), left.end());
        res.insert(res.end(), right.begin(), right.end());
        return res;
    }
};

// 测试示例
int main() {
    // 构建简单树:   1
    //                 \
    //                  2
    //                 /
    //                3
    TreeNode* root = new TreeNode(1);//创建根节点
    root->right = new TreeNode(2);//根左
    root->right->left = new TreeNode(3);//根右

    Solution sol;//创建前面类的一个对象
    vector<int> result = sol.preorderTraversal(root);
    for (int x : result) {
        cout << x << " "; // 输出: 1 2 3
    }
    return 0;
}
