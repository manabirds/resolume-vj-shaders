/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Plasma Electric Arc Discharge Filaments",
  "CREDIT": "Resolume VJ Specialist",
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
float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p, vec2 tCirc) {
    float sum = 0.0;
    float amp = 0.6;
    float freq = 1.0;
    for (int i = 0; i < 4; i++) {
        vec2 offset = vec2(tCirc.x * float(i + 1), tCirc.y * float(i + 1)) * 0.4;
        float n = noise(p * freq + offset);
        float ridge = 1.0 - abs(n * 2.0 - 1.0);
        sum += pow(ridge, 2.0) * amp;
        amp *= 0.5;
        freq *= 2.1;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    float sector = 6.2831853 / uSymmetry;
    angle = abs(mod(angle, sector) - sector * 0.5);
    vec2 symP = vec2(cos(angle), sin(angle)) * radius * uScale;

    vec2 warp = vec2(ridgedFBM(symP + vec2(0.0, 1.2), tCirc), ridgedFBM(symP + vec2(1.5, 0.0), tCirc));
    float arc = ridgedFBM(symP + warp * 1.5, tCirc);
    float filament = pow(arc, uTightness);

    float audioB = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 3.0;
    filament *= (1.0 + audioB);

    vec3 electricBlue = vec3(0.1, 0.7, 1.0);
    vec3 arcPurple = vec3(0.65, 0.2, 1.0);
    vec3 color = mix(electricBlue, arcPurple, sin(radius * 5.0 + hueShift * 6.28) * 0.5 + 0.5);
    vec3 col = filament * color * 2.2 + pow(filament, 2.5) * vec3(1.0, 1.0, 1.0) * 2.0;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
