/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching plasma arc discharge filaments on pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioP = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float sym = uSymmetry;
    a = mod(a, 6.2831853 / sym) - 3.14159265 / sym;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    p += vec2(cos(t), sin(t)) * 0.2;
    
    float n = 0.0;
    float amp = 1.0;
    float freq = 1.0;
    for (int i = 0; i < 3; i++) {
        n += amp * abs(noise(p * freq + vec2(t * 0.5)));
        freq *= 2.0;
        amp *= 0.5;
    }
    
    float arc = 1.0 - abs(n * 2.0 - 1.0);
    arc = pow(clamp(arc, 0.0, 1.0), uTightness);
    arc += audioP * 0.8;
    
    vec3 col = vec3(0.1, 0.7, 1.0) * arc * 2.0 + vec3(0.8, 0.9, 1.0) * pow(arc, 4.0);
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
