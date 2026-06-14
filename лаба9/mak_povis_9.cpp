#include "Header.h"
#include "binary_tree.cpp"

using namespace std;
template <typename T>
bool fmore(T* obj1, T* obj2) {
	return obj1->experience > obj2->experience;
}

template <typename T>
bool fless(T* obj1, T* obj2) {
	return obj1->experience <= obj2->experience;
}

int main() {
	setlocale(LC_ALL, "RUS");

	cout << "шаблонные функции для сравнения различных объектов класса" << endl;

	Employee* a = new Employee("qwe", "asd", "zxc", 1, 2);
	Employee* b = new Employee("rty", "fgh", "vbn", 3, 4);
	Employee* c = new Employee("uio", "jkl", "m,.", 5, 6);

	cout << "a <= b = " << fless(a, b) << endl;
	cout << "b <= a = " << fless(b, a) << endl;
	cout << "b <= c = " << fless(b, c) << endl;
	cout << "c <= b = " << fless(c, b) << endl;

	cout << "c > b = " << fmore(c, b) << endl;
	cout << "a > c = " << fmore(a, c) << endl;
	cout << "b > a = " << fmore(b, a) << endl;
	cout << "a > b = " << fmore(a, b) << endl << endl << endl;

	cout << "для объектов фундаментального типа (int)" << endl;
	binary_tree<int>* q1 = new binary_tree<int>;
	q1->InsertAt(2, 0);
	q1->InsertAt(8, 1);
	q1->InsertAt(7, 2);
	q1->InsertAt(8, 4);
	q1->display();
	cout  << endl << endl;

	cout << "для объектов фундаментального типа (char*)" << endl;
	binary_tree<char*>* q2 = new binary_tree<char*>;
	q2->InsertAt(new char[10]{ "qwe" }, 0);
	q2->InsertAt(new char[10]{ "asd" }, 2);
	q2->InsertAt(new char[10]{ "zxc" }, 5);
	q2->InsertAt(new char[10]{ "rty" }, 6);
	q2->display();
	cout << endl << endl;

	cout << "для объектов производного типа" << endl;
	binary_tree<Employee*>* q3 = new binary_tree<Employee*>;
	q3->InsertAt(a, 0);
	q3->InsertAt(b, 2);
	q3->InsertAt(c, 5);
	q3->display();
	
	return 0;
}
