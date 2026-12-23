/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro-futuristic perspective wireframe landscape and grid for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float horizonY = -0.1;
    
    if (uv.y < horizonY) {
        float perspective = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * perspective, perspective - t);
        
        p.y += t;
        float mountain = (sin(p.x * 2.0) * cos(p.x * 1.5) * 0.5 + 0.5) * uMountainHeight;
        
        vec2 grid = abs(fract(p * uGridDensity) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridVal = 1.0 - min(line, 1.0);
        
        gridVal *= smoothstep(0.0, 15.0, perspective);
        
        vec3 gridCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.8), abs(uv.x));
        col += gridCol * gridVal * (1.0 + audioL * 2.0);
    }
    
    // Horizon glow
    float hGlow = uHorizonGlow / (abs(uv.y - horizonY) + 0.02);
    col += vec3(1.0, 0.4, 0.8) * hGlow * 0.15;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
