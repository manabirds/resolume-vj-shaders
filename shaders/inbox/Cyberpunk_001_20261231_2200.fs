/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Massive festival neon portals project volumetric light sheets outward into the festival arena.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8,
    "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0,
    "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0,
    "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.6,
    "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 st = abs(uv);
  float portal = max(st.x, st.y);
  float gate = smoothstep(0.55, 0.5, portal) - smoothstep(0.45, 0.4, portal);
  
  float volumetricSheets = sin(portal * 20.0 - t * 5.0) * 0.5 + 0.5;
  
  vec3 col = vec3(0.9, 0.1, 0.7) * gate * uGlow;
  col += vec3(0.1, 0.8, 1.0) * volumetricSheets * smoothstep(0.6, 0.0, portal);
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
