/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Orthogonal copper-etched pathways pulse with localized electric packets across a dark grid.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float hash21(vec2 p) { p = fract(p * vec2(234.34, 435.34)); p += dot(p, p + 34.23); return fract(p.x * p.y); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 st = abs(uv) * uScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st) - 0.5;
    float h = hash21(ip);
    float d = (h > 0.5) ? abs(abs(fp.x + fp.y) - 0.5) : abs(abs(fp.x - fp.y) - 0.5);
    d = abs(d) / max(fwidth(d), 1e-4);
    float traceMask = smoothstep(1.5, 0.2, d);
    float t = TIME * uSpeed + shapeAudio(uAudioLow) * 2.5;
    float packet = sin(h * 12.83 + t * uPacketRate) * 0.5 + 0.5;
    packet = pow(packet, 4.0) * (1.0 + shapeAudio(uAudioMid) * 3.0);
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.8), h) * traceMask * packet * uGlow;
    float centerDist = length(uv);
    float centerMask = smoothstep(0.1, 0.5 * (1.0 + uCenterDim), centerDist);
    col *= centerMask;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
