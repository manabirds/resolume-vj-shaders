/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Turbulent ionized plasma ribbons twist along conformal logarithmic spirals into a blinding vortex throat, shearing violently faster as swirling arms drain toward the abyss.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float kick = shapeAudio(uAudioLow) * 1.8 + shapeAudio(audioBass) * 1.4;

  float shear = (1.0 / max(r * 1.2, 0.15)) * (t * 0.6 + kick * 0.4);
  float spiralCoord = log(max(r, 0.001)) * uSpiral - (theta + shear) * uArms;

  float filament = 0.0;
  float amp = 0.6;
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float w = sin(spiralCoord * (1.0 + fi * 0.5) + t * 2.0);
    filament += amp * pow(1.0 - abs(w), 2.5);
    amp *= 0.55;
    spiralCoord *= 1.45;
  }

  vec3 cCyan = vec3(0.0, 0.95, 1.0);
  vec3 cViolet = vec3(0.65, 0.05, 0.95);
  vec3 cGold = vec3(1.0, 0.75, 0.2);
  vec3 plasmaCol = mix(cViolet, cCyan, sin(spiralCoord * 0.4 + t) * 0.5 + 0.5);
  plasmaCol = mix(plasmaCol, cGold, filament * 0.6);

  vec3 col = plasmaCol * filament * (1.2 + kick * 0.8);
  float eye = exp(-r * 6.0) * (1.5 + kick * 3.0);
  col += vec3(0.9, 0.95, 1.0) * eye;

  col *= uGlow;
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
