/*{
  "DESCRIPTION": "CIRCUIT v3 - Procedural PCB cyber circuit traces with traveling data packets and glowing solder nodes",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CIRCUIT", "Tech", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.64)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale + vec2(t * 0.28, t * 0.14);

  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  float rnd = hash21(id);

  float dTrace = 10.0;
  if (rnd < 0.35) {
    dTrace = min(abs(f.x), abs(f.y));
  } else if (rnd < 0.7) {
    float s = rnd < 0.52 ? 1.0 : -1.0;
    dTrace = abs(f.x - s * f.y) * 0.7071;
  } else {
    dTrace = abs(f.y);
  }

  float wire = exp(-dTrace * 26.0);
  float glow = exp(-dTrace * 7.5) * 0.24;
  float node = exp(-length(f) * 14.0) * smoothstep(0.45, 0.85, hash21(id + 7.3));

  float packetPos = fract(t * (0.6 + rnd * 0.8) + rnd * 5.0);
  float along = fract((f.x + f.y) * 0.5 + 0.5);
  float packet = exp(-abs(along - packetPos) * 16.0) * wire * 2.1;

  vec3 col = pal(0.5 + rnd * 0.25 + t * 0.05) * (wire * 0.75 + glow)
           + pal(0.12 + rnd * 0.4 + t * 0.1) * (packet + node * 1.15);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
