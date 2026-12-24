/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field on pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGridScale",
      "TYPE": "float",
      "DEFAULT": 36.0,
      "MIN": 16.0,
      "MAX": 72.0
    },
    {
      "NAME": "uWaveFreq",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDotContrast",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioLow",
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
const float PI = 3.14159265;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 gridUV = uv * uGridScale;
    vec2 cellId = floor(gridUV);
    vec2 cellF = fract(gridUV) - 0.5;
    
    float distFromCenter = length(cellId / uGridScale);
    float wave = sin(distFromCenter * uWaveFreq * 10.0 - tCircle.x * 6.28);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float amp = clamp((wave * 0.5 + 0.5) * (1.0 + audioBoost * 1.5), 0.0, 1.0);
    
    float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    float distToDot = length(cellF);
    float dotSdf = smoothstep(dotRadius, dotRadius - 0.08, distToDot);
    
    vec3 col = vec3(0.0);
    vec3 normalCol = vec3(0.0, 0.8, 1.0);
    vec3 peakCol = vec3(1.0, 0.1, 0.8);
    
    vec3 baseColor = mix(normalCol, peakCol, amp);
    col = baseColor * dotSdf * (amp * 1.5 + 0.3);
    
    col = col / (col + vec3(1.0));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
