/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Branching plasma filaments and electric arc discharge overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float n00 = fract(sin(dot(i, vec2(12.9898, 78.233))) * 43758.5453);
    float n10 = fract(sin(dot(i + vec2(1.0, 0.0), vec2(12.9898, 78.233))) * 43758.5453);
    float n01 = fract(sin(dot(i + vec2(0.0, 1.0), vec2(12.9898, 78.233))) * 43758.5453);
    float n11 = fract(sin(dot(i + vec2(1.0, 1.0), vec2(12.9898, 78.233))) * 43758.5453);
    return mix(mix(n00, n10, f.x), mix(n01, n11, f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float seg = 6.2831853 / uSymmetry;
    a = mod(a, seg) - seg * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    float electric = 0.0;
    float amp = 1.0;
    for (int i = 0; i < 4; i++) {
        vec2 offset = vec2(noise(p + tCirc), noise(p - tCirc));
        float n = 1.0 - abs(noise(p + offset * 1.5) * 2.0 - 1.0);
        electric += pow(n, uTightness) * amp;
        amp *= 0.55;
        p *= 2.1;
    }
    
    float spark = max(uAudioHigh, audioHigh);
    electric *= (1.0 + spark * 2.0);
    
    vec3 arcCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.8, 0.2, 1.0), sin(r * 10.0 - t * 2.0) * 0.5 + 0.5);
    arcCol = mix(arcCol, vec3(1.0, 1.0, 1.0), electric * 0.6);
    vec3 col = arcCol * electric * exp(-r * 2.5);
    
    // ACES Tonemap
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
