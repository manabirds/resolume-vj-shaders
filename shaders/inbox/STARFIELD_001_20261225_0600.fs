/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails flying outward on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;

float hash12(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uSpread) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed * 0.1, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    const int DEPTH_LAYERS = 4;
    for (int i = 0; i < DEPTH_LAYERS; i++) {
        float id = float(i);
        float numCells = 12.0 * uDensity + id * 6.0;
        float cellTheta = floor(theta * numCells / (2.0 * PI)) * (2.0 * PI) / numCells;
        float h = hash12(vec2(cellTheta, id + 1.3));
        
        float speedMult = 1.0 + h * 3.0;
        float dist = fract(h * 10.0 + t * speedMult);
        float currentR = uSpread + dist * (0.8 - uSpread);
        
        float d = abs(r - currentR);
        float len = uTrailLength * (0.5 + h * 0.5) * (1.0 + audioBoost * 1.5);
        
        if (r >= currentR - len && r <= currentR) {
            float trailFactor = smoothstep(currentR - len, currentR, r);
            float intensity = (1.0 - dist) * trailFactor * (2.0 + audioBoost * 3.0);
            
            vec3 trailColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.2, 1.0), h);
            if (h > 0.7) trailColor = vec3(1.0);
            
            col += trailColor * intensity * (1.5 - id * 0.2);
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
