#pragma once

#include "Header.h"

template <typename T>
class binary_tree {

public:

	class class_ptr {

	public:
		void find_path(int ind, string* path) {
			int two = 1; //все элементы на этом уровне
			int all = 0; //все элементы дерева до этого уровня (не включительно)
			int lvl = 0; //итоговый уровень
			//ищем ее уровень
			while (two + all < (ind + 1)) {
				all += two;
				two *= 2;
				lvl++;
			}


			while (ind > 0) {

				if (ind % 2 == 0) *path += "R";
				else *path += "L";
				//необходимый сдвиг
				if (ind % 2 == 0) --ind;

				//1
				//N - кол-во элементов правее данного элемента на этой строке
				int N = (ind - (pow(2, lvl) - 1)) / 2;
				//2
				//номер след. элемента, который ссылался на наше число
				ind -= ((N * 2) + (pow(2, lvl - 1) - N));

				lvl--;
			}

			reverse(path->begin(), path->end());
		}

		T obj; //указатель на объект
		class_ptr* left;   //указатель на левый элемент
		class_ptr* right;  //указатель на правый элемент

		class_ptr() {
			obj = nullptr;
			left = nullptr;
			right = nullptr;
		}
		class_ptr(T obj) {
			this->obj = obj;
			left = nullptr;
			right = nullptr;
		}
		~class_ptr() {
			if (left != nullptr) {
				delete left;
				left = nullptr;
			}
			if (right != nullptr) {
				right = nullptr;
				delete left;
			}
		}
	};

private:
	class_ptr* cl_ptr;
	void display_tree(class_ptr* tree, string direction) {

		cout << direction << endl << tree->obj << endl;

		if (tree->left != nullptr) {
			display_tree(tree->left, direction + "L");
		}

		if (tree->right != nullptr) {
			display_tree(tree->right, direction + "R");
		}
	}

public:

	binary_tree() { cl_ptr = nullptr; };
	void InsertAt(T obj, int index) {
		if (index == 0) {
			if (cl_ptr == nullptr) cl_ptr = new class_ptr(obj);
			cl_ptr->obj = obj;
			return;
		}

		string path;
		cl_ptr->find_path(index, &path);
		class_ptr* ptr = cl_ptr;

		for (auto it = path.begin(); it != path.end(); ++it) {

			if (*it == 'L') {
				if (ptr->left == nullptr && (it + 1) != path.end()) return;
				else if (ptr->left == nullptr && (it + 1) == path.end()) {
					ptr->left = new class_ptr(obj);

				}
				else if (ptr->left != nullptr && (it + 1) == path.end()) ptr->left->obj = obj;
				ptr = ptr->left;
			}
			else {
				if (ptr->right == nullptr && (it + 1) != path.end()) return;
				else if (ptr->right == nullptr && (it + 1) == path.end()) {
					ptr->right = new class_ptr(obj);

				}
				else if (ptr->right != nullptr && (it + 1) == path.end()) ptr->right->obj = obj;

				ptr = ptr->right;
			}
		}
	}
	void RemoveAt(int index) {
		class_ptr* ptr = cl_ptr;
		class_ptr* next = ptr;
		if (index != 0) {

			string path;
			cl_ptr->find_path(index, &path);

			//доходим до опред. элемента или останавливаем если до него нельзя дойти
			for (auto it = path.begin(); it != path.end(); ++it) {
				if (*it == 'L') {
					//если дошли до конца, а путь до элемента незакончен, то ошибка
					if (ptr->left == nullptr && (it + 1) != path.end()) return;
					//если дошли до конца, а путь до элемента незакончен, то ошибка
					else if (ptr->left == nullptr && (it + 1) == path.end()) {
						return;
					}
					//если дошли до элемента
					else if (ptr->left != nullptr && (it + 1) == path.end()) {
						next = ptr->left;
						break;
					}
					ptr = ptr->left;
				}
				else {
					//если дошли до конца, а путь до элемента незакончен, то ошибка
					if (ptr->right == nullptr && (it + 1) != path.end()) return;
					//если дошли до конца, а путь до элемента незакончен, то ошибка
					else if (ptr->right == nullptr && (it + 1) == path.end()) {
						return;
					}
					//если дошли до элемента
					else if (ptr->right != nullptr && (it + 1) == path.end()) {
						next = ptr->right;
						break;
					}

					ptr = ptr->right;
				}

			}
		}

		//если нет путей
		if (next->left == nullptr && next->right == nullptr) {
			if (ptr->left == next) ptr->left = nullptr;
			else if (ptr->right == next) ptr->right = nullptr;
			delete next;
		}
		//если есть оба путь
		else if (next->left != nullptr && next->right != nullptr) {
			class_ptr* tmp = next;
			class_ptr* next_tmp;
			while (tmp->left != nullptr || tmp->right != nullptr) {
				if (tmp->right != nullptr) {
					if (tmp->right->left == nullptr && tmp->right->right == nullptr) {
						next_tmp = tmp;
						tmp = tmp->right;
						next_tmp->right = nullptr;
						break;
					}
					tmp = tmp->right;
				}
				if (tmp->left != nullptr) {
					if (tmp->left->left == nullptr && tmp->left->right == nullptr) {
						next_tmp = tmp;
						tmp = tmp->left;
						next_tmp->left = nullptr;
						break;
					}
					tmp = tmp->left;
				}
			}
			next->obj = tmp->obj;
		}
		//если есть один путь
		else if (next->left != nullptr || next->right != nullptr) {
			if (next->left != nullptr) {
				next->obj = next->left->obj;
				next->right = next->left->right;
				next->left = next->left->left;
			}
			else if (next->right != nullptr) {
				next->obj = next->right->obj;
				next->left = next->right->left;
				next->right = next->right->right;
			}
		}
	}
	void display() {
		string tmp = "H";
		display_tree(cl_ptr, tmp);
	}
	~binary_tree() {
		if (cl_ptr != nullptr)
		{
			delete cl_ptr;
		}
	}
};