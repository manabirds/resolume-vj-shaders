/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching Plasma Electric Discharge",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(37.1, 91.7))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash12(i), hash12(i + vec2(1.0, 0.0)), u.x),
               mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedMultifractal(vec2 p, vec2 tCirc) {
    float sum = 0.0;
    float amp = 1.0;
    for (int i = 0; i < 4; i++) {
        float n = 1.0 - abs(noise(p + tCirc) * 2.0 - 1.0);
        sum += n * amp;
        p *= 2.1;
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    // Radial symmetry fold
    float angle = atan(uv.y, uv.x);
    float r = length(uv);
    float sector = 6.2831853 / uSymmetry;
    angle = mod(angle, sector) - 0.5 * sector;
    vec2 p = vec2(cos(angle), sin(angle)) * r * uScale;
    
    float arc = ridgedMultifractal(p, tCirc);
    float spark = pow(arc * 0.5, uTightness);
    
    float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = mix(vec3(0.1, 0.5, 1.0), vec3(0.9, 0.9, 1.0), spark);
    col *= spark * (1.5 + flash * 3.0);
    
    // ACES Tonemap
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
