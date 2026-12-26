/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A luminous perspective grid stretches across an undulating digital terrain, flanked by glowing neon mountain peaks receding into a vaporwave horizon.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float bass = shapeAudio(uAudioLow);
    
    float horizonY = 0.0;
    if (uv.y >= horizonY) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float invZ = 1.0 / max(horizonY - uv.y, 0.001);
    vec2 p = vec2(uv.x * invZ, invZ - t);
    
    float terrain = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight * (1.0 + bass * 0.5);
    vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
    float line = min(grid.x, grid.y);
    float gridMask = 1.0 - min(line, 1.0);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * gridMask * invZ * 0.15;
    col += vec3(0.9, 0.1, 0.8) * uHorizonGlow * exp(-(horizonY - uv.y) * 5.0);
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
