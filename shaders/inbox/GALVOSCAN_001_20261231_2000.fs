/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings draw razor-sharp geometric segments with hot white dwell points at vertices.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    vec2 a = vec2(0.0, -0.4);
    vec2 b = vec2(0.3 * uSpread, 0.2 + 0.1 * sin(t));
    vec2 c = vec2(0.6 * uSpread, -0.3 + 0.1 * cos(t));
    float d1 = sdSegment(uv, a, b);
    float d2 = sdSegment(uv, b, c);
    float d3 = sdSegment(uv, c, a);
    float line = smoothstep(0.008, 0.001, min(d1, min(d2, d3)));
    float dwell = exp(-length(uv - b) * 25.0) + exp(-length(uv - c) * 25.0);
    col += vec3(0.0, 0.9, 1.0) * line * uGlow;
    col += vec3(1.0, 1.0, 1.0) * dwell * uDwell;
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
