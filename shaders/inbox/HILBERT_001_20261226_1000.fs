/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "One continuous space-filling Hilbert fractal path glows across a centered square grid as crisp luminous signal pulses race sequentially down every right-angle corridor. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 3.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.08 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define MAX_ORDER 5

void rot(inout vec2 p, float r) {
    float c = cos(r), s = sin(r);
    p = mat2(c, -s, s, c) * p;
}

vec2 hilbertPoint(float d, int order) {
    vec2 p = vec2(0.0);
    float n = pow(2.0, float(order));
    for (int i = 0; i < MAX_ORDER; i++) {
        if (i >= order) break;
        float idx = mod(floor(d * 4.0), 4.0);
        d *= 4.0;
        vec2 v = vec2(0.0);
        if (idx < 0.5) { v = vec2(0.0, 0.0); }
        else if (idx < 1.5) { v = vec2(0.0, 1.0); }
        else if (idx < 2.5) { v = vec2(1.0, 1.0); }
        else { v = vec2(1.0, 0.0); }
        p = 0.5 * p + 0.5 * v;
    }
    return p;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float luma = 0.0;
    float dPath = 0.0;
    float minDist = 10.0;
    
    int order = int(clamp(uOrder, 3.0, 5.0));
    float segments = pow(4.0, float(order));
    
    vec2 pPrev = hilbertPoint(0.0, order) - 0.5;
    for (int i = 1; i <= 64; i++) {
        if (float(i) > segments) break;
        float tNorm = float(i) / segments;
        vec2 pCurr = hilbertPoint(tNorm, order) - 0.5;
        
        vec2 pa = uv - pPrev, ba = pCurr - pPrev;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float dist = length(pa - ba * h);
        if (dist < minDist) {
            minDist = dist;
            dPath = tNorm;
        }
        pPrev = pCurr;
    }
    
    float line = smoothstep(uLineWidth + 0.005, uLineWidth - 0.005, minDist);
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = sin(dPath * uPulseCount * 6.2831853 - TIME * uSpeed * 3.0 + phase * 6.2831853) * 0.5 + 0.5;
    pulse = pow(pulse, 3.0) * (1.0 + 2.0 * bassBoost);
    
    vec3 col = vec3(0.05, 0.6, 0.9) * line * (0.3 + 0.7 * pulse) * uGlow;
    col += vec3(0.9, 0.95, 1.0) * line * pulse;
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float clipped = smoothstep(0.02, 0.08, l);
    col *= clipped;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
