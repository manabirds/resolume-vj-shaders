/*{
  "DESCRIPTION": "RADAR v3 - Precision tactical radar sweep with phosphor decay trail, range rings, and pulsing blips",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["RADAR", "HUD", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.18, 0.52, 0.62)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float sweepAng = mod(t * 1.45, 6.2831853) - 3.1415926;
  float delta = mod(sweepAng - a + 6.2831853, 6.2831853);
  float trail = exp(-delta * 2.4) * (1.0 - smoothstep(0.05, 0.85, r));
  float beam = exp(-delta * 38.0) * (1.0 - smoothstep(0.05, 0.85, r));

  float rings = exp(-abs(fract(r * uRings) - 0.5) * 28.0) * (1.0 - smoothstep(0.0, 0.92, r)) * 0.45;
  float crossHair = (exp(-abs(uv.x) * 85.0) + exp(-abs(uv.y) * 85.0)) * (1.0 - smoothstep(0.0, 0.88, r)) * 0.3;

  float blips = 0.0;
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float bAng = fi * 1.047 + 0.4 * sin(t * 0.3 + fi);
    float bRad = 0.16 + 0.55 * fract(fi * 0.37 + 0.15);
    vec2 bp = vec2(cos(bAng), sin(bAng)) * bRad;
    float bd = length(uv - bp);
    float bDelta = mod(sweepAng - bAng + 6.2831853, 6.2831853);
    float fade = exp(-bDelta * 1.6);
    blips += (exp(-bd * 28.0) + exp(-abs(bd - 0.045) * 42.0) * 0.5) * (0.25 + 1.25 * fade);
  }

  vec3 col = pal(0.32 + r * 0.25) * (trail * 0.65 + rings + crossHair)
           + vec3(0.85, 1.0, 0.92) * (beam * 1.35 + blips);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
