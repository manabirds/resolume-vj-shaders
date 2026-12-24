/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with afterglow trails", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    float minDist = 10.0;
    float segIndex = 0.0;
    const int SEGMENTS = 48;

    for (int i = 0; i < SEGMENTS; i++) {
        float ft = float(i) / float(SEGMENTS) * 6.2831853 + t;
        float x = sin(uFreqA * ft + 0.5) * 0.4;
        float y = sin(uFreqB * ft) * 0.4;
        vec2 p = vec2(x, y);
        float d = length(uv - p);
        if (d < minDist) {
            minDist = d;
            segIndex = float(i) / float(SEGMENTS);
        }
    }

    float intensity = uGlow / (minDist + uGlow) * (1.0 + audioMod * 1.5);
    vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(0.2, 1.0, 0.6), segIndex) * intensity;

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
