/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails flying outward from a central safe zone on pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uTrailLength",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 1.2
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.15,
      "MIN": 0.02,
      "MAX": 0.5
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

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    if (r > uSpread) {
        float angleId = floor(theta * (12.0 * uDensity)) / (12.0 * uDensity);
        float randOffset = hash(vec2(angleId, 1.5));
        
        float speedFactor = 1.5 + randOffset * 2.0;
        float starDist = fract((r / uTrailLength) - t * speedFactor);
        
        float trailMask = smoothstep(0.0, 0.8, starDist) * (1.0 - starDist);
        trailMask *= smoothstep(uSpread, uSpread + 0.1, r);
        
        vec3 starColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), randOffset);
        starColor += vec3(1.0, 1.0, 1.0) * (1.0 - starDist) * 0.5;
        
        col += starColor * trailMask * (1.0 + audioBoost * 2.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
