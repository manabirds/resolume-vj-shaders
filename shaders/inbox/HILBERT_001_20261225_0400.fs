/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous luminous Hilbert space-filling fractal curve with pulse energy.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.08 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv = uv * uScale + 0.5;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tc = vec2(cos(t), sin(t));
    
    if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float d = 0.0;
    vec2 p = uv;
    int order = int(uOrder);
    for (int i = 0; i < 5; i++) {
        if (i >= order) break;
        p *= 2.0;
        vec2 quad = floor(p);
        p = fract(p);
        int idx = int(quad.x) + 2 * int(quad.y);
        if (idx == 1) { p = vec2(p.y, p.x); }
        else if (idx == 2) { p = vec2(1.0 - p.y, 1.0 - p.x); }
        d = d * 4.0 + float(idx);
    }
    
    float pathDist = abs(p.x - 0.5) + abs(p.y - 0.5);
    float fw = max(fwidth(pathDist), 1e-4);
    float line = 1.0 - smoothstep(uLineWidth, uLineWidth + fw * 2.0, abs(p.x - 0.5));
    
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = sin(d * uPulseCount - t * 6.0 + audio * 4.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow + vec3(0.8, 0.95, 1.0) * pulse * line;
    col /= (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
