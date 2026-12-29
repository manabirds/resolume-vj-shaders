/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro futuristic perspective wireframe landscape", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float horizonY = -0.1;
    float t = mod(TIME * uSpeed, 8.0);
    float audioPulse = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float d = horizonY - uv.y;
        vec2 p = vec2(uv.x, 1.0) / max(d, 0.001);
        p.y -= t * 2.0;
        
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridMask = 1.0 - min(line, 1.0);
        
        float mountain = sin(p.x * 0.5 + t * 0.5) * cos(p.y * 0.1) * uMountainHeight;
        if (d < 0.2 + mountain * 0.1) {
            gridMask *= 2.0;
        }
        
        col = vec3(0.0, 0.8, 1.0) * gridMask * (1.0 + audioPulse * 1.5);
    } else {
        float glow = uHorizonGlow / (abs(uv.y - horizonY) + 0.1);
        col = vec3(0.2, 0.6, 1.0) * glow * 0.3;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
