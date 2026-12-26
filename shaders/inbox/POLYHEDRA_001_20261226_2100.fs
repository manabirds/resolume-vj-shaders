/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking geometric cages formed by an outer icosahedron and an inner counter-spinning octahedron project sharp laser edges against deep spatial void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float bass = shapeAudio(uAudioLow);
    
    uv *= uScale;
    float ang = t * uRotSpeed;
    float c = cos(ang), s = sin(ang);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p1 = rot * uv;
    
    float d1 = abs(length(p1) - (0.6 + bass * 0.1));
    float line1 = smoothstep(uLineWidth + 0.01, uLineWidth, d1);
    
    // Inner wireframe representation via rotated segments
    vec2 v1 = vec2(0.0, 0.5);
    vec2 v2 = vec2(0.47, 0.2);
    vec2 v3 = vec2(0.29, -0.4);
    vec2 v4 = vec2(-0.29, -0.4);
    vec2 v5 = vec2(-0.47, 0.2);
    
    float segs = 1.0;
    segs = min(segs, sdSegment(p1, v1, v2));
    segs = min(segs, sdSegment(p1, v2, v3));
    segs = min(segs, sdSegment(p1, v3, v4));
    segs = min(segs, sdSegment(p1, v4, v5));
    segs = min(segs, sdSegment(p1, v5, v1));
    
    float wire = smoothstep(uLineWidth + 0.005, uLineWidth, segs);
    float flare = uVertexFlare * (exp(-length(p1 - v1) * 20.0) + exp(-length(p1 - v3) * 20.0));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * wire * uGlow + vec3(0.9, 0.1, 0.7) * line1 * 0.8 + vec3(1.0) * flare;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
