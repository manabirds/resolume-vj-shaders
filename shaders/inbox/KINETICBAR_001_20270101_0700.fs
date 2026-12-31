/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A synchronized kinetic stage lighting rig of glowing dual-ended bars tilts and pivots around the display edges, leaving the center clear.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.3,
      "MAX": 1.4
    },
    {
      "NAME": "uStrobe",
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
  vec2 p = vec2(abs(uv.x), uv.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  int activeCount = int(uBarCount);
  
  for (int i = 0; i < 12; i++) {
    if (i >= activeCount) continue;
    float fi = float(i);
    float phase = t + fi * 0.5 * uSpread;
    float angle = sin(phase) * 0.785 + fi * 0.261;
    vec2 dir = vec2(cos(angle), sin(angle));
    
    vec2 center = vec2(0.45 * uSpread * cos(fi * 1.5 + t * 0.3), 0.35 * sin(fi * 1.2 - t * 0.2));
    vec2 pa = p - center - dir * 0.4;
    vec2 ba = dir * 0.8;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    float d = length(pa - ba * h);
    
    float strobeGate = step(0.5, sin(t * 10.0 + fi * 3.0) * uStrobe + (1.0 - uStrobe));
    float intensity = (0.015 / (d + 0.005)) * (0.5 + 0.5 * flash) * strobeGate;
    
    vec3 barCol = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.6, 0.1), fract(fi * 0.3 + t * 0.1));
    col += barCol * intensity;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
