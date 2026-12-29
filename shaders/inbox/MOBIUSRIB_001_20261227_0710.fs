/*{
  "DESCRIPTION": "MOBIUSRIB v3 - Twisted glowing Mobius ribbon strands weaving through 3D space with depth highlights",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MOBIUSRIB", "3D", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStrands", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.32, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int strands = int(clamp(uStrands, 2.0, 9.0));
  for (int j = 0; j < 9; j++) {
    if (j >= strands) break;
    float fj = float(j);
    float off = (fj / max(1.0, float(strands - 1)) - 0.5) * 0.24;
    float dMin = 10.0;
    float depthBest = 0.0;
    float bestS = 0.0;

    for (int i = 0; i < 48; i++) {
      float s = float(i) / 48.0 * 6.2831853;
      float halfA = s * 0.5 + t * 0.55;
      float R = 0.44 + off * cos(halfA);
      float x = R * cos(s + t * 0.4) * 1.32;
      float y = R * sin(s + t * 0.4) * 0.65 + off * sin(halfA) * 1.1;
      float z = sin(s * 2.0 + t * 0.7) * 0.5 + 0.5;
      float d = length(uv - vec2(x, y));
      if (d < dMin) {
        dMin = d;
        depthBest = z;
        bestS = s;
      }
    }

    float glow = exp(-dMin * 44.0) + exp(-dMin * 11.0) * 0.28;
    col += pal(fj * 0.14 + bestS * 0.159 + t * 0.07) * glow * (0.55 + 0.65 * depthBest);
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
