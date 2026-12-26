/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interconnected data nodes drift slowly across a dark plane, flashing with bright signal pulses that travel along intersecting geometric edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uLinkDist",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.2,
      "MAX": 0.8
    },
    {
      "NAME": "uPulseSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 0.6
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
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  const int MAX_NODES = 12;
  vec2 nodes[MAX_NODES];
  
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float ang = t * (0.5 + 0.1 * fi) + fi * 0.5235987;
    float rad = 0.35 * uScale * (0.7 + 0.3 * sin(fi * 1.5 + t));
    nodes[i] = vec2(cos(ang), sin(ang)) * rad;
  }
  
  for (int i = 0; i < MAX_NODES; i++) {
    float dNode = length(uv - nodes[i]);
    float nodeGlow = smoothstep(0.03, 0.0, dNode) * (1.0 + audioMid * 2.0);
    col += vec3(0.0, 0.8, 1.0) * nodeGlow * uGlow;
    
    for (int j = i + 1; j < MAX_NODES; j++) {
      vec2 a = nodes[i];
      vec2 b = nodes[j];
      float lenAB = length(b - a);
      if (lenAB < uLinkDist) {
        vec2 pa = uv - a, ba = b - a;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float dSeg = length(pa - ba * h);
        float lineMask = smoothstep(0.004, 0.0, dSeg) * (1.0 - lenAB / uLinkDist);
        
        float pulse = fract(t * uPulseSpeed + float(i + j) * 0.3);
        float pulseDist = abs(h - pulse);
        float pulseGlow = smoothstep(0.08, 0.0, pulseDist) * audioLow;
        
        col += vec3(0.2, 0.5, 1.0) * lineMask * 0.6 * uGlow;
        col += vec3(1.0, 1.0, 1.0) * pulseGlow * 1.5 * uGlow;
      }
    }
  }
  
  col *= (1.0 - uCenterDim * smoothstep(0.4, 0.0, length(uv)));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
