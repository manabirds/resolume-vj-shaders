/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro-futuristic perspective wireframe landscape on pure pitch-black background with wide negative space for Layer 3 LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float horizonY = -0.1;
    
    if (uv.y < horizonY) {
        float t = mod(TIME * uSpeed, 8.0);
        float zDist = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * zDist, zDist - t * 2.0);
        
        float m = sin(p.x * 0.5 + t) * cos(p.y * 0.2) * uMountainHeight;
        m += abs(sin(p.x * 1.5)) * 0.3 * uMountainHeight;
        
        vec2 grid = abs(fract(p * uGridDensity * vec2(1.0, 0.5)) - 0.5) / fwidth(p * uGridDensity * vec2(1.0, 0.5));
        float lineMask = min(grid.x, grid.y);
        float gridVal = 1.0 - min(lineMask, 1.0);
        
        float audioBoost = shapeAudio(uAudioLow);
        vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.4, 0.9, 1.0), abs(uv.x));
        col = baseCol * gridVal * (0.8 + audioBoost * 1.5) * exp(-zDist * 0.1);
    } else {
        float glow = uHorizonGlow * (1.0 - smoothstep(horizonY, horizonY + 0.3, uv.y));
        col += vec3(0.0, 0.6, 1.0) * glow * (0.5 + shapeAudio(uAudioLow));
    }
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
