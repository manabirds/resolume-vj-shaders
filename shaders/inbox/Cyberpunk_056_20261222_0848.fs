/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mainstage EDM Festival 3D Perspective Neon Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateSize", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.7, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

float hexDist(vec2 p) {
  p = abs(p);
  return max(p.x * 0.866025 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float zTravel = tLoop * 4.0;

  float beatPunch = pow(0.5 + 0.5 * cos(phase * TWO_PI), 5.0) * (0.2 + audioBass * 0.6);

  vec3 col = vec3(0.0);

  // Perspective Neon Gates rushing toward viewer
  for (int i = 0; i < 14; i++) {
    float fi = float(i);
    float z = mod(fi * 0.4 - zTravel, 5.6) + 0.1;
    float pScale = 1.0 / z;
    vec2 p = uv * pScale;

    float hD = abs(hexDist(p) - (gateSize + beatPunch * 0.2));
    float core = smoothstep(0.06 * pScale, 0.0, hD);
    float bloom = (0.005 * pScale) / (hD + 0.008);

    float gateZFade = smoothstep(5.6, 3.5, z) * smoothstep(0.05, 0.4, z);
    vec3 gateColor = mix(neonCyan.rgb, neonMagenta.rgb, fract(fi * 0.23 + hueShift));

    col += gateColor * (core * 2.0 + bloom) * gateZFade * glowIntensity;
  }

  // Ground / ceiling perspective neon guide rails
  vec2 absUV = abs(uv);
  float rail = smoothstep(0.008, 0.0, abs(absUV.y - absUV.x * 0.55 - 0.1));
  col += neonCyan.rgb * rail * 0.4 * smoothstep(1.0, 0.2, length(uv));

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(luma * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
