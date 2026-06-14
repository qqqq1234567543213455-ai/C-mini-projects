#include <iostream>
using namespace std;

namespace MyException {

    class CMyException {
    public:
        int NumbError = 0;
        string NameFunc;
        CMyException(string NameFunc, int numb_error) {
            this->NameFunc = NameFunc;
            NumbError = numb_error;
        }

        virtual void GetError() {

            cout << "Func - " << NameFunc << endl;

            switch (NumbError) {

            case 0:
                Get_Name_Error();
                break;
            case 1:
                Get_Position_Error();
                break;
            }
        }

        void Get_Name_Error() {
            cout << "Error type - h" << endl;
        }

        void Get_Position_Error() {
            cout << "Error position - pos < 20" << endl;
        }

        ~CMyException() { };

    };


    class CMyException1 : public CMyException {

    public:

        CMyException1(string NameFunc) : CMyException(NameFunc, 0) {

        }

        virtual void GetError() {
            cout << "Func - " << NameFunc << endl;
            Get_Name_Error();
        }


        void Get_Name_Error() {
            cout << "Name file error - source" << endl;
        }

        ~CMyException1() { };

    };



    class CMyException2 : public CMyException {

    public:

        CMyException2(string NameFunc) : CMyException(NameFunc, 0) {

        }

        virtual void GetError() {
            cout << "Func - " << NameFunc << endl;
            Get_Position_Error();
        }

        void Get_Position_Error() {
            cout << "Error position - pos > 200" << endl;
        }


        ~CMyException2() { };

    };
}
