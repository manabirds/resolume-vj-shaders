/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An infinite polygonal frame twists recursively into a deep glowing abyss.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * uSpeed + shapeAudio(uAudioLow) * 1.5;
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - t * 0.1) * 3.0);
        vec2 p = uv * scale;
        float r = length(p);
        float ring = abs(r - 0.4);
        float edge = smoothstep(uFrameWidth, 0.0, ring);
        col += mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.1, 0.9), fi / 12.0) * edge;
    }
    col = col / (1.0 + col);
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
