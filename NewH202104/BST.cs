using Huangbo.AStarPetri;
using System;

namespace NewH202104
{
    public class BSTNode
    {
        public Array key;
        public BSTNode left, right, parent;
        public TempList aStarNodes;
        public bool color;
        public BSTNode(AStarNode aStarNode, BSTNode parent = null, BSTNode left = null, BSTNode right = null)
        {
            key = aStarNode.M;
            aStarNodes = new TempList(aStarNode);//可以无序插入
            this.left = left;
            this.right = right;
            this.parent = parent;
            color = true;
        }
        public BSTNode(Array key)
        {
            this.key = key;
            color = true; //即 Red
        }
    }
    public class BST//此处使用RedBlackTree实现
    {
        public FMap fMap;
        public BSTNode root;//BST根节点
        public decimal totalStates;
        public static bool RIGHT = true;
        public static bool LEFT = false;
        public static bool Red = true;
        public static bool Black = false;

        public BST()
        {
            totalStates = 0;
            fMap = new FMap();
        }
        public BST(BSTNode bSTNode)
        {
            root = bSTNode;
        }

        // 调试专用：验证红黑树性质
        public void VerifyTreeIntegrity()
        {
            if (root == null) return;

            // 规则1：根必须是黑
            if (root.color == Red) throw new Exception("Tree Integrity Violated: Root is Red");

            // 递归检查
            CheckNode(root);
        }

        private int CheckNode(BSTNode node)
        {
            if (node == null) return 1; // 空节点黑高为1

            // 规则2：不能有连续红节点
            if (node.color == Red)
            {
                if (GetColor(node.left) == Red || GetColor(node.right) == Red)
                    throw new Exception($"Tree Integrity Violated: Double Red at node {node.key}");
            }

            // 规则3：BST 排序正确性 (可选，检查 Key 是否变异)
            // if (node.left != null && orderCompare(node.left.key, node.key) >= 0) Error...
            // if (node.right != null && orderCompare(node.right.key, node.key) <= 0) Error...

            // 规则4：左右黑高必须一致
            int leftBlackHeight = CheckNode(node.left);
            int rightBlackHeight = CheckNode(node.right);

            if (leftBlackHeight != rightBlackHeight)
                throw new Exception($"Tree Integrity Violated: Black Height Mismatch at node {node.key}. Left={leftBlackHeight}, Right={rightBlackHeight}");

            // 返回该节点出发的黑高
            return leftBlackHeight + (node.color == Black ? 1 : 0);
        }

        public void Clear()
        {
            ClearNode(root);
            root = null;
        }

        private void ClearNode(BSTNode node)
        {
            if (node == null)
                return;
            else
            {
                ClearNode(node.left);
                ClearNode(node.right);
                node.aStarNodes.ClearList();
            }
        }

