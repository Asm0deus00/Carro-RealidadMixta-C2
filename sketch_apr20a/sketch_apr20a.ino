// ===================== PINS =====================
int ENA = 5;
int ENB = 6;
int IN1 = 8;
int IN2 = 9;
int IN3 = 10;
int IN4 = 11;
int trig = 2;
int echo = 3;

// ===================== SETTINGS =====================
int speedMotor = 200;
int distanceThreshold = 20; // cm

// ===================== STATE =====================
// Mode: 0 = Auto, 1 = RC
int mode = 0;

// ===================== SETUP =====================
void setup() {
  pinMode(ENA, OUTPUT);
  pinMode(ENB, OUTPUT);
  pinMode(IN1, OUTPUT);
  pinMode(IN2, OUTPUT);
  pinMode(IN3, OUTPUT);
  pinMode(IN4, OUTPUT);
  pinMode(trig, OUTPUT);
  pinMode(echo, INPUT);
  Serial.begin(9600);
  Serial.println("MODE:AUTO");
}

// ===================== SENSOR =====================
long readDistance() {
  digitalWrite(trig, LOW);
  delayMicroseconds(2);
  digitalWrite(trig, HIGH);
  delayMicroseconds(10);
  digitalWrite(trig, LOW);
  long duration = pulseIn(echo, HIGH, 30000);
  if (duration == 0) return -1;
  return duration * 0.034 / 2;
}

// ===================== MOTOR CONTROL =====================
void forward() {
  digitalWrite(IN1, HIGH); digitalWrite(IN2, LOW);
  digitalWrite(IN3, HIGH); digitalWrite(IN4, LOW);
  analogWrite(ENA, speedMotor);
  analogWrite(ENB, speedMotor);
}

void backward() {
  digitalWrite(IN1, LOW); digitalWrite(IN2, HIGH);
  digitalWrite(IN3, LOW); digitalWrite(IN4, HIGH);
  analogWrite(ENA, speedMotor);
  analogWrite(ENB, speedMotor);
}

void turnLeft() {
  digitalWrite(IN1, LOW);  digitalWrite(IN2, HIGH);
  digitalWrite(IN3, HIGH); digitalWrite(IN4, LOW);
  analogWrite(ENA, speedMotor);
  analogWrite(ENB, speedMotor);
}

void turnRight() {
  digitalWrite(IN1, HIGH); digitalWrite(IN2, LOW);
  digitalWrite(IN3, LOW);  digitalWrite(IN4, HIGH);
  analogWrite(ENA, speedMotor);
  analogWrite(ENB, speedMotor);
}

void stopMotors() {
  analogWrite(ENA, 0);
  analogWrite(ENB, 0);
}

// ===================== SERIAL =====================
void handleSerial() {
  if (Serial.available() > 0) {
    String cmd = Serial.readStringUntil('\n');
    cmd.trim();

    if (cmd == "AUTO") {
      mode = 0;
      stopMotors();
      Serial.println("MODE:AUTO");
    } else if (cmd == "RC") {
      mode = 1;
      stopMotors();
      Serial.println("MODE:RC");
    } else if (mode == 1) {
      if      (cmd == "F") { forward();   Serial.println("CMD:FORWARD"); }
      else if (cmd == "B") { backward();  Serial.println("CMD:BACKWARD"); }
      else if (cmd == "L") { turnLeft();  Serial.println("CMD:LEFT"); }
      else if (cmd == "R") { turnRight(); Serial.println("CMD:RIGHT"); }
      else if (cmd == "S") { stopMotors(); Serial.println("CMD:STOP"); }
    }
  }
}

// ===================== LOOP =====================
void loop() {
  handleSerial();

  if (mode == 0) {
    // AUTO MODE
    long d = readDistance();
    Serial.println(d);
    if (d <= 0) {
      forward();
    } else if (d < distanceThreshold) {
      stopMotors();
    } else {
      forward();
    }
    delay(50);
  }
}
