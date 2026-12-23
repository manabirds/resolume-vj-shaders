/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "CHLADNI", "Overlay" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    uv *= uScale * 3.14159265;
    float audio = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float n = uModeN + sin(t) * 0.5;
    float m = uModeM + cos(t) * 0.5;
    
    float f = sin(n * uv.x) * sin(m * uv.y) + sin(m * uv.x) * sin(n * uv.y);
    vec2 grad = vec2(
        n * cos(n * uv.x) * sin(m * uv.y) + m * cos(m * uv.x) * sin(n * uv.y),
        m * sin(n * uv.x) * cos(m * uv.y) + n * sin(m * uv.x) * cos(n * uv.y)
    );
    
    float d = abs(f) / max(length(grad), 0.0001);
    float line = smoothstep(uLineWidth + audio * 0.05, 0.0, d);
    
    vec3 col = vec3(0.0);
    col += vec3(0.2, 0.9, 1.0) * line * 1.5;
    col += vec3(0.8, 0.2, 1.0) * line * line * 0.8;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
