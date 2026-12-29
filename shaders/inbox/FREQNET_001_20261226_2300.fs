/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Audio-reactive frequency nodes connect via glowing analytical vectors across an absolute pitch-black field.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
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
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uLinkDist",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uPulseSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.35,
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(audioBass + uAudioLow);
  float mid = shapeAudio(audioMed + uAudioMid);
  
  vec3 col = vec3(0.0);
  const int MAX_NODES = 12;
  vec2 nodes[MAX_NODES];
  
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i) * 0.5235987;
    float rad = 0.3 + 0.15 * sin(t + fi * 2.0);
    nodes[i] = vec2(cos(fi + t * 0.5), sin(fi - t * 0.3)) * rad;
  }

  for (int i = 0; i < MAX_NODES; i++) {
    float dNode = length(uv - nodes[i]);
    col += vec3(0.2, 0.8, 1.0) * smoothstep(0.02, 0.0, dNode) * (1.0 + bass * 2.0) * uGlow;
    
    for (int j = i + 1; j < MAX_NODES; j++) {
      float dist = distance(nodes[i], nodes[j]);
      if (dist < uLinkDist) {
        vec2 pa = uv - nodes[i];
        vec2 ba = nodes[j] - nodes[i];
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float dSeg = length(pa - ba * h);
        float lineGlow = smoothstep(0.008, 0.001, dSeg) * (1.0 - dist / uLinkDist);
        
        float pulse = fract(h * 3.0 - TIME * uPulseSpeed);
        float pulseGlow = smoothstep(0.1, 0.0, abs(pulse - 0.5)) * mid;
        
        col += vec3(0.1, 0.5, 0.9) * lineGlow * uGlow + vec3(1.0) * pulseGlow * uGlow;
      }
    }
  }

  float centerMask = smoothstep(uCenterDim - 0.05, uCenterDim + 0.05, length(uv));
  col *= centerMask;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
