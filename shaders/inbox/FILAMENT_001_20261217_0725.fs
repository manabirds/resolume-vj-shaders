/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Branching Plasma Filament & Electric Arc Discharge Layer 3 Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float ridgedMF(vec2 p, vec2 tCirc) {
    float sum = 0.0;
    float amp = 0.5;
    for(int i = 0; i < 4; i++) {
        vec2 offset = vec2(tCirc.x * float(i + 1), tCirc.y * float(i + 1)) * 0.3;
        float n = 1.0 - abs(noise(p + offset) * 2.0 - 1.0);
        sum += n * amp;
        p *= 2.1;
        amp *= 0.5;
    }
    return sum;
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    float angle = atan(uv.y, uv.x);
    float r = length(uv);
    float symSector = 6.2831853 / uSymmetry;
    angle = abs(mod(angle, symSector) - symSector * 0.5);
    vec2 symUV = vec2(cos(angle), sin(angle)) * r;

    float highPulse = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    vec2 p = symUV * uScale;
    float f = ridgedMF(p, tCirc);
    float arc = pow(f, uTightness) * (1.0 + highPulse * 2.5);

    vec3 cyan = vec3(0.0, 0.85, 1.0);
    vec3 violet = vec3(0.8, 0.2, 1.0);
    vec3 white = vec3(1.0, 1.0, 1.0);

    vec3 col = mix(cyan, violet, sin(r * 8.0 - t * 2.0) * 0.5 + 0.5) * arc;
    col += white * pow(arc, 2.5) * 1.5;
    col = hueRotate(col, uHueShift);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