        internal void Insert(AStarNode S)
        {
            if (IsEmpty())
            {
                root = new BSTNode(S);
                root.color = Black;
                totalStates++;//程序无关行，计算状态数量
                fMap.InsertToF(root.aStarNodes.root.next);//程序无关行，更新firstMap
            }
            else
            {
                (int caseCode, BSTNode node, ListNode state) = Search(S);
                if (caseCode >= 0)
                {
                    if (caseCode == 1)
                    {
                        if (state.aStarNode.fValue <= S.fValue)
                            return;
                        else
                        {
                            totalStates--;
                            fMap.DeleteFromF(state);//更新FMap
                            //N' = N' \ {S'}
                            state.pre.next = state.next;
                            if (state.next != null)
                                state.next.pre = state.pre;
                        }
                    }
                    //Add S into N′;
                    ListNode insertedState;
                    if(node.aStarNodes.root.next == null)
                        insertedState = new ListNode(S, node.aStarNodes.root);
                    else
                    {
                        insertedState = new ListNode(S, node.aStarNodes.root, node.aStarNodes.root.next);
                        node.aStarNodes.root.next.pre = insertedState;
                    }
                    node.aStarNodes.root.next = insertedState;
                    /*
                    if (node.aStarNodes.root.next == null)
                    {
                        insertedState = new ListNode(S, node.aStarNodes.root);
                        node.aStarNodes.root.next = insertedState;
                    }
                    else
                    {
                        stateExist = node.aStarNodes.root.next;
                        while (stateExist.next != null)
                        {
                            if (stateExist.aStarNode.fValue < S.fValue)
                                stateExist = stateExist.next;
                            else
                                break;
                        }
                        if (stateExist.aStarNode.fValue < S.fValue)
                        {
                            insertedState = new ListNode(S, stateExist, stateExist.next);
                            if (stateExist.next != null)
                                stateExist.next.pre = insertedState;
                            stateExist.next = insertedState;
                        }
                        else
                        {
                            insertedState = new ListNode(S, stateExist.pre, stateExist);
                            stateExist.pre.next = insertedState;
                            stateExist.pre = insertedState;
                        }
                    }
                    */
                    totalStates++;//程序无关行，计算状态数量
                    fMap.InsertToF(insertedState);//更新FMap
                }
                else
                {
                    if (orderCompare(S.M, node.key) == -1)//N.k<N_F.k  (S.M<node.k)
                    {
                        node.left = new BSTNode(S, node);
                        node = node.left;
                    }
                    else  //   N.k>N_F.k   (S.M>node.k)
                    {
                        node.right = new BSTNode(S, node);
                        node = node.right;
                    }
                    totalStates++;//程序无关行，计算状态数量
                    fMap.InsertToF(node.aStarNodes.root.next);  //更新FMap
                    FixInsert(node);
                }
            }
            VerifyTreeIntegrity();
        }

        /*
        public void Insert(AStarNode state)
        {
            if (IsEmpty())
                root = new BSTNode(state);
            else
            {
                BSTNode currentNode = root;
                int compare = orderCompare(state.M, currentNode.key);
                while (currentNode != null)
                {
                    if (compare < 0)
                    {
                        if (currentNode.left != null)
                        {
                            currentNode = currentNode.left;
                            compare = orderCompare(state.M, currentNode.key);
                        }
                        else
                        {
                            currentNode.left = new BSTNode(state, currentNode);
                            break;
                        }
                    }
                    else
                    {
                        if (currentNode.right != null)
                        {
                            currentNode = currentNode.right;
                            compare = orderCompare(state.M, currentNode.key);
                        }
                        else
                        {
                            currentNode.right = new BSTNode(state, currentNode);
                            break;
                        }
                    }
                }
            }
            FixInsert(newNode);
        }
        /*
        public BSTNode Insert(BSTNode bSTNode, BSTNode newNode)
        {
            if(root == null)
            {
                root = newNode;
                return newNode;
            }
            if(bSTNode == null)
                return newNode;
            if (orderCompare(newNode.key, bSTNode.key) == -1)
            {
                bSTNode.left = Insert(bSTNode.left, newNode);
                bSTNode.left.parent = bSTNode;
            }
            else if (orderCompare(newNode.key, bSTNode.key) == 1)
            {
                bSTNode.right = Insert(bSTNode.right, newNode);
                bSTNode.right.parent = bSTNode;
            }
            else
            {

            }

            return bSTNode;
        }
        */
        public void FixInsert(BSTNode node)
        {
            while (node != null 
                && node != root 
                && GetColor(node.parent) == Red)
            {
                BSTNode parent = node.parent;
                BSTNode grandParent = parent.parent;
                if (parent == grandParent.left)//对称情况，此处为父节点为祖父节点的左子节点
                {
                    BSTNode uncle = grandParent.right;
                    if (GetColor(uncle) == Red)//情况一，叔叔节点为红色
                    {
                        parent.color = Black;
                        uncle.color = Black;
                        grandParent.color = Red;
                        node = grandParent;
                    }
                    else//情况二，叔叔节点为黑色
                    {
                        if (node == parent.right)//将LR型转为LL型
                        {
                            LeftRotate(node);
                            node = node.left;
                            parent = node.parent;
                        }
                        parent.color = Black;
                        grandParent.color = Red;
                        RightRotate(parent);
                    }
                }
                else
                {
                    BSTNode uncle = grandParent.left;
                    if (GetColor(uncle) == Red)
                    {
                        parent.color = Black;
                        uncle.color = Black;
                        grandParent.color = Red;
                        node = grandParent;
                    }
                    else
                    {
                        if (node == parent.left)
                        {
                            RightRotate(node);
                            node = node.right;
                            parent = node.parent;
                        }
                        parent.color = Black;
                        grandParent.color = Red;
                        LeftRotate(parent);
                    }
                }
            }
            if (root != null)
            {
                root.color = Black;
            }
        }

