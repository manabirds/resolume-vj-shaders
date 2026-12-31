/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A symmetric architectural rig of stage blinder strobe light bars flashes intense dot matrices while maintaining a clear center negative space. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.05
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
      "MAX": 24.0
    },
    {
      "NAME": "uStrobeDuty",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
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
const int NUM_BARS = 8;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float t = TIME * uSpeed;
    float beatLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float beatHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < NUM_BARS; i++) {
        float fi = float(i);
        float offset = (fi / float(NUM_BARS) - 0.5) * 1.2;
        
        vec2 barP = p - vec2(0.3 + offset * 0.5, offset);
        float s = sin(uBarAngle), c = cos(uBarAngle);
        barP = mat2(c, -s, s, c) * barP;
        
        float d = abs(barP.y);
        float cellId = floor(barP.x * uDotDensity);
        float cellHash = fract(sin(cellId * 45.12 + fi * 13.5) * 43758.5453);
        
        float strobe = step(1.0 - uStrobeDuty, fract(t * 3.0 + cellHash));
        float intensity = strobe * (1.0 + beatHigh * 3.0) + beatLow;
        
        float lineMask = smoothstep(uGlow, 0.0, d) * smoothstep(0.8, 0.2, abs(barP.x));
        vec3 barColor = mix(vec3(1.0, 0.9, 0.7), vec3(0.0, 0.8, 1.0), cellHash);
        
        col += barColor * lineMask * intensity * 0.6;
    }
    
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
