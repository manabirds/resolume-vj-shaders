/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An analytical constellation of orbiting frequency nodes exchanges crisp traveling signal pulses along glowing geodesic links suspended in wide black space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    vec2 p1 = vec2(cos(t), sin(t * 0.8)) * 0.5;
    vec2 p2 = vec2(sin(t * 0.7), cos(t * 1.1)) * 0.6;
    vec2 p3 = vec2(sin(t * 1.2 + 1.0), sin(t * 0.5)) * 0.4;
    vec2 p4 = vec2(cos(t * 0.9 - 1.0), cos(t * 1.3)) * 0.55;
    float d1 = sdSegment(uv, p1, p2);
    float d2 = sdSegment(uv, p2, p3);
    float d3 = sdSegment(uv, p3, p4);
    float d4 = sdSegment(uv, p4, p1);
    float lines = smoothstep(0.015, 0.0, min(min(d1, d2), min(d3, d4)));
    float nodes = smoothstep(0.04, 0.01, length(uv - p1)) + smoothstep(0.04, 0.01, length(uv - p2)) +
                  smoothstep(0.04, 0.01, length(uv - p3)) + smoothstep(0.04, 0.01, length(uv - p4));
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = (vec3(0.0, 0.7, 1.0) * lines + vec3(1.0, 0.9, 0.5) * nodes) * uGlow * (1.0 + audioMod * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
