/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Nested rounded heptagonal neon frames twist progressively into a pitch-black infinity mirror core, casting clean outer rim flares while preserving generous dark perimeter space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdPolygon(vec2 p, float n, float r) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = 6.2831853 / n;
    float d = cos(floor(0.5 + a / b) * b - a) * length(p);
    return d - r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioLow);

    vec3 col = vec3(0.0);
    const int MAX_FRAMES = 10;
    
    for(int i = 0; i < MAX_FRAMES; i++) {
        float fi = float(i);
        float scaleFactor = exp(-fract(fi / float(MAX_FRAMES) - t * 0.15) * 3.0) * (1.0 + audioMod * 0.2);
        float angle = uTwist * fi + t * 0.2;
        
        float c = cos(angle), s = sin(angle);
        mat2 rot = mat2(c, -s, s, c);
        vec2 p = rot * uv * (1.0 / max(scaleFactor, 0.01));
        
        float dist = abs(sdPolygon(p, uSides, 0.45)) - uFrameWidth;
        float edgeGlow = smoothspace_aa(dist, fwidth(dist));
        
        vec3 neonColor = mix(vec3(0.02, 0.85, 0.95), vec3(0.75, 0.2, 0.95), fi / float(MAX_FRAMES));
        neonColor += vec3(0.2, 0.9, 1.0) * audioMod;
        
        col += neonColor * clamp(1.0 - dist / 0.05, 0.0, 1.0) * scaleFactor;
    }

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
