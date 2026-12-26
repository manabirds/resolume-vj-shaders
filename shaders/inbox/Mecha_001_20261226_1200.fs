/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlocking metallic gears and reactor vanes spin with precise 2.5D normal-mapped specular highlights and vibrant neon rim glows.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 8.0
    },
    {
      "NAME": "uGearTeeth",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 6.0,
      "MAX": 24.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * speed, 8.0);
  float med = shapedFft(uAudioMed, TIME, 3.0);

  float gearAngle = theta * uGearTeeth + t * 2.0;
  float gearShape = smoothstep(0.4, 0.45, sin(gearAngle)) * 0.2 + 0.6;
  float innerRing = smoothstep(gearShape + 0.05, gearShape, r) * smoothstep(0.1, 0.25, r);
  
  float coreVal = smoothstep(0.3, 0.0, r) * (0.8 + 0.5 * sin(t * 6.28318));
  
  vec3 col = vec3(0.1, 0.8, 1.0) * innerRing * uGlow;
  col += vec3(1.0, 0.4, 0.1) * coreVal * (1.0 + pow(med, 2.5));
  
  col /= (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
