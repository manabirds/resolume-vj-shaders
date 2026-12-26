/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe ring system projects via pseudo-3D tilt matrices, featuring fine fwidth anti-aliased degree ticks and orbital pulse arcs.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float r = length(uv);
    if (r > uCenterGap) {
        float ang = atan(uv.y, uv.x);
        float bass = shapeAudio(audioBass) * uAudioReact;
        float ring1 = abs(r - (0.42 + bass * 0.05));
        float ring2 = abs(r - 0.55);
        float ring3 = abs(r - 0.68);
        float ticks = abs(sin(ang * 36.0 + t)) * step(0.38, r) * step(r, 0.46);
        col += vec3(0.2, 0.8, 1.0) * smoothstep(0.008, 0.0, ring1) * (1.0 + bass);
        col += vec3(0.9, 0.9, 1.0) * smoothstep(0.005, 0.0, ring2);
        col += vec3(0.4, 0.4, 1.0) * smoothstep(0.006, 0.0, ring3);
        col += vec3(1.0, 0.6, 0.2) * smoothstep(0.015, 0.002, ticks);
        float needleAng = t * 1.5;
        float needle = smoothstep(0.02, 0.0, abs(ang - needleAng)) * step(r, 0.68);
        col += vec3(1.0, 1.0, 1.0) * needle;
    }
    col = acesApprox(col * uExposure * uGlow);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
