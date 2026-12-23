/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro-futuristic perspective wireframe landscape with mountains", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audio = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    float horizonY = -0.2;
    
    if (uv.y < horizonY) {
        float invY = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * invY, invY - t);
        
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        
        float mtn = sin(p.x * 2.0) * cos(p.y * 0.5) * uMountainHeight;
        if (invY < 5.0 + mtn * 2.0) {
            col = vec3(0.0, 0.8, 1.0) * (1.0 - min(line, 1.0)) * (1.0 + audio * 2.0);
        }
    } else {
        float glow = (1.0 - abs(uv.y - horizonY) * 5.0) * uHorizonGlow;
        col = vec3(1.0, 0.2, 0.8) * max(glow, 0.0) * (1.0 + audio);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
