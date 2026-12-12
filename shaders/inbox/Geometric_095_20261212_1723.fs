/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "rimColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.7, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  float aMod = abs(mod(a + sin(t) * 0.3, sector) - 0.5 * sector);
  vec2 p = vec2(cos(aMod), sin(aMod)) * r;

  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.15 + audioBass * 0.4);
  float wave = 0.0;
  for(float i = 1.0; i <= 6.0; i += 1.0) {
    if (i > rings) break;
    float rad = i * 0.11 + beatPulse * 0.04;
    float d = abs(length(p - vec2(rad * 0.5, 0.0)) - rad * 0.5);
    float d2 = abs(r - rad);
    float line = min(d, d2);
    float pulseMod = sin(t + i * 1.047) * 0.5 + 0.5;
    wave += (lineWidth / (line + 0.003)) * (0.6 + pulseMod * 0.5);
  }

  vec3 colGrad = mix(coreColor.rgb, rimColor.rgb, smoothstep(0.05, 0.6, r));
  vec3 col = colGrad * wave * glowIntensity;

  // Hue shift
  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift + r * 0.5));
  col = mix(col, col * hCol * 1.5, 0.5);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
