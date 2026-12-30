/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A retro-futuristic landscape of wireframe peaks rushes beneath an oblique camera toward a razor-sharp horizon line glowing softly against the void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float horizonY = 0.0;
    vec3 col = vec3(0.0);
    if (uv.y < horizonY) {
        float z = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * z, z - t);
        p.y -= t;
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float gridMask = 1.0 - min(line, 1.0);
        float mount = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight;
        float heightFade = smoothstep(0.0, 20.0, z);
        col = vec3(0.0, 0.8, 1.0) * gridMask * (2.0 / (z * 0.2 + 1.0)) * uHorizonGlow;
    } else {
        float glow = uHorizonGlow * exp(-abs(uv.y - horizonY) * 15.0);
        col = vec3(0.8, 0.2, 1.0) * glow;
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
