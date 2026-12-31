/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A kinetic stage lighting rig of symmetric glowing bars tilts and sweeps rhythmically around the viewport borders, leaving the center completely clear. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = vec2(abs(uv.x), uv.y);
    float bars = 0.0;
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float ang = sin(t + fi * 0.5) * uSpread;
        vec2 dir = vec2(cos(ang), sin(ang));
        float d = abs(dot(p - vec2(0.2 * fi - 0.5, 0.0), vec2(-dir.y, dir.x)));
        bars += 0.015 / max(d, 1e-4) * (0.5 + 0.5 * sin(t * 2.0 + fi));
    }
    
    float audioPulse = shapeAudio(uAudioHigh);
    vec3 col = vec3(1.0, 0.7, 0.3) * bars * (0.8 + 0.6 * audioPulse);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
