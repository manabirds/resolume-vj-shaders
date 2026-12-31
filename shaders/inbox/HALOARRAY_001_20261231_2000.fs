/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A vertical stack of motorized LED kinetic halo rings pulses with individual DMX segment brightness levels on a pure pitch-black background. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.06
    },
    {
      "NAME": "uTiltAmp",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uSegCount",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uChaseSpeed",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.0,
      "MAX": 6.0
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
const int NUM_RINGS = 7;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float beat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - float(NUM_RINGS / 2);
        float yCenter = fi * 0.18 + sin(t * 0.5 + fi) * uTiltAmp * 0.2;
        float xRadius = 0.6 * uScale;
        float yRadius = 0.15 * uScale * (1.0 + sin(t + fi) * uTiltAmp);
        
        vec2 center = vec2(0.0, yCenter);
        vec2 p = uv - center;
        
        float ellipse = (p.x * p.x) / (xRadius * xRadius) + (p.y * p.y) / (yRadius * yRadius);
        float d = abs(sqrt(ellipse) - 1.0);
        
        float angle = atan(p.y, p.x);
        float segId = floor((angle / 6.2831853 + 0.5) * uSegCount);
        float segHash = fract(sin(segId * 12.9898 + fi * 78.233) * 43758.5453);
        
        float chase = step(0.5, sin(t * uChaseSpeed + segId * 0.5 + fi));
        float intensity = (segHash * 0.5 + 0.5) * (chase + 0.2) + beat;
        
        float lineMask = smoothstep(uGlow, 0.0, d);
        vec3 ringColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), segHash);
        
        col += ringColor * lineMask * intensity * (1.0 / (abs(fi) + 1.0));
    }
    
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
