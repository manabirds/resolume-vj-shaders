/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["WIREFRAME"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A retro-futuristic perspective grid and wireframe mountain range rush forward beneath a glowing horizon.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioBoost = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    float horizonY = 0.0;
    
    if(uv.y < horizonY) {
        float dz = horizonY - uv.y;
        vec2 p = vec2(uv.x, 1.0) / max(dz, 0.001);
        p.y -= t * 4.0;
        
        vec2 grid = abs(fract(p * uGridDensity * 2.0) - 0.5) / fwidth(p * uGridDensity * 2.0);
        float line = min(grid.x, grid.y);
        float gridMask = 1.0 - min(line, 1.0);
        
        float mtn = sin(p.x * 2.0) * cos(p.x * 0.5) * uMountainHeight;
        float mtnMask = step(dz, 0.5 + mtn * 0.2);
        
        col = vec3(0.0, 0.8, 1.0) * gridMask * (dz * 2.0) + vec3(1.0, 0.2, 0.8) * mtnMask * 0.5;
    } else {
        float glow = uHorizonGlow * exp(-uv.y * 5.0) * (1.0 + 2.0 * audioBoost);
        col = vec3(0.4, 0.1, 0.8) * glow;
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