        private void RightRotate(BSTNode node)
        {
            if (node == null || node.parent == null)
                return;

            BSTNode parentNode = node.parent;
            BSTNode grandParent = parentNode.parent;
            BSTNode rightSub = node.right;

            parentNode.left = rightSub;
            if (rightSub != null)
                rightSub.parent = parentNode;

            node.right = parentNode;
            parentNode.parent = node;

            if (grandParent != null)
            {
                if (grandParent.right == node.parent)
                    grandParent.right = node;
                else
                    grandParent.left = node;
                node.parent = grandParent;
            }
            else
            {
                node.parent = null;
                root = node;
            }
        }

        public void LeftRotate(BSTNode node)
        {
            if (node == null || node.parent == null)
                return;

            BSTNode parentNode = node.parent;
            BSTNode grandParent = parentNode.parent;
            BSTNode leftSub = node.left;

            parentNode.right = leftSub;
            if (leftSub != null)
                leftSub.parent = parentNode;

            node.left = parentNode;
            parentNode.parent = node;

            if (grandParent != null)
            {
                if (grandParent.right == node.parent)
                    grandParent.right = node;
                else
                    grandParent.left = node;
                node.parent = grandParent;
            }
            else
            {
                node.parent = null;
                root = node;
            }
        }

        /*
        internal void Delete(Array key)
        {
            BSTNode node = FindNode(root, key);
            if (node == null)
            {
                return;
            }
            Delete(node);
        }
        */

        public AStarNode Pop()
        {
            AStarNode S = fMap[fMap.minKey].aStarNode;//获取当前Treap中具有最小f值的状态S,相同f值优先取最深的节点。
            Delete(S);//移除S并调整Treap
            return S;
        }

        public void Delete(AStarNode S)
        {
            BSTNode node = Search(S).node;
            //搜索N中的S
            ListNode stateExist = node.aStarNodes.root.next;
            while (stateExist.aStarNode != S)
            {
                stateExist = stateExist.next;
            }

            //删除N中S
            stateExist.pre.next = stateExist.next;
            if (stateExist.next != null)
                stateExist.next.pre = stateExist.pre;
            totalStates--;//程序无关行，计算状态数量
            fMap.DeleteFromF(stateExist);  //更新fMap

            if (node.aStarNodes.isEmpty())
            {
                if (node.left != null && node.right != null)
                {
                    BSTNode rightMostNode = FindMaximum(node.left);
                    SwapNodeData(node, rightMostNode);
                    node = rightMostNode;
                }

                BSTNode child = node.left ?? node.right;
                bool deletedNodeColor = node.color;

                if (child == null)
                {
                    if (deletedNodeColor == Black)
                    {
                        FixDelete(node);
                    }
                    ReplaceNode(node, null);
                    
                }
                else
                {
                    if (deletedNodeColor == Black)
                    {
                        ReplaceNode(node, child);
                        if (child.color == Red)
                        {
                            child.color = Black;
                        }
                        else
                        {
                            FixDelete(child);
                        }
                    }
                    else
                        ReplaceNode(node, child);
                }
            }
            VerifyTreeIntegrity();
        }

