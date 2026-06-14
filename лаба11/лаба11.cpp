#include <string>
#include <locale>
#include <fstream>

#include "Error.h"


int main() {

	setlocale(LC_ALL, "RUS");

	FindError::FuncHandle("dop//source.txt");  // name = source
	FindError::FuncHandle("dop//qwe.h");  // type = .h
	FindError::FuncHandle("dop//qqq1.txt"); // pos > 200
	FindError::FuncHandle("dop//qqq2.txt"); // pos < 400

	return 0;
}
