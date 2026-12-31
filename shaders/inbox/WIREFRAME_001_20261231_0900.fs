/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Banking sharply through a steep wireframe canyon, crisp height-mapped grid ridges rush beneath an offset glowing horizon set against an expansive pitch-black sky.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float horizonY = -0.1;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float perspective = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * perspective, perspective - t);
        
        float heightMap = sin(p.x * 2.0 + t) * cos(p.y * 0.5) * uMountainHeight;
        vec2 grid = abs(fract(p * uGridDensity) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        
        float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        float lineGlow = (1.0 - min(line, 1.0)) * exp(-perspective * 0.1);
        col = vec3(0.0, 0.8, 1.0) * lineGlow * (1.0 + audioKick * 2.0);
    } else {
        float glow = exp(-(uv.y - horizonY) * 5.0) * uHorizonGlow;
        col = vec3(0.2, 0.4, 1.0) * glow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
