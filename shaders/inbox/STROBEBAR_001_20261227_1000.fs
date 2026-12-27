/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Symmetrical linear truss bars lined with discrete DMX blinder pods fire synchronized shutter bursts and crisp bilateral chase waves across pitch-black stage space.",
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
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uBarAngle",
      "TYPE": "float",
      "DEFAULT": 0.25,
      "MIN": 0.0,
      "MAX": 1.0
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
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
};

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TWO_PI;
    
    vec3 col = vec3(0.0);
    
    float lineDist = abs(uv.y - (uv.x * uBarAngle - 0.2));
    if (lineDist < 0.08) {
        float dotCoord = uv.x * uDotDensity;
        float cellId = floor(dotCoord);
        float cellHash = fract(sin(cellId * 12.9898) * 43758.5453);
        
        float chase = step(1.0 - uStrobeDuty, fract(cellHash + t * 0.5));
        float audioBoost = shapeAudio(uAudioLow) + shapeAudio(uAudioHigh);
        
        float dotShape = smoothstep(0.04, 0.01, abs(fract(dotCoord) - 0.5));
        col += vec3(1.0, 0.9, 0.8) * dotShape * chase * (1.0 + audioBoost) * uGlow;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
