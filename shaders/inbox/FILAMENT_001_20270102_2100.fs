/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "High-voltage branching electric arcs rupture across a pitch-black void, spawning volatile micro-sparks that trace erratic jagged pathways outward from an unseen core.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0);
    
    // Polar symmetry folding
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float seg = 6.2831853 / uSymmetry;
    a = mod(a, seg) - seg * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    // Domain warped ridged multifractal
    vec2 q = p + vec2(fbm(p + t), fbm(p - t));
    float f = 0.0;
    float weight = 1.0;
    for(int i = 0; i < 3; i++) {
        f += weight * (1.0 - abs(noise(q + float(i))));
        q *= 1.8;
        weight *= 0.5;
    }
    
    float arc = pow(clamp(1.0 - abs(f - 0.5) * uTightness, 0.0, 1.0), 3.0);
    float audioBoost = 1.0 + shapeAudio(uAudioHigh) * 2.5;
    
    vec3 col = vec3(0.1, 0.6, 1.0) * arc * 2.5 * audioBoost;
    col += vec3(0.9, 0.95, 1.0) * pow(arc, 6.0) * 4.0;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.01, 0.05, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
