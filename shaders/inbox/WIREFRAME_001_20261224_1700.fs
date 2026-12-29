/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Retro wireframe landscape", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float horizonY = -0.1;
    vec3 col = vec3(0.0);
    if (uv.y < horizonY) {
        float pY = 1.0 / max(horizonY - uv.y, 0.001);
        float pX = uv.x * pY;
        float z = pY - mod(TIME * uSpeed * 2.0, 10.0);
        vec2 grid = fract(vec2(pX * uGridDensity, z * uGridDensity * 0.5));
        float line = step(0.85, max(grid.x, grid.y));
        float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        col = vec3(0.0, 0.8, 1.0) * line * (1.5 + audioBoost);
    } else {
        float glow = uHorizonGlow * exp(-abs(uv.y - horizonY) * 10.0);
        col = vec3(0.0, 0.4, 0.8) * glow;
    }
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.08, 0.02, abs(uv.y - horizonY) * 0.1);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
