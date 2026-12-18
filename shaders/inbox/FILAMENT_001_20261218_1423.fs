/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash2D(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash2D(i), hash22_d(i + vec2(1.0, 0.0)), f.x),
               mix(hash2D(i + vec2(0.0, 1.0)), hash2D(i + vec2(1.0, 1.0)), f.x), f.y);
}
float hash22_d(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

float ridgedFbm(vec2 p, vec2 tCirc) {
    float sum = 0.0, amp = 0.5, freq = 1.0;
    for(int i = 0; i < 4; i++) {
        float n = vnoise(p * freq + tCirc * float(i + 1));
        sum += (1.0 - abs(n * 2.0 - 1.0)) * amp;
        freq *= 2.1;
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float symSector = 6.2831853 / uSymmetry;
    a = abs(mod(a, symSector) - 0.5 * symSector);
    vec2 symP = vec2(cos(a), sin(a)) * r * uScale;

    float f1 = ridgedFbm(symP, tCirc);
    float f2 = ridgedFbm(symP + vec2(f1 * 1.5, f1 * 1.2), -tCirc);
    float arc = pow(clamp(f2, 0.0, 1.0), uTightness);

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float boost = (1.0 + uAudioHigh * 2.0 + beat * 0.8);
    arc *= boost;

    vec3 cCore = vec3(0.9, 0.95, 1.0) * arc * 2.0;
    vec3 cCyan = vec3(0.0, 0.8, 1.0) * pow(arc, 0.6) * 1.4;
    vec3 cViolet = vec3(0.6, 0.1, 0.9) * pow(arc, 0.3) * 0.8;
    vec3 col = cCore + cCyan + cViolet;

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
