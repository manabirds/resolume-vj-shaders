/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A luminous parametric Lissajous curve weaves continuous harmonic knots across open pitch-black space while trailing crisp multi-phase phosphor echoes. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdSegmentLiss(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    float minDist = 1.0;
    vec2 prevPos = vec2(0.0);
    for (int i = 0; i < 48; i++) {
        float ft = float(i) / 48.0 * 6.2831853;
        float curveT = ft + t;
        vec2 currPos = vec2(sin(uFreqA * curveT + 0.5), sin(uFreqB * curveT)) * 0.4;
        if (i > 0) {
            float d = sdSegmentLiss(uv, prevPos, currPos);
            minDist = min(minDist, d);
        }
        prevPos = currPos;
    }
    float line = smoothstep(uGlow, 0.0, minDist);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0, 0.9, 1.0) * line * (1.0 + audioMod * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
