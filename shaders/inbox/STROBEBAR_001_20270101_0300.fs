/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetric architectural rig of stage blinder strobe light bars projects intense DMX-controlled dot matrices across the outer viewport.",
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
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uBarAngle",
      "TYPE": "float",
      "DEFAULT": 0.785,
      "MIN": 0.0,
      "MAX": 1.57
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
      "MIN": 0.05,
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
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bassMod = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    float highMod = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = abs(uv);
    float c = cos(uBarAngle), s = sin(uBarAngle);
    mat2 rot = mat2(c, -s, s, c);
    vec2 rp = rot * p;
    
    float cellId = floor(rp.y * uDotDensity);
    float cellHash = fract(sin(cellId * 12.9898) * 43758.5453);
    float strobeGate = step(fract(t * 2.0 + cellHash), uStrobeDuty + bassMod * 0.3);
    
    float lineDist = abs(rp.x - 0.3);
    float bar = smoothstep(0.05, 0.0, lineDist) * strobeGate * (1.0 + highMod * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.8, 0.9, 1.0) * bar * uGlow;
    col += vec3(0.1, 0.5, 1.0) * bar * 0.5;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
