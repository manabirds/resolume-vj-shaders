/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A golden-ratio sunflower seed distribution of glowing diamond nodes spirals outward from a dark center, pulsing with harmonic wave rings.",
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
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uArmA",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uArmB",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 0.5,
      "MAX": 8.0
    },
    {
      "NAME": "uNodeSize",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.8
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = shapeAudio(uAudioLow) * 1.5;
  
  // Center clean void for logo
  float centerMask = smoothstep(uCenterGap * 0.6, uCenterGap, r);
  
  // Counter-rotating logarithmic spiral arms
  float spiral1 = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t);
  float spiral2 = cos(uArmA * theta - uArmB * log(max(r, 1e-3)) + t);
  
  float pattern = abs(spiral1 * spiral2);
  pattern = pow(pattern, 2.0 / uNodeSize) * (1.0 + audioBoost);
  
  // Diamond node modulation
  vec2 gv = fract(uv * uScale + vec2(t * 0.2)) - 0.5;
  float diamond = max(abs(gv.x) + abs(gv.y), abs(gv.x * 0.7 + gv.y * 0.7)) * 1.4;
  float nodes = smoothstep(0.4, 0.05, diamond) * pattern;
  
  vec3 iceWhite = vec3(0.9, 0.95, 1.0);
  vec3 cyan = vec3(0.0, 0.8, 1.0);
  vec3 violet = vec3(0.4, 0.1, 0.9);
  
  vec3 col = mix(violet, cyan, clamp(r * 2.0, 0.0, 1.0));
  col = mix(col, iceWhite, nodes * uGlow);
  col *= centerMask;
  
  // Tonemap & black floor
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
