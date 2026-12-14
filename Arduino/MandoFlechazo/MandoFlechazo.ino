// Mando de FLECHAZO: 4 botones y un joystick analógico.
//
// CONEXIONES (si las vuestras son otras, cambiad solo los números de abajo)
//   Botón 1 ........ pin 2  y GND
//   Botón 2 ........ pin 3  y GND
//   Botón 3 ........ pin 4  y GND
//   Botón 4 ........ pin 5  y GND
//   Joystick VRx ... A0
//   Joystick VRy ... A1
//   Joystick SW .... pin 6  (pulsar la palanca: pausa / volver)
//   Joystick +5V ... 5V
//   Joystick GND ... GND
//
// Los botones van sin resistencia: se usa la interna del Arduino (INPUT_PULLUP),
// así que el pin lee LOW cuando el botón está pulsado.
//
// MENSAJES QUE SE MANDAN POR USB, uno por línea
//   BTN,1 ... BTN,4   botón pulsado (una sola vez por pulsación)
//   BTN,5             palanca del joystick pulsada
//   JOY,x,y           posición del joystick, de 0 a 1023 en cada eje

const byte PIN_BOTON[5] = {2, 3, 4, 5, 6};
const byte PIN_X = A0;
const byte PIN_Y = A1;

const unsigned long REBOTE_MS = 20;        // tiempo que se ignora un botón tras cambiar
const unsigned long CADA_JOYSTICK_MS = 10; // como mucho 100 lecturas por segundo
const unsigned long REPETIR_MS = 200;      // aunque no se mueva, se repite para que Unity sepa que sigue ahí
const int CAMBIO_MINIMO = 12;              // por debajo de esto es ruido del potenciómetro

bool pulsado[5];
unsigned long ultimoCambio[5];

int xEnviada = -100;
int yEnviada = -100;
unsigned long ultimaLectura = 0;
unsigned long ultimoEnvio = 0;

void setup() {
  Serial.begin(115200);
  for (byte i = 0; i < 5; i++) {
    pinMode(PIN_BOTON[i], INPUT_PULLUP);
  }
}

void loop() {
  leerBotones();
  leerJoystick();
}

// El aviso sale en cuanto se detecta la pulsación: el filtro del rebote actúa después,
// así no añade retraso, que en un juego de ritmo se nota.
void leerBotones() {
  unsigned long ahora = millis();
  for (byte i = 0; i < 5; i++) {
    bool abajo = digitalRead(PIN_BOTON[i]) == LOW;
    if (abajo != pulsado[i] && ahora - ultimoCambio[i] >= REBOTE_MS) {
      pulsado[i] = abajo;
      ultimoCambio[i] = ahora;
      if (abajo) {
        Serial.print("BTN,");
        Serial.println(i + 1);
      }
    }
  }
}

void leerJoystick() {
  unsigned long ahora = millis();
  if (ahora - ultimaLectura < CADA_JOYSTICK_MS) return;
  ultimaLectura = ahora;

  int x = analogRead(PIN_X);
  int y = analogRead(PIN_Y);
  bool seHaMovido = abs(x - xEnviada) >= CAMBIO_MINIMO || abs(y - yEnviada) >= CAMBIO_MINIMO;

  if (seHaMovido || ahora - ultimoEnvio >= REPETIR_MS) {
    Serial.print("JOY,");
    Serial.print(x);
    Serial.print(",");
    Serial.println(y);
    xEnviada = x;
    yEnviada = y;
    ultimoEnvio = ahora;
  }
}
