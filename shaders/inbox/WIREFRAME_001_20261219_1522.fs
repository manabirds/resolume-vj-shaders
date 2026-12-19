/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float horizonY = -0.1;
    
    if (uv.y > horizonY) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = vec2(uv.x, 1.0) / max(horizonY - uv.y, 0.001);
    p.y -= t;
    p *= uGridDensity;
    
    vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
    float line = min(grid.x, grid.y);
    float gridFactor = 1.0 - min(line, 1.0);
    
    float mountain = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight;
    
    vec3 col = vec3(0.0);
    vec3 neonCol = vec3(1.0, 0.0, 0.8) + vec3(sin(hueShift * 6.28), 0.0, cos(hueShift * 6.28));
    
    col += neonCol * gridFactor * (1.0 / max(horizonY - uv.y, 0.1)) * (1.0 + audioBoost);
    col += vec3(0.0, 0.8, 1.0) * uHorizonGlow * smoothstep(horizonY, horizonY - 0.5, uv.y);
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
