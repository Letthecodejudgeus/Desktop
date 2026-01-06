#include <iostream>
#include <vector>
using namespace std;

// 二叉树节点结构定义
struct TreeNode {
    int val;                // 节点存储的值
    TreeNode* left;         // 指向左子树的指针
    TreeNode* right;        // 指向右子树的指针

    // 默认构造函数：创建值为0、左右子树为空的节点
    TreeNode() : val(0), left(nullptr), right(nullptr) {}

    // 带一个参数的构造函数：用于创建叶子节点或指定值的节点
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}

    // 带三个参数的构造函数：用于直接指定值和左右子树
    TreeNode(int x, TreeNode* left, TreeNode* right)
        : val(x), left(left), right(right) {
    }
};

// 中序遍历函数（递归实现）
// 遍历顺序：左子树 → 根节点 → 右子树
vector<int> inorder(TreeNode* root) {
    // 基线条件：如果当前节点为空，返回空列表
    if (!root) {
        return {};
    }

    // 1. 递归遍历左子树，得到左子树的中序序列
    vector<int> leftPart = inorder(root->left);

    // 2. 递归遍历右子树，得到右子树的中序序列
    vector<int> rightPart = inorder(root->right);

    // 3. 合并结果：[左子树结果] + [当前根节点值] + [右子树结果]
    vector<int> result = leftPart;           // 先加入左子树
    result.push_back(root->val);             // 再加入根节点
    result.insert(result.end(),              // 最后加入右子树
        rightPart.begin(),
        rightPart.end());

    return result;
}

// 主函数：用于测试中序遍历
int main() {
    // 构建如下二叉树：
    //       1
    //        \
    //         2
    //        /
    //       3
    //
    // 中序遍历结果应为：[1, 3, 2]

    TreeNode* root = new TreeNode(1);
    root->right = new TreeNode(2);
    root->right->left = new TreeNode(3);

    // 调用中序遍历函数
    vector<int> result = inorder(root);

    // 输出结果
    cout << "Inorder traversal: ";
    for (int val : result) {
        cout << val << " ";
    }
    cout << endl;

    // 注意：实际项目中应释放动态分配的内存（此处为简化省略）

    return 0;
}
