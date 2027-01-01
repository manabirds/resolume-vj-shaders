/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirrored dual-axis galvanometer laser wings slice razor-sharp geometric vector segments across pitch blackness, igniting blinding white-hot dwell blooms at every corner turn.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    uv /= uSpread;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec2 a = vec2(0.1, -0.3);
    vec2 b = vec2(0.4 + 0.1 * sin(t), 0.2 + 0.1 * cos(t));
    vec2 c = vec2(0.2, 0.4);
    
    float dwell = 0.0;
    float d1 = sdSegmentDwell(uv, a, b, dwell);
    float d2 = sdSegmentDwell(uv, b, c, dwell);
    float d = min(d1, d2);
    
    float line = smoothstep(0.008, 0.001, d) * uGlow;
    vec3 col = vec3(0.0, 0.9, 1.0) * line + vec3(1.0) * dwell * uDwell;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
