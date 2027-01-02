/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["STARFIELD"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails streak outward at high velocity from a protected central area into the black void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if(r < uSpread) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 4; i++) {
        float id = float(i);
        float hash = fract(sin(theta * (5.0 + id * 3.0) + id * 43.1) * 43758.5453);
        float speedFactor = 1.0 + hash * 2.0;
        float pos = fract(t * speedFactor + hash);
        float trailDist = abs(r - (uSpread + pos * (0.8 - uSpread)));
        
        float streak = smoothstep(uTrailLength, 0.0, trailDist) * hash;
        vec3 trailCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), hash);
        col += trailCol * streak * (1.0 + 2.0 * audioBoost);
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