        // 只需要传入当前代表“双重黑”的节点
        private void FixDelete(BSTNode node)
        {
            // node 不为空，且 node 不是根，且 node 是黑色
            while (node != root && GetColor(node) == Black)
            {
                BSTNode parent = node.parent; // 直接从 node 获取父亲，不需要传参

                // 自动判断自己是左还是右
                bool isLeftChild = (node == parent.left);

                BSTNode sibling = isLeftChild ? parent.right : parent.left;

                if (GetColor(sibling) == Red)
                {
                    sibling.color = Black;
                    parent.color = Red;
                    if (isLeftChild)
                        LeftRotate(sibling); 
                    else
                        RightRotate(sibling);

                    sibling = isLeftChild ? parent.right : parent.left;
                }

                bool siblingLeftBlack = GetColor(sibling.left) == Black; // 简化了判空，GetColor handle null
                bool siblingRightBlack = GetColor(sibling.right) == Black;

                if (siblingLeftBlack && siblingRightBlack)
                {
                    sibling.color = Red;
                    node = parent; // 问题上移
                }
                else
                {
                    if (isLeftChild && GetColor(sibling.left) == Red)
                    {
                        sibling.left.color = Black; 
                        sibling.color = Red; 
                        RightRotate(sibling.left); 
                        sibling = parent.right;
                    }
                    else if (!isLeftChild && GetColor(sibling.right) == Red)
                    {
                        sibling.right.color = Black;
                        sibling.color = Red;
                        LeftRotate(sibling.right);
                        sibling = parent.left;
                    }
                    sibling.color = parent.color;
                    parent.color = Black;

                    if (isLeftChild)
                    {
                        if (sibling.right != null)
                            sibling.right.color = Black;
                        LeftRotate(sibling);
                    }
                    else
                    {
                        if (sibling.left != null)
                            sibling.left.color = Black;
                        RightRotate(sibling);
                    }

                    node = root;
                    break;
                }
            }

            if (node != null)
                node.color = Black;
        }

        private BSTNode FindMaximum(BSTNode bSTNode)
        {
            while (bSTNode.right != null)
            {
                bSTNode = bSTNode.right;
            }
            return bSTNode;
        }


        /**
         * -1：未找到key=M的BSTNode
         * 0：存在key=M的BSTNode但是无目标S
         * 1：找到目标S
         */
        internal (int caseCode, BSTNode node, ListNode state) Search(AStarNode S)
        {
            if (IsEmpty())
                return (-1, null, null);
            BSTNode nodeExist = root;
            int compare = orderCompare(nodeExist.key, S.M);
            while (nodeExist != null)
            {
                if (compare == 0)  //N.k == S.M
                {
                    //if there exists S' in N such that S'.R=S.R
                    ListNode stateExist = nodeExist.aStarNodes.root.next;
                    while (stateExist != null)
                    {
                        if (stateExist.aStarNode.IsSameStateM_R(S))//寻找具有相同的mr的S
                        {
                            return (1, nodeExist, stateExist);
                        }
                        stateExist = stateExist.next;
                    }
                    //else
                    return (0, nodeExist, null);
                }
                else if (compare == 1)  //N.k > S.M
                {
                    if (nodeExist.left != null)
                    {
                        nodeExist = nodeExist.left;
                        compare = orderCompare(nodeExist.key, S.M);
                    }
                    else
                        return (-1, nodeExist, null);
                }
                else //compare = -1  N.k < S.M
                {
                    if (nodeExist.right != null)
                    {
                        nodeExist = nodeExist.right;
                        compare = orderCompare(nodeExist.key, S.M);
                    }
                    else
                        return (-1, nodeExist, null);
                }
            }
            return (-1, null, null);
        }

        private bool IsEmpty()
        {
            return root == null;
        }


        int orderCompare(Array arr1, Array arr2)// -1:<  0:=  1:>
        {
            for (int i = 0; i < arr1.Length; i++)
            {
                if ((int)arr1.GetValue(i) < (int)arr2.GetValue(i))
                    return -1;
                else if ((int)arr1.GetValue(i) > (int)arr2.GetValue(i))
                    return 1;
            }
            return 0;
        }

        private void ReplaceNode(BSTNode node, BSTNode child)
        {
            if (node.parent == null)
            {
                root = child;
            }
            else if (node.parent.left == node)
            {
                node.parent.left = child;
            }
            else
            {
                node.parent.right = child;
            }

            if (child != null)
            {
                child.parent = node.parent;
            }
        }

        private void SwapNodeData(BSTNode first, BSTNode second)
        {
            if (first == null || second == null)
                return;

            Array tempKey = first.key;
            TempList tempList = first.aStarNodes;

            first.key = second.key;
            first.aStarNodes = second.aStarNodes;

            second.key = tempKey;
            second.aStarNodes = tempList;
        }

        private bool GetColor(BSTNode node)
        {
            if (node == null)
                return Black;
            return node.color;
        }
    }
}
