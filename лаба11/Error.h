#pragma once

#include <string>
#include <fstream>
using namespace std;
#include "class.cpp"


namespace MYFUNC {

	ifstream* FUNC1(string path) {

		ifstream* FILE = new ifstream(path);
		if (!FILE->is_open()) {
			abort();
		}

		int index1 = path.find_last_of("//") + 1;
		
		int index2 = path.find_last_of(".");

		if (path.substr(index1, index2 - index1) == "source") {
			string tmp = __FUNCTION__;
			throw(MyException::CMyException1(tmp));
		}

		if (path.substr(index2 + 1) == "h") {
			string tmp = __FUNCTION__;
			throw(MyException::CMyException(tmp, 0));
		}

		return FILE;
	}



	void FUNC2(ifstream* file, string& buffer) {

		char symbol;
		int pos = 0;

		while (file->get(symbol)) {
			buffer += symbol;

			pos = file->tellg();

			if (pos > 200) {
				string tmp = __FUNCTION__;
				throw(MyException::CMyException2(tmp));
			}
		}
		
		file->clear();
		file->seekg(pos);
	}


	void FUNC3(ifstream* file) {

		int pos = file->tellg();

		if (pos < 20) {
			string tmp = __FUNCTION__;
			throw(MyException::CMyException(tmp, 1));
		}
		file->close();
	}
}

namespace FindError {
	void FuncHandle(string name) {
		try {
			ifstream* f = MYFUNC::FUNC1(name);
			string str;
			MYFUNC::FUNC2(f, str);
			MYFUNC::FUNC3(f);

			cout << name << " - no error" << endl;
		}
		catch (MyException::CMyException& error) {
			error.GetError();
			cout << endl;
		}

	}
}
