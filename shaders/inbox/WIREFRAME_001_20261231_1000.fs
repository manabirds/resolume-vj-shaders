/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A crisp neon perspective grid sweeps smoothly beneath flanking wireframe mountain ridges toward a glowing horizon line floating isolated against pure pitch blackness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    float horizonY = 0.0;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float d = horizonY - uv.y;
        vec2 p = vec2(uv.x, 1.0) / max(d, 0.001);
        p.y -= t * 2.0;
        
        float mountain = uMountainHeight * (sin(p.x * 2.0) * 0.5 + 0.5) * exp(-abs(uv.x) * 1.5);
        if (d > mountain * 0.2) {
            vec2 grid = abs(fract(p * uGridDensity * vec2(1.0, 0.5)) - 0.5) / fwidth(p * uGridDensity);
            float line = min(grid.x, grid.y);
            float gridFactor = 1.0 - min(line, 1.0);
            
            col = vec3(0.0, 0.8, 1.0) * gridFactor * (1.0 + bass * 1.5);
        }
    }
    
    float horizonGlow = uHorizonGlow * exp(-abs(uv.y - horizonY) * 25.0);
    col += vec3(0.5, 0.9, 1.0) * horizonGlow * (1.0 + bass);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
