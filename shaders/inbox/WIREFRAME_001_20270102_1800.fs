/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A retro-futuristic perspective wireframe landscape races toward a glowing horizon line under starry skies.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float horizonY = -0.1;
    if (uv.y < horizonY) {
        float dz = horizonY - uv.y;
        vec2 p = vec2(uv.x, 1.0) / max(dz, 0.001);
        p.y -= mod(TIME * uSpeed, 8.0);
        vec2 grid = abs(fract(p * uGridDensity * 3.0) - 0.5) / fwidth(p * uGridDensity * 3.0);
        float line = min(grid.x, grid.y);
        float mnt = sin(p.x * 1.5 + TIME) * cos(p.y * 0.2) * uMountainHeight;
        float mask = smoothstep(0.0, 1.5, abs(uv.x));
        float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        float intensity = (1.0 - min(line, 1.0)) * (1.5 / (dz + 0.5)) + mnt * 0.2;
        col = vec3(0.0, 0.85, 1.0) * intensity + vec3(0.9, 0.1, 0.8) * audioKick * 0.6;
    } else {
        float glow = uHorizonGlow / (abs(uv.y - horizonY) + 0.1);
        col = vec3(0.2, 0.6, 1.0) * glow * 0.15;
    }
    col *= smoothstep(-0.5, 0.5, uv.y - horizonY + 0.2);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
