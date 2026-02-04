#include <iostream>
using namespace std;

class Time {
private:
	int first;
	int second;

	// Default constructor -------------------------

public:
	Time() {
		first = 0;
		second = 0;
	}

	// Getters/Setters -----------------------------

	int getFirst() const {
		return first;
	}

	void setFirst(int value) {
		if (value >= 0) {
			first = value;
		}
		else {
			cerr << "[ERROR]:// Hours must be positive" << endl;
		}
	}

	int getSecond() const {
		return second;
	}

	void setSecond(int value) {
		if (value > 0 && value < 60) {
			second = value;
		}
		else {
			cerr << "[ERROR]:// Minutes must be from 0 to 59" << endl;
		}
	}

	// Keyboard typing ----------------------------

	void Read() {
		cout << "[HOURS_INPUT]: ";
		cin >> first;
		cout << "[MINUTES_INPUT]: ";
		cin >> second;

		// Validation -----------------------------

		if (first < 0) {
			cerr << "[ERROR]:// Hours must be positive" << endl;
			first = 0;
		}
		
		if (second < 0 || second >= 60) {
			cerr << "[ERROR]:// Minutes must be from 0 to 59" << endl;
			second = 0;
		}
	}

	// Display -----------------------------------

	void Display() const {
		cout << "[TIME]:// " << first << "h." << second << "min. < ..." << endl;
	}

	// Convertation -------------------------------

	int minutes() const {
		return first * 60 + second;
	}
};

int main() {
	Time t;

	cout << "< // ENTERING DATA FOR OBJECT [TIME] // >" << endl;
	t.Read();

	cout << endl;
	t.Display();

	cout << "[MINUTES_TOTAL]:// " << t.minutes() << " < ..." << endl;
}
