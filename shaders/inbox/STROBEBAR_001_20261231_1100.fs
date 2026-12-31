/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tiered architectural rows of rigid concert blinder battens span a low-angle pitch-black stage rig, snapping discrete DMX emitter cells from razor-hard blinding peaks into crisp micro-decayed afterglows across synchronized symmetrical chase banks.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 4
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 1,
      "MAX": 8
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 1.5
    },
    {
      "NAME": "uBarAngle",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": -1,
      "MAX": 1
    },
    {
      "NAME": "uDotDensity",
      "TYPE": "float",
      "DEFAULT": 16,
      "MIN": 4,
      "MAX": 32
    },
    {
      "NAME": "uStrobeDuty",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0,
      "MAX": 0.45
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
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
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float kick = shapeAudio(audioLow);
    
    uv.x = abs(uv.x);
    vec2 p = uv * uScale;
    p.y += sin(p.x * uBarAngle + t) * 0.5;
    
    float cellId = floor(p.x * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    float flash = step(1.0 - uStrobeDuty, fract(t * 2.0 + cellHash));
    flash = max(flash, kick);
    
    float bar = smoothstep(0.15, 0.0, abs(fract(p.y) - 0.5)) * flash;
    
    vec3 col = vec3(1.0, 0.95, 0.8) * bar * uGlow;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
