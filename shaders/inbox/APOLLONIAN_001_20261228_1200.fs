/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested tangent circles expand outward from a pitch-black center through recursive inversions while glowing cyan rims pulse softly.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioP = shapeAudio(uAudioLow);
    
    vec2 p = uv * uScale * (1.0 + 0.15 * audioP);
    float s = 1.0;
    float minDist = 10.0;
    
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
        float r2 = dot(p, p);
        float k = max(0.95 / r2, 0.5);
        p *= k;
        s *= k;
        minDist = min(minDist, abs(dot(p, p) - 0.25) / s);
    }
    
    float c = smoothstep(uGlow, 0.001, minDist);
    vec3 col = vec3(0.05, 0.8, 1.0) * c * (1.0 + 2.0 * audioP);
    col += vec3(0.9, 0.7, 0.2) * smoothstep(uGlow * 2.0, 0.0, minDist) * 0.5;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
