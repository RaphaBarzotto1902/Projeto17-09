using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto
{
    public class TreeNode<T>
    {
        //o atributo data do tipo generic T armazenara o valor de fato
        public T Data { get; set; }

        //o atrivuto Parent será a referencia ao nó Pai da árvore
        public TreeNode<T> Parent { get; set; }

        //o atributo Children é uma lista dos nós filhos tambem do tipo T Generic
        public List<TreeNode<T>> Children { get; set; }

        public int GetHeight()
        {
            int height = 1;
            TreeNode<T> current = this;
            while (current.Parent != null)
            {
                height++;
                current = current.Parent;
            }

            return height;
        }
    }
}