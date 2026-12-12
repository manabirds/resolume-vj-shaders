/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDivisions", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "rimPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float map(vec2 p, float t, float slide) {
  vec2 ap = abs(p);
  float frame = sdBox(ap - vec2(0.35 + slide * 0.12, 0.0), vec2(0.2, 0.55));
  float crossBeam = sdBox(vec2(ap.x - ap.y, ap.x + ap.y) * 0.7071, vec2(0.04, 0.7));
  float slit = abs(sin(ap.y * gateDivisions * 3.14159)) - 0.12;
  return max(min(frame, crossBeam), -slit);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0);
  float slide = sin(t) * 0.2 + beat * 0.1 + audioBass * 0.15;

  float d = map(uv, t, slide);
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    map(uv + eps.xy, t, slide) - map(uv - eps.xy, t, slide),
    map(uv + eps.yx, t, slide) - map(uv - eps.yx, t, slide),
    0.03
  ));

  vec3 lp = vec3(sin(t) * 0.8, cos(t * 0.5) * 0.6, 0.7);
  vec3 l = normalize(lp - vec3(uv, 0.0));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(l + v);

  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(n, h), 0.0), metalRoughness);
  float rim = pow(1.0 - max(dot(n, v), 0.0), rimPower);

  float edge = smoothstep(0.015, 0.0, d);
  vec3 gunmetal = vec3(0.18, 0.2, 0.22) * diff + vec3(0.8) * spec * 1.4;
  vec3 neon = accentColor.rgb * (rim * 2.2 + 0.2);
  vec3 col = (gunmetal + neon) * edge;

  float lineGlow = (0.01 / (abs(d) + 0.01)) * glowIntensity;
  col += accentColor.rgb * lineGlow * (0.8 + beat * 0.5 + audioMed * 0.4);

  float laserCenter = smoothstep(0.015, 0.0, abs(uv.x)) * (0.6 + beat * 0.8);
  col += vec3(1.0, 0.2, 0.1) * laserCenter * 1.5;
  col = col / (1.0 + col * 0.3);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
