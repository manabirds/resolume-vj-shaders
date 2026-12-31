/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous dual-arc geometric tiles weave an intricate labyrinthine network.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float hash21(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 st = uv * uScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st);
    float h = hash21(ip);
    vec2 arcP = (h > 0.5) ? fp : vec2(1.0 - fp.x, fp.y);
    float d = abs(length(arcP) - 0.5);
    d = abs(d) / max(fwidth(d), 1e-4);
    float line = smoothstep(uLineWidth * 10.0, uLineWidth * 2.0, d);
    float t = TIME * uSpeed + shapeAudio(uAudioLow) * 3.0;
    float pulse = sin(length(uv) * 10.0 - t) * 0.5 + 0.5;
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.2, 1.0), h) * line * (0.5 + 0.5 * pulse);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
