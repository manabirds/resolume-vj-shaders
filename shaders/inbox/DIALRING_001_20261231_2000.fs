/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic glowing HUD chronograph rings frame an open central logo safe zone with precise tick marks and rotating scale increments.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uRingCount",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uTickDensity",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 8.0,
      "MAX": 64.0
    },
    {
      "NAME": "uDirection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816 * uDirection;
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float treble = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 8; i++) {
    if (float(i) >= uRingCount) break;
    float fi = float(i);
    float radius = uCenterGap + 0.08 + fi * 0.07;
    float ringDist = abs(r - radius);
    float arc = step(0.0, sin(theta * 3.0 + t * (1.0 + fi * 0.3)));
    float ticks = step(0.85, abs(sin(theta * uTickDensity + t * 2.0)));
    
    float intensity = (0.01 / (ringDist + 0.002)) * (arc * 0.7 + ticks * 0.5);
    vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.9, 1.0), fi / uRingCount);
    col += ringCol * intensity * uGlow * (1.0 + bass * 1.5);
  }
  
  float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, l);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
