/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Perspective wireframe terrain ridges flank a luminous receding canyon horizon below an expansive pitch-black upper sky reserved for crisp Layer 3 overlays.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioLow);

    float horizonY = -0.1;
    vec3 col = vec3(0.0);
    
    if (uv.y < horizonY) {
        float perspective = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * perspective, perspective - t);
        
        vec2 grid = abs(fract(p * uGridDensity * 0.5) - 0.5) / fwidth(p);
        float line = min(grid.x, grid.y);
        float wire = 1.0 - min(line, 1.0);
        
        float mountain = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight * (1.0 + audioMod);
        float terrainMask = step(uv.y, horizonY - 0.05 + mountain * 0.05);
        
        vec3 cyan = vec3(0.05, 0.82, 0.95);
        col += cyan * wire * terrainMask * perspective * 0.1;
    } else {
        float glow = smoothstep(horizonY, horizonY + 0.3, uv.y);
        col += vec3(0.05, 0.45, 0.85) * (1.0 - glow) * uHorizonGlow;
    }

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
