#include "pch.h"

extern "C" __declspec(dllexport) int Add(int a, int b) { return a + b; }
extern "C" __declspec(dllexport) int Subtract(int a, int b) { return a - b; }
extern "C" __declspec(dllexport) int Multiply(int a, int b) { return a * b; }
extern "C" __declspec(dllexport) int Divide(int a, int b) { return b != 0 ? a / b : 0; }