/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical arrays of glowing kinetic light bars fan outward from flanking stage anchors over pitch-black darkness, carving sweeping pendular silhouettes illuminated by racing filament pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    int count = int(uBarCount);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= float(count)) continue;
        float fi = float(i);
        float angle = (fi * 0.15 - 0.5) * uSpread + 0.1 * sin(t + fi);
        vec2 dir = vec2(cos(angle), sin(angle));
        
        vec2 barOrigin = vec2(0.3, -0.4 + fi * 0.08);
        vec2 lp = p - barOrigin;
        float proj = dot(lp, dir);
        proj = clamp(proj, 0.0, 0.6);
        float d = length(lp - dir * proj);
        
        float strobeGate = step(0.5, fract(t * 2.0 + fi * 0.1 + uStrobe));
        float intensity = (1.0 / (d * 40.0 + 1.0)) * (0.5 + 0.5 * strobeGate + audioFlash);
        
        vec3 barColor = mix(vec3(0.1, 0.9, 1.0), vec3(1.0, 0.6, 0.1), fi / 12.0);
        col += barColor * intensity * 0.4;
    }
    
    col = col / (1.0 + col);
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
