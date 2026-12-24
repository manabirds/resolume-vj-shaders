/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines radiating from twin poles with charge pulses.",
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
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uPoleDist",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uFieldDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    // Dipole potential stream function
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    vec2 r1 = uv - p1;
    vec2 r2 = uv - p2;
    float d1 = length(r1);
    float d2 = length(r2);
    
    float stream = (r1.y / (d1 * d1)) - (r2.y / (d2 * d2));
    float linePattern = abs(fract(stream * uFieldDensity * 0.1 - t * 0.5) - 0.5);
    
    float aa = max(fwidth(stream), 1e-4);
    float flux = smoothstep(0.15, 0.0, linePattern / max(aa * uFieldDensity, 0.1));
    
    // Pulse along lines
    float pulse = sin(stream * 5.0 - t * uPulseRate) * 0.5 + 0.5;
    float audioBoost = 1.0 + shapeAudio(uAudioLow) * 2.5;
    
    float intensity = flux * (0.3 + pulse * 1.5 * audioBoost) * uGlow;
    
    vec3 col = vec3(0.0, 0.7, 1.0) * intensity;
    col += vec3(0.5, 0.1, 1.0) * flux * 0.6;
    col += vec3(1.0) * pow(pulse, 4.0) * flux * audioBoost;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
