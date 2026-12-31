/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching electric discharge veins crackle across the display in a web of high-voltage plasma.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5); }

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float ridgedNoise(vec2 p) {
    float n = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 3; i++) {
        n += (1.0 - abs(noise(p) * 2.0 - 1.0)) * amp;
        p *= 2.0;
        amp *= 0.5;
    }
    return n;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    theta += sin(t) * 0.2;
    
    vec2 p = vec2(r * cos(theta), r * sin(theta)) * uScale;
    float n = ridgedNoise(p + vec2(cos(t), sin(t)));
    
    float plasma = pow(abs(n), uTightness) * (1.0 + shapedFft(uAudioHigh) * 2.0);
    
    vec3 col = vec3(0.0);
    vec3 electricBlue = vec3(0.1, 0.6, 1.0);
    vec3 violetPulse = vec3(0.7, 0.1, 0.9);
    
    col += mix(electricBlue, violetPulse, plasma) * plasma * uGlow;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
