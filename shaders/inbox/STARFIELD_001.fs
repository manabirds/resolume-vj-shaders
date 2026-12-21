/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Comet Warp Trails with Center Safe Zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash1(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float kick = shapeAudio(uAudioLow);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    
    vec3 col = vec3(0.0);
    
    for (int l = 0; l < 4; l++) {
        float fl = float(l);
        float sectors = floor((24.0 + fl * 12.0) * uDensity);
        float secA = 6.2831853 / sectors;
        
        float secID = floor(a / secA);
        float localA = mod(a, secA) - secA * 0.5;
        
        float h = hash1(secID * 12.34 + fl * 56.78);
        float zProgress = fract(loopT * (1.0 + fl * 0.35) + h);
        
        float headR = uSpread + zProgress * 0.85 + kick * 0.1;
        float tailR = max(uSpread, headR - uTrailLength * zProgress);
        
        if (r >= tailR && r <= headR) {
            float trailFrac = (r - tailR) / max(headR - tailR, 1e-4);
            float arcDist = abs(localA) * r;
            float line = 1.0 - smoothstep(0.0, max(fwidth(arcDist) * 1.5, 0.002), arcDist);
            
            vec3 tCol = mix(vec3(0.1, 0.4, 1.0), vec3(0.8, 0.95, 1.0), trailFrac);
            col += tCol * line * pow(trailFrac, 2.0) * (1.2 + kick * 1.2);
        }
    }
    
    float centerMask = smoothstep(uSpread * 0.7, uSpread, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
