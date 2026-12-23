/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic audio-reactive frequency network constellation.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uLinkDist",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uPulseSpeed",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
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
  float t = mod(TIME * uSpeed, 6.28318);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 n1 = vec2(cos(t), sin(t)) * 0.4;
  vec2 n2 = vec2(sin(t * 1.3), cos(t * 0.8)) * 0.5;
  vec2 n3 = vec2(cos(t * 0.5 + 1.0), sin(t * 1.1)) * 0.6;
  
  float d1 = length(uv - n1);
  float d2 = length(uv - n2);
  float d3 = length(uv - n3);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * smoothstep(0.05, 0.0, d1) * uGlow;
  col += vec3(1.0, 0.2, 0.8) * smoothstep(0.05, 0.0, d2) * uGlow;
  col += vec3(0.2, 1.0, 0.4) * smoothstep(0.05, 0.0, d3) * uGlow;
  
  float edge = abs(d1 - d2);
  if (edge < uLinkDist) {
    col += vec3(0.0, 0.5, 1.0) * (1.0 - edge / uLinkDist) * (0.5 + audioBoost);
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
