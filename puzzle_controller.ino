const byte greenLed = 8;
const byte redLed = 9;

void setup() {
  Serial.begin(9600);
  Serial.setTimeout(50);

  pinMode(greenLed, OUTPUT);
  pinMode(redLed, OUTPUT);

  digitalWrite(greenLed, LOW);
  digitalWrite(redLed, LOW);
}

void loop() {
  if (Serial.available() > 0) {
    String command = Serial.readStringUntil('\n');
    command.trim();

    if (command == "CORRECT") {
      digitalWrite(greenLed, HIGH);
      digitalWrite(redLed, LOW);
    }
    else if (command == "INCORRECT") {
      digitalWrite(greenLed, LOW);
      digitalWrite(redLed, HIGH);
    }
    else if (command == "WAIT") {
      digitalWrite(greenLed, LOW);
      digitalWrite(redLed, LOW);
    }
  }
}
