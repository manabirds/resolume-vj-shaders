/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precise vernier chronograph scales rotate in opposing directions around a protected dark central monitoring port.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7},
    {"NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0},
    {"NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0},
    {"NAME": "uDirection", "TYPE": "bool", "DEFAULT": true},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float dir = uDirection ? 1.0 : -1.0;
  
  float rings = 0.0;
  for(int i = 0; i < 10; i++) {
    if(float(i) >= uRingCount) break;
    float radius = uCenterGap + float(i) * 0.06;
    float ringDist = abs(r - radius);
    float tick = step(0.85, cos(theta * uTickDensity + t * dir * float(i + 1)));
    rings += smoothstep(0.008, 0.001, ringDist) * tick;
  }
  
  vec3 col = vec3(0.1, 0.7, 0.9) * rings * uGlow;
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.01, r);
  col *= safeMask;
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
