/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Plasma Ball Electric Arcs",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float n = i.x + i.y * 57.0;
  return mix(mix(hash(n), hash(n + 1.0), f.x), mix(hash(n + 57.0), hash(n + 58.0), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float hReact = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + pow(clamp(audioHigh, 0.0, 1.0), 2.5) * 0.7;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);

  // Inner core electrode glow
  float core = 0.015 / (r + 0.005);
  col += vec3(0.4, 0.7, 1.0) * core;

  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float fi = float(i);
    float baseAngle = (fi / uArcCount) * 6.2831853 + sin(t * 0.5 + fi) * 0.3;
    float disp = (noise(vec2(r * 12.0 - t * 4.0, fi * 3.7)) - 0.5) * uTurbulence * (0.35 + hReact * 0.45);
    float arcAngle = baseAngle + disp;
    
    // Angular distance wrapped
    float da = abs(mod(theta - arcAngle + 3.1415926, 6.2831853) - 3.1415926);
    float arcDist = da * r;
    float spark = 0.0035 / (arcDist + 0.0018);
    
    vec3 arcCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), sin(fi * 1.5 + t) * 0.5 + 0.5);
    arcCol = mix(arcCol, vec3(1.0), 0.35 + hReact * 0.5);
    col += arcCol * spark * smoothstep(uRadius, 0.05, r);
  }

  // Outer boundary glass rim glow
  float rim = 0.006 / (abs(r - uRadius * 0.5) + 0.004);
  col += vec3(0.3, 0.5, 1.0) * rim * 0.5;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(uRadius * 0.65, uRadius * 0.4, r);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
