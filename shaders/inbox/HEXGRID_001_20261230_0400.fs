/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A glowing hexagonal honeycomb lattice transmits rippling pulses of energy across its cell borders. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv;
    vec2 q = vec2(p.x * 1.1547, p.y + p.x * 0.5773); 
    vec2 pi = floor(q);
    vec2 pf = fract(q);
    float hexDist = max(abs(pf.x - pf.y), max(pf.x, pf.y));
    float wave = sin(length(uv) * 2.0 - t * 4.0 + uWaveMode * 3.14) * 0.5 + 0.5;
    float border = smoothstep(uEdgeWidth, 0.0, abs(hexDist - 0.5));
    vec3 col = vec3(0.0, 0.8, 1.0) * border * (wave + uAudioMid * 1.5);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
