/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Voltage Branching Plasma Filament Veins",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 tCircle) {
    float v = 0.0, amp = 0.5;
    for (int i = 0; i < 4; i++) {
        v += amp * noise(p + tCircle);
        p = p * 2.05 + vec2(1.4, 2.3);
        amp *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float sym = 6.2831853 / floor(uSymmetry);
    a = abs(mod(a, sym) - sym * 0.5);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;

    float n = fbm(p, tCircle);
    float ridged = 1.0 - abs(n * 2.0 - 1.0);
    float arc = pow(ridged, uTightness) * smoothstep(0.05, 0.25, r);

    vec3 arcColor = mix(vec3(0.1, 0.6, 1.0), vec3(0.9, 0.2, 1.0), sin(r * 4.0 + hueShift * 6.28318) * 0.5 + 0.5);
    vec3 col = arcColor * arc * (2.0 + high * 3.0);
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
