/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire interference pattern on pitch black", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    float audio = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float wave1 = sin((r - t * 0.2) * uDensity * 3.14159);
    float angle = atan(uv.y, uv.x) + t * 0.1;
    float gridX = uv.x * cos(angle) - uv.y * sin(angle);
    float wave2 = cos(gridX * uDensity + uOffset * 6.2831853);
    
    float moire = wave1 * wave2;
    moire = exp(-abs(moire) * uSharpness) * (1.0 + audio * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * moire;
    col += vec3(0.8, 0.2, 1.0) * moire * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
