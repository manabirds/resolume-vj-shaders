/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Plasma Arc Discharge Filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(41.13, 289.71))) * 45758.5453); }
float n2(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float symSec = 6.2831853 / uSymmetry;
    a = abs(mod(a + 0.5 * symSec, symSec) - 0.5 * symSec);
    vec2 symP = vec2(cos(a), sin(a)) * r * uScale;

    vec2 warp = vec2(cos(t), sin(t)) * 0.5;
    float f = 0.0;
    vec2 p = symP;
    for (int i = 0; i < 4; i++) {
        float val = 1.0 - abs(n2(p + warp) * 2.0 - 1.0);
        f += val * (0.5 / float(i + 1));
        p = mat2(0.8, -0.6, 0.6, 0.8) * p * 2.1;
    }

    float arc = pow(clamp(f * 0.9, 0.0, 1.0), uTightness) * (1.5 + high * 2.5);
    vec3 cCyan = vec3(0.15, 0.85, 1.0);
    vec3 cViolet = vec3(0.9, 0.2, 1.0);
    vec3 col = mix(cCyan, cViolet, sin(r * 8.0 - t) * 0.5 + 0.5) * arc;
    col += vec3(1.0) * pow(arc, 2.5);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
