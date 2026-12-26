/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp twin-axis laser vectors whip across the canvas, lingering with blinding hot-white intensity at precise geometric vertices before snapping to new positions.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 25.0) + exp(-length(p - b) * 25.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    uv.x = abs(uv.x);
    vec2 a = vec2(0.1, -0.5);
    vec2 b = vec2(0.6 * uSpread, sin(t * 3.0) * 0.4);
    vec2 c = vec2(0.3, 0.5);
    
    float d1, d2, dw1, dw2;
    d1 = sdSegmentDwell(uv, a, b, dw1);
    d2 = sdSegmentDwell(uv, b, c, dw2);
    
    float line = smoothstep(0.015, 0.002, min(d1, d2));
    float dwellSpot = (dw1 + dw2) * uDwell;
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line * uGlow + vec3(1.0) * dwellSpot;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
