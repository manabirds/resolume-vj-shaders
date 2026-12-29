/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An architectural stage rig of symmetric blinder strobe light bars flashes blinding bursts of warm white light across the upper and lower framing.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uBarAngle",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uDotDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uStrobeDuty",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 0.45
    },
    {
      "NAME": "uAudioLow",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec2 p = uv;
  p.x = abs(p.x) - 0.4;
  float barDist = abs(p.y - 0.45) * uScale;
  
  float cellId = floor(p.x * uDotDensity);
  float cellHash = fract(sin(cellId * 12.9898) * 43758.5453);
  
  float strobe = step(1.0 - uStrobeDuty, fract(t * 3.0 + cellHash));
  float audioFlash = shapeAudio(uAudioLow) * 2.0 + shapeAudio(uAudioHigh) * 1.5;
  
  float light = smoothstep(0.08, 0.0, barDist) * (strobe + audioFlash);
  
  vec3 col = vec3(1.0, 0.95, 0.85) * light * uGlow;
  col += vec3(0.0, 0.4, 0.9) * light * 0.5;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
