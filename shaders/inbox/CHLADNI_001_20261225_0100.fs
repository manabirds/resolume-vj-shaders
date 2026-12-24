/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments for high-contrast LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    uv *= uScale * 3.14159;
    float n = floor(uModeN) + sin(t) * 0.5;
    float m = floor(uModeM) + cos(t) * 0.5;
    
    float a = 1.0;
    float b = 1.0;
    float f = a * sin(n * uv.x) * sin(m * uv.y) + b * sin(m * uv.x) * sin(n * uv.y);
    
    vec2 grad = vec2(
        a * n * cos(n * uv.x) * sin(m * uv.y) + b * m * cos(m * uv.x) * sin(n * uv.y),
        a * m * sin(n * uv.x) * cos(m * uv.y) + b * n * sin(m * uv.x) * cos(n * uv.y)
    );
    
    float gradLen = max(length(grad), 0.0001);
    float d = abs(f) / gradLen;
    
    float kick = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    float line = smoothstep(uLineWidth + kick * 0.02, 0.0, d);
    
    vec3 col = vec3(0.1, 0.6, 1.0) * line * (1.5 + kick);
    col += vec3(0.8, 0.2, 0.9) * line * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
