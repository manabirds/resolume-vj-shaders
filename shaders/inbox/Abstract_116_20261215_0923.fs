/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.3 + audioBass * 0.35;
  vec2 p = uv * (warpScale + beat * 0.4);

  // Domain warped plasma vortex
  float ang = atan(p.y, p.x);
  float rad = length(p);
  p += vec2(sin(ang * 2.0 + tCirc.x * 2.0), cos(ang * 2.0 + tCirc.y * 2.0)) * 0.35;

  float v1 = sin(p.x * 3.0 + tCirc.x * 1.5);
  float v2 = sin(p.y * 3.0 + tCirc.y * 1.5);
  float v3 = sin(p.x * 2.5 + p.y * 2.5 + tCirc.x + tCirc.y);
  float plasma = sin(v1 + v2 + v3 + rad * 3.0);

  // Layered secondary turbulence
  vec2 q = p * 1.8 + vec2(v2, v1) * 0.5;
  float turb = cos(q.x * 2.0 - tCirc.y * 2.0) * sin(q.y * 2.0 + tCirc.x * 2.0);
  float combined = mix(plasma, turb, 0.45);

  // Rich color mapping (Aurora / Neon fluid palette)
  float hue = fract(hueShift + combined * 0.35 + rad * 0.15 + t / 6.2831853 * 0.25);
  vec3 col = hsv2rgb(vec3(hue, 0.9, 0.95));
  col = pow(col, vec3(contrastBoost));

  // Edge vignettes and bright luminous plasma bands
  float bands = smoothstep(0.0, 0.6, abs(combined));
  col *= (0.4 + 0.8 * bands) * glowIntensity;
  col += vec3(0.15, 0.05, 0.25) * (1.0 - smoothstep(0.0, 1.4, rad));

  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
