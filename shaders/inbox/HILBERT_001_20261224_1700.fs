/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous luminous Hilbert space-filling fractal curve.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    uv *= uScale;
    vec2 p = uv + 0.5;
    float d = 0.0;
    float s = 0.5;
    int order = int(uOrder);
    for(int i = 0; i < 5; i++) {
        if(i >= order) break;
        vec2 v = step(0.5, p);
        d += s * (v.x * 3.0 + v.y);;
        p = mix(p, vec2(1.0) - p, v);
        p *= 2.0;
        s *= 0.5;
    }
    float dist = abs(p.x - 0.5) + abs(p.y - 0.5);
    float lineMask = smoothstep(uLineWidth, 0.002, abs(dist - 0.25));
    float audioPulse = shapeAudio(uAudioLow) + shapeAudio(uAudioMid);
    float pulse = fract(d * uPulseCount - t * 2.0 + tCircle.x * 0.2);
    float pulseGlow = smoothstep(0.1, 0.0, abs(pulse - 0.5)) * (1.0 + audioPulse * 2.0);
    vec3 col = mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 0.95, 1.0), lineMask) * lineMask * uGlow;
    col += vec3(0.0, 0.9, 1.0) * pulseGlow;
    col = col * smoothstep(0.02, 0.08, dot(col, vec3(0.299, 0.587, 0.114)));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
